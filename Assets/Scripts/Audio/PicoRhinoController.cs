using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using Pv.Unity;

[DisallowMultipleComponent]
public class PicoRhinoController : MonoBehaviour
{
    [Header("Picovoice")]
    [SerializeField] private string accessKey = "";
    [SerializeField] private string contextFilename = "EchoTrail_en_android_v3_0_0.rhn";

    public VoiceIntentRouter router;

    private RhinoManager rhino;
    private string contextPath;

    private bool initialized = false;
    private bool listening = false;
    private bool micBlocked = false;   // NarrationQueue uses this

    void Awake()
    {
        if (!router)
            router = GetComponentInParent<VoiceIntentRouter>();
    }

    void Start()
    {
        StartCoroutine(InitRhinoAsync());
    }

    // =====================================================================
    // INITIALIZATION + ANDROID STREAMINGASSETS COPY
    // =====================================================================
    private IEnumerator InitRhinoAsync()
    {
        contextPath = Path.Combine(Application.streamingAssetsPath, contextFilename);

#if UNITY_ANDROID && !UNITY_EDITOR
        string persistentPath = Path.Combine(Application.persistentDataPath, contextFilename);

        if (!File.Exists(persistentPath))
        {
            UnityWebRequest req = UnityWebRequest.Get(contextPath);
            req.SendWebRequest();

            while (!req.isDone)
                yield return null;

            if (req.result == UnityWebRequest.Result.Success)
            {
                File.WriteAllBytes(persistentPath, req.downloadHandler.data);
            }
            else
            {
                Debug.LogError("[PicoRhino] Failed to extract context file: " + req.error);
                yield break;
            }
        }

        contextPath = persistentPath;
#endif

        Debug.Log("[PicoRhino] Using context file: " + contextPath);

        CreateRhinoInstance();
        initialized = true;

        Debug.Log("[PicoRhino] Rhino initialized.");
        yield break;   // <— Important: fixes compile error
    }

    // =====================================================================
    // CREATE A NEW RHINO INSTANCE
    // =====================================================================
    private void CreateRhinoInstance()
    {
        try
        {
            rhino?.Delete();

            rhino = RhinoManager.Create(
                accessKey,
                contextPath,
                OnInference,      // Correct Action<Pv.Unity.Inference> callback
                sensitivity: 0.5f,
                endpointDurationSec: 1.0f,
                requireEndpoint: true
            );

            Debug.Log("[PicoRhino] Created new Rhino instance.");
        }
        catch (Exception ex)
        {
            Debug.LogError("[PicoRhino] Rhino creation failed: " + ex.Message);
        }
    }

    // =====================================================================
    // START LISTENING
    // =====================================================================
    public void EnableListening()
    {
        if (!initialized)
        {
            Debug.LogWarning("[PicoRhino] EnableListening before init.");
            return;
        }

        if (micBlocked)
        {
            Debug.Log("[PicoRhino] Mic blocked, not listening.");
            return;
        }

        if (listening)
        {
            Debug.Log("[PicoRhino] Already listening.");
            return;
        }

        CreateRhinoInstance(); // ALWAYS fresh
        listening = true;

        rhino?.Process();  // Start processing audio

        Debug.Log("[PicoRhino] Listening started...");
    }

    // =====================================================================
    // STOP LISTENING (called during narration)
    // =====================================================================
    public void DisableListening()
    {
        listening = false;

        if (rhino != null)
        {
            rhino.Delete();
            rhino = null;
        }

        Debug.Log("[PicoRhino] Listening disabled.");
    }

    // =====================================================================
    // CALLED BY NARRATIONQUEUE → ROUTER → HERE
    // =====================================================================
    public void BlockMic()
    {
        micBlocked = true;
        DisableListening();
    }

    public void UnblockMic()
    {
        micBlocked = false;
        EnableListening();
    }

    // =====================================================================
    // INFERENCE CALLBACK
    // =====================================================================
    private void OnInference(Pv.Unity.Inference inference)
    {
        listening = false;

        Debug.Log("[PicoRhino] Inference received.");

        if (micBlocked)
        {
            Debug.Log("[PicoRhino] Ignored (mic blocked).");
            return;
        }

        if (inference.IsUnderstood)
        {
            Debug.Log("[PicoRhino] Intent: " + inference.Intent);
            router?.HandleCommand(inference.Intent, inference.Slots);
        }
        else
        {
            Debug.Log("[PicoRhino] Didn't understand.");
        }

        StartCoroutine(RestartAfterDelay());
    }

    // =====================================================================
    // RHINO RESTART AFTER EACH INFERENCE
    // =====================================================================
    private IEnumerator RestartAfterDelay()
    {
        if (micBlocked)
            yield break;

        yield return new WaitForSeconds(0.35f);

        if (!micBlocked)
        {
            Debug.Log("[PicoRhino] Auto-restarting...");
            EnableListening();
        }
    }

    // =====================================================================
    // CLEANUP
    // =====================================================================
    private void OnApplicationQuit()
    {
        rhino?.Delete();
    }

    private void OnDestroy()
    {
        rhino?.Delete();
    }
}
