using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NarrationQueue : MonoBehaviour
{
    private Queue<(AudioClip clip, AudioSource source)> queue = new();
    private bool isPlaying = false;

    private VoiceIntentRouter router;

    // ⭐ Stores the last narration/hint/tutorial VO that finished playing
    public AudioClip lastClipPlayed { get; private set; }

    void Awake()
    {
        router = FindObjectOfType<VoiceIntentRouter>();
    }

    // ============================================================
    // PUBLIC: Add narration with auto mic-blocking
    // ============================================================
    public void Enqueue(AudioClip clip, AudioSource source)
    {
        if (!clip)
        {
            Debug.LogWarning("[NarrationQueue] Clip missing.");
            return;
        }
        if (!source)
        {
            Debug.LogWarning("[NarrationQueue] Source missing.");
            return;
        }

        queue.Enqueue((clip, source));
        TryPlayNext();
    }

    public void Clear()
    {
        queue.Clear();
        isPlaying = false;
    }

    // ============================================================
    // PRIVATE: Start playback if idle
    // ============================================================
    private void TryPlayNext()
    {
        if (isPlaying) return;
        if (queue.Count == 0) return;

        StartCoroutine(ProcessQueue());
    }

    // ============================================================
    // CORE PLAYBACK LOOP (MIC OFF WHILE PLAYING)
    // ============================================================
    private IEnumerator ProcessQueue()
    {
        isPlaying = true;

        BlockMic();
        Debug.Log("[NarrationQueue] Mic BLOCKED for narration.");

        while (queue.Count > 0)
        {
            var (clip, src) = queue.Dequeue();

            // ⭐ NEW: Remember which clip was last played for "repeat" command
            lastClipPlayed = clip;

            Debug.Log($"[NarrationQueue] ▶ Playing: {clip.name}");

            src.PlayOneShot(clip);

            // Wait until the clip finishes
            yield return new WaitForSeconds(clip.length + 0.05f);
        }

        isPlaying = false;

        UnblockMic();
        Debug.Log("[NarrationQueue] Mic UNBLOCKED — narration complete.");
    }

    // ============================================================
    // MIC CONTROL — delegated to VoiceIntentRouter
    // ============================================================
    public void BlockMic()
    {
        if (router)
            router.BlockMic();
    }

    public void UnblockMic()
    {
        if (router)
            router.UnblockMic();
    }

    // ============================================================
    // STATE FLAG
    // ============================================================
    public bool IsIdle => !isPlaying && queue.Count == 0;
}
