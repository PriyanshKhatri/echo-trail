using System.Collections;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    [Header("Scene Mode")]
    public bool runCaveFlow = true;

    [Header("Audio / VO Output")]
    public AudioSource narrator;
    public AudioSource sfx2D;
    public AudioClip sfx_start_chime;
    public AudioClip vo_greeting_welcome;
    public AudioClip victoryChimes;

    [Header("Extra Tutorial VO")]
    public AudioClip vo_tutorial_ended;

    [Header("Extra Player SFX")]
    public AudioClip sfx_turn_direction;
    public AudioClip sfx_jump;

    [Header("Narration Queue")]
    public NarrationQueue narrationQueue;

    [Header("Mic Control")]
    public VoiceIntentRouter router;

    [Header("Cave Gameplay")]
    public RoomController room;
    public TutorialManager tutorial;
    public HintSystem hints;

    [Header("Footsteps")]
    public AudioSource footstepSource;
    public AudioClip sfx_footsteps;

    private bool inTutorial = false;
    private bool tutorialCompleted = false;
    private bool micBlocked = false;


    void Awake()
    {
        Application.runInBackground = true;
    }

    void Start()
    {
        if (!narrationQueue) narrationQueue = GetComponent<NarrationQueue>();
        if (!router) router = GetComponentInChildren<VoiceIntentRouter>();
        if (!room) room = GetComponent<RoomController>();
        if (!tutorial) tutorial = GetComponent<TutorialManager>();
        if (!hints) hints = GetComponent<HintSystem>();

        router.OnCommand += HandleCommand;

        StartCoroutine(IntroSequence());
    }

    void OnDisable()
    {
        router.OnCommand -= HandleCommand;
    }

    private IEnumerator IntroSequence()
    {
        narrationQueue.Enqueue(sfx_start_chime, sfx2D);
        narrationQueue.Enqueue(vo_greeting_welcome, sfx2D);

        yield return new WaitForSeconds(
            sfx_start_chime.length + vo_greeting_welcome.length + 0.15f
        );

        if (!micBlocked)
            router.EnableListening();
    }

    // ============================================
    // MIC CONTROL
    // ============================================

    public void BlockMicForNarration()
    {
        micBlocked = true;
        GetComponentInChildren<PicoRhinoController>()?.DisableListening();
    }

    public void UnblockMicAfterNarration()
    {
        micBlocked = false;
        GetComponentInChildren<PicoRhinoController>()?.EnableListening();
    }

    // ============================================
    // AUDIO HELPERS
    // ============================================

    public void PlayVO(AudioClip clip)
    {
        if (clip == null) return;
        narrationQueue.Enqueue(clip, narrator);
    }

    public void PlaySFX(AudioClip clip, AudioSource src)
    {
        if (clip == null || src == null) return;
        narrationQueue.Enqueue(clip, src);
    }

    public void PlayFootstep(float vol = 0.5f)
    {
        if (footstepSource && sfx_footsteps)
        {
            footstepSource.volume = vol;
            footstepSource.PlayOneShot(sfx_footsteps);
        }
    }

    // ============================================
    // COMMAND HANDLER (with REPEAT)
    // ============================================

    public void HandleCommand(VoiceCommand command)
    {
        if (micBlocked) return;
        if (command == VoiceCommand.None) return;

        Debug.Log("[GameDirector] Received: " + command);

        // ------------------------------------------------------
        // QUIT / EXIT — always allowed
        // ------------------------------------------------------
        if (command == VoiceCommand.Quit || command == VoiceCommand.Exit)
        {
            QuitGame();
            return;
        }

        // ------------------------------------------------------
        // ⭐ REPEAT command — replay last narration instantly
        // ------------------------------------------------------
        if (command == VoiceCommand.Repeat)
        {
            Debug.Log("[GameDirector] REPEAT requested.");

            AudioClip last = narrationQueue.lastClipPlayed;

            if (last != null)
            {
                narrationQueue.Enqueue(last, narrator);
            }
            else
            {
                Debug.Log("[GameDirector] No last clip to repeat.");
            }

            return;
        }

        // ------------------------------------------------------
        // Wrong-command SFX suppression
        // ------------------------------------------------------
        bool allowSfx = true;

        if (tutorialCompleted && runCaveFlow && room != null)
        {
            int idx = room.stepIndex;

            if (idx >= 0 && idx < room.expectedFlow.Length)
            {
                if (command != room.expectedFlow[idx])
                {
                    allowSfx = false; // RoomController will handle vo_wrong_direction
                }
            }
        }

        // TURN SFX (only if allowed)
        if (allowSfx &&
            (command == VoiceCommand.TurnLeft || command == VoiceCommand.TurnRight))
        {
            if (sfx_turn_direction && sfx2D)
                sfx2D.PlayOneShot(sfx_turn_direction, 1f);
        }

        // JUMP SFX (only if allowed)
        if (allowSfx && command == VoiceCommand.Jump)
        {
            if (sfx_jump && sfx2D)
                sfx2D.PlayOneShot(sfx_jump, 1f);
        }

        // ------------------------------------------------------
        // NORMAL COMMAND FLOW
        // ------------------------------------------------------
        switch (command)
        {
            case VoiceCommand.Start:
                StartGameFlow();
                break;

            case VoiceCommand.Help:
                HandleHelp();
                break;

            default:
                if (runCaveFlow && tutorialCompleted)
                    room.ApplyCommand(this, command);
                break;
        }
    }

    // ============================================
    // TUTORIAL FLOW
    // ============================================

    private void StartGameFlow()
    {
        if (tutorialCompleted) return;
        if (inTutorial) return;

        inTutorial = true;
        narrationQueue.Clear();

        StartCoroutine(RunTutorial());
    }

    private IEnumerator RunTutorial()
    {
        BlockMicForNarration();
        yield return StartCoroutine(tutorial.Intro(this));
    }

    public void OnTutorialFinished()
    {
        tutorialCompleted = true;
        inTutorial = false;

        if (vo_tutorial_ended)
            PlayVO(vo_tutorial_ended);

        room.ResetLevel(this);
        UnblockMicAfterNarration();
    }

    // ============================================
    // HELP
    // ============================================

    private void HandleHelp()
    {
        if (inTutorial)
            tutorial.RepeatHelpLine(narrationQueue);
        else
            hints?.PlayHint(narrationQueue);
    }

    // ============================================
    // QUIT
    // ============================================

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
