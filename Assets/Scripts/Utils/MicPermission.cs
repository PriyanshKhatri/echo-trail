using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MicPermission : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource voSource;
    public AudioClip prePromptVO;
    public AudioClip deniedVO;
    public AudioClip vo_granted;

    [Header("UI")]
    public PermissionUI permissionUI;

    [Header("Scene Transition")]
    public string nextSceneName = "Cave_Floor1";

    void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        StartCoroutine(CheckMicPermission());
#else
        StartCoroutine(SimulatePermissionInEditor());
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private IEnumerator CheckMicPermission()
    {
        // Small delay to allow Android to initialize microphones
        yield return new WaitForSeconds(0.2f);

        bool ready = MicUtil.Ready;

        // CASE 1 — User previously chose "Only this time"
        // Microphone should fail enumeration → ready = false
        // → Re-request permission
        if (!ready && !MicUtil.WasManuallyEnabled)
        {
            if (prePromptVO)
            {
                voSource.PlayOneShot(prePromptVO);
                yield return new WaitForSeconds(prePromptVO.length);
            }

            yield return StartCoroutine(RequestPermissionRoutine());
            yield break;
        }

        // CASE 2 — Permission manually granted in Android Settings
        // No need for prePromptVO
        if (ready && MicUtil.WasManuallyEnabled)
        {
            yield return StartCoroutine(HandleGrantedPermission());
            yield break;
        }

        // Default case
        if (ready)
        {
            yield return StartCoroutine(HandleGrantedPermission());
        }
        else
        {
            if (prePromptVO)
            {
                voSource.PlayOneShot(prePromptVO);
                yield return new WaitForSeconds(prePromptVO.length);
            }
            yield return StartCoroutine(RequestPermissionRoutine());
        }
    }

    private IEnumerator RequestPermissionRoutine()
    {
        yield return StartCoroutine(MicUtil.RequestMicPermission());

        yield return new WaitUntil(() => MicUtil.Ready || MicUtil.Denied);

        if (MicUtil.Ready)
            yield return StartCoroutine(HandleGrantedPermission());
        else
            yield return StartCoroutine(HandleDeniedPermission());
    }

#else
    private IEnumerator SimulatePermissionInEditor()
    {
        if (prePromptVO)
        {
            voSource.PlayOneShot(prePromptVO);
            yield return new WaitForSeconds(prePromptVO.length);
        }

        if (vo_granted)
        {
            voSource.PlayOneShot(vo_granted);
            yield return new WaitForSeconds(vo_granted.length);
        }

        permissionUI.ShowPanel("Mic Permission Granted!");
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(nextSceneName);
    }
#endif

    private IEnumerator HandleDeniedPermission()
    {
        if (deniedVO)
        {
            voSource.PlayOneShot(deniedVO);
            yield return new WaitForSeconds(deniedVO.length);
        }

        permissionUI.ShowPanel("Microphone permission denied.");
    }

    private IEnumerator HandleGrantedPermission()
    {
        if (vo_granted)
        {
            voSource.PlayOneShot(vo_granted);
            yield return new WaitForSeconds(vo_granted.length);
        }

        permissionUI.ShowPanel("Permission Granted!");
        yield return new WaitForSeconds(1.2f);

        SceneManager.LoadScene(nextSceneName);
    }
}
