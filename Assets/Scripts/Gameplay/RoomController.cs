using System.Collections;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;
    public Transform puddle;
    public Transform gateLog;

    // TWO KEY POIs
    public Transform keyDiscoverPOI;
    public Transform keyPickupPOI;

    // TURRET & EXIT
    public Transform turretZone;
    public Transform exitStairs;

    [Header("Config")]
    public float stepDistance = 2f;
    public float nearDist = 0.8f;
    public float faceTurn = 90f;

    [Header("3D SFX Sources")]
    public AudioSource turretSfxSource;
    public AudioSource exitCreakSource;

    [Header("VO Clips")]
    public AudioClip vo_player_puddle_splash;
    public AudioClip vo_player_puddle_clear;
    public AudioClip vo_logObstacle_ahead;
    public AudioClip vo_player_key_discover;
    public AudioClip vo_player_key_picked;
    public AudioClip vo_player_ouch_turret;
    public AudioClip vo_narr_trap_use_key;
    public AudioClip vo_player_finally_wind;

    [Header("Final Exit VO")]
    public AudioClip vo_reached_exit;
    public AudioClip vo_exit_final_narr;
    public AudioClip sfx_exit_orchestral_win;

    [Header("SFX Clips")]
    public AudioClip sfx_puddle_splash;
    public AudioClip sfx_keys_jangle;
    public AudioClip sfx_mech_shutdown;

    [Header("Wrong Direction")]
    public AudioClip vo_wrong_direction;

    // ===== STATE =====
    private bool atPuddle = false;
    private bool clearedPuddle = false;
    private bool clearedLog = false;
    private bool hasKey = false;
    private bool turretsOff = false;

    int moveCount = 0;
    int postLogMoves = 0;
    int splashMoveIndex = -1;

    bool playedPuddleSplash = false;
    bool playedPuddleClear = false;
    bool playedLogAhead = false;
    bool playedKeyDiscovery = false;
    bool playedTurretOuch = false;   // kept
    // bool playedTurretHint = false;  <-- REMOVED (fix for warning)

    bool keyPickupVOFinished = false;
    bool finalSequenceStarted = false;
    bool pendingExitAfterWalk = false;

    // ===== FLOW CONTROL =====
    [HideInInspector] public int stepIndex = 0;

    public readonly VoiceCommand[] expectedFlow = new VoiceCommand[]
    {
        VoiceCommand.Walk,
        VoiceCommand.Walk,
        VoiceCommand.TurnRight,
        VoiceCommand.Walk,
        VoiceCommand.Walk,
        VoiceCommand.Jump,
        VoiceCommand.Walk,
        VoiceCommand.TurnLeft,
        VoiceCommand.Walk,
        VoiceCommand.PickUpKey,
        VoiceCommand.Walk,
        VoiceCommand.TurnRight,
        VoiceCommand.Walk,
        VoiceCommand.Walk,
        VoiceCommand.UseKey,
        VoiceCommand.Walk
    };

    // States for Hint System
    public bool AtPuddle => atPuddle;
    public bool ClearedPuddle => clearedPuddle;
    public bool ClearedLog => clearedLog;
    public bool HasKey => hasKey;
    public bool TurretsOff => turretsOff;

    void Start()
    {
        if (!player) player = GameObject.Find("Player")?.transform;
    }

    // ============================================================
    // RESET
    // ============================================================
    public void ResetLevel(GameDirector gd)
    {
        player.position = Vector3.zero;
        player.rotation = Quaternion.identity;

        moveCount = 0;
        postLogMoves = 0;
        splashMoveIndex = -1;

        atPuddle = clearedPuddle = clearedLog = hasKey = turretsOff = false;

        playedPuddleSplash = playedPuddleClear =
        playedLogAhead = playedKeyDiscovery =
        playedTurretOuch = false;

        keyPickupVOFinished = false;
        finalSequenceStarted = false;
        pendingExitAfterWalk = false;

        stepIndex = 0;

        Debug.Log("[RoomController] Reset complete. Say 'walk' to begin.");
    }

    // ============================================================
    // COMMAND HANDLER
    // ============================================================
    public void ApplyCommand(GameDirector gd, VoiceCommand cmd)
    {
        if (finalSequenceStarted)
            return;

        // EXIT / QUIT special case
        if (cmd == VoiceCommand.Exit || cmd == VoiceCommand.Quit)
            return;

        // WRONG COMMAND HANDLING
        if (stepIndex < expectedFlow.Length)
        {
            VoiceCommand expected = expectedFlow[stepIndex];

            if (cmd != expected)
            {
                Debug.Log($"[RoomController] WRONG COMMAND. Expected {expected}, got {cmd}");

                if (vo_wrong_direction != null)
                {
                    gd.BlockMicForNarration();
                    gd.PlayVO(vo_wrong_direction);
                    StartCoroutine(UnblockAfterWrong(gd, vo_wrong_direction.length + 0.1f));
                }

                return; // STOP — wrong command means no movement/SFX
            }

            // Correct
            stepIndex++;
        }
        else
        {
            return; // Scripted flow done
        }

        // NORMAL EXECUTION
        switch (cmd)
        {
            case VoiceCommand.Walk:
                MoveForward(gd);
                if (turretsOff && pendingExitAfterWalk && !finalSequenceStarted)
                {
                    finalSequenceStarted = true;
                    pendingExitAfterWalk = false;
                    StartCoroutine(ExitFinalSequence(gd));
                }
                break;

            case VoiceCommand.Run:
                MoveForward(gd, true);
                if (turretsOff && pendingExitAfterWalk && !finalSequenceStarted)
                {
                    finalSequenceStarted = true;
                    pendingExitAfterWalk = false;
                    StartCoroutine(ExitFinalSequence(gd));
                }
                break;

            case VoiceCommand.Back:
                MoveBack();
                break;

            case VoiceCommand.TurnLeft:
                Turn(-1);
                break;

            case VoiceCommand.TurnRight:
                Turn(1);
                break;

            case VoiceCommand.TurnAround:
                Turn(2);
                break;

            case VoiceCommand.Jump:
            case VoiceCommand.Crawl:
                TryClearLog();
                break;

            case VoiceCommand.PickUpKey:
                TryPickupKey(gd);
                break;

            case VoiceCommand.UseKey:
                TryUseKey(gd);
                break;
        }

        CheckNarrativeBeats(gd);
    }

    private IEnumerator UnblockAfterWrong(GameDirector gd, float delay)
    {
        yield return new WaitForSeconds(delay);
        gd.UnblockMicAfterNarration();
    }

    // ============================================================
    // MOVEMENT
    // ============================================================
    void MoveForward(GameDirector gd, bool fast = false)
    {
        float dist = stepDistance * (fast ? 1.8f : 1f);
        player.position += player.forward * dist;

        gd.PlayFootstep(0.55f);

        moveCount++;
        if (clearedLog) postLogMoves++;

        if (!playedPuddleSplash && moveCount >= 2 && DistTo(puddle) < 1.2f)
        {
            playedPuddleSplash = true;
            atPuddle = true;
            splashMoveIndex = moveCount;

            gd.BlockMicForNarration();

            var p = puddle.GetComponent<AudioSource>();
            if (p)
            {
                p.volume = 1.4f;
                gd.PlaySFX(sfx_puddle_splash, p);
            }

            StartCoroutine(PlayVOAfterFootstep(gd, vo_player_puddle_splash));
        }
    }

    void MoveBack() =>
        player.position -= player.forward * stepDistance;

    void Turn(int quarterTurns) =>
        player.Rotate(0f, faceTurn * quarterTurns, 0f);

    // ============================================================
    // LOG CLEAR
    // ============================================================
    void TryClearLog()
    {
        if (playedLogAhead && !clearedLog && DistTo(gateLog) < 1.4f)
        {
            clearedLog = true;
            postLogMoves = 0;
        }
    }

    // ============================================================
    // PICKUP KEY
    // ============================================================
    void TryPickupKey(GameDirector gd)
    {
        if (!clearedLog || hasKey) return;

        if (DistTo(keyPickupPOI) < 1.3f)
        {
            hasKey = true;

            gd.BlockMicForNarration();

            var src = keyPickupPOI.GetComponent<AudioSource>();
            if (src)
            {
                src.volume = 1.45f;
                gd.PlaySFX(sfx_keys_jangle, src);
            }

            StartCoroutine(KeyPickupSequence(gd));
        }
    }

    IEnumerator KeyPickupSequence(GameDirector gd)
    {
        yield return new WaitForSeconds(0.1f);

        gd.PlayVO(vo_player_key_picked);
        yield return new WaitForSeconds(vo_player_key_picked.length + 0.1f);

        keyPickupVOFinished = true;
        gd.UnblockMicAfterNarration();
    }

    // ============================================================
    // USE KEY
    // ============================================================
    void TryUseKey(GameDirector gd)
    {
        if (!hasKey) return;
        if (DistTo(turretZone) > 4.5f) return;

        if (!turretsOff)
        {
            turretsOff = true;

            gd.BlockMicForNarration();

            if (sfx_mech_shutdown && turretSfxSource)
            {
                turretSfxSource.volume = 1.5f;
                gd.PlaySFX(sfx_mech_shutdown, turretSfxSource);
            }

            StartCoroutine(PlayVOAfterFootstep(gd, vo_player_finally_wind));
        }
    }

    // ============================================================
    // STORY BEATS
    // ============================================================
    void CheckNarrativeBeats(GameDirector gd)
    {
        // Puddle resolve
        if (playedPuddleSplash && atPuddle && !clearedPuddle)
        {
            bool facingRight = Vector3.Dot(player.forward, Vector3.right) > 0.8f;
            bool walkedAfter = moveCount > splashMoveIndex;

            Vector3 target = puddle.position + Vector3.right * 2f;
            float d = Vector3.Distance(player.position, target);

            if (facingRight && walkedAfter && d < 1.4f)
            {
                clearedPuddle = true;
                atPuddle = false;

                if (!playedPuddleClear)
                {
                    playedPuddleClear = true;
                    gd.BlockMicForNarration();
                    StartCoroutine(PlayVOAfterFootstep(gd, vo_player_puddle_clear));
                }
            }
        }

        // Log ahead cue
        if (clearedPuddle && !playedLogAhead && DistTo(gateLog) < 1.4f)
        {
            playedLogAhead = true;

            float delay = 0f;
            var logAudio = gateLog.GetComponent<AudioSource>();

            if (logAudio && logAudio.clip)
            {
                logAudio.volume = 1.45f;
                delay = logAudio.clip.length;
                logAudio.Play();
            }

            gd.BlockMicForNarration();
            StartCoroutine(LogThenVO(gd, delay));
        }

        // Key discovery
        if (clearedLog && !playedKeyDiscovery && DistTo(keyDiscoverPOI) < 1.7f)
        {
            playedKeyDiscovery = true;

            var a = keyDiscoverPOI.GetComponent<AudioSource>();
            if (a)
            {
                a.volume = 1.45f;
                a.clip = sfx_keys_jangle;
                a.Play();
            }

            gd.BlockMicForNarration();
            StartCoroutine(PlayVOAfterFootstep(gd, vo_player_key_discover));
        }

        // Turret danger
        if (hasKey && keyPickupVOFinished && !turretsOff && DistTo(turretZone) < 2.5f)
        {
            if (!playedTurretOuch)
            {
                playedTurretOuch = true;

                gd.BlockMicForNarration();

                float warnDur = 0f;
                if (turretSfxSource && turretSfxSource.clip)
                {
                    turretSfxSource.volume = 1.4f;
                    warnDur = turretSfxSource.clip.length;
                    turretSfxSource.Play();
                }

                StartCoroutine(TurretSequence(gd, warnDur));
            }
        }
    }

    IEnumerator LogThenVO(GameDirector gd, float delay)
    {
        yield return new WaitForSeconds(delay + 0.05f);
        StartCoroutine(PlayVOAfterFootstep(gd, vo_logObstacle_ahead));
    }

    IEnumerator TurretSequence(GameDirector gd, float warnDur)
    {
        yield return new WaitForSeconds(warnDur + 0.05f);

        StartCoroutine(PlayVOAfterFootstep(gd, vo_player_ouch_turret));
        yield return new WaitForSeconds(vo_player_ouch_turret.length + 0.25f);

        StartCoroutine(PlayVOAfterFootstep(gd, vo_narr_trap_use_key));
    }

    // ============================================================
    // FINAL EXIT SEQUENCE
    // ============================================================
    IEnumerator ExitFinalSequence(GameDirector gd)
    {
        gd.BlockMicForNarration();

        if (exitCreakSource && exitCreakSource.clip)
        {
            exitCreakSource.volume = 1.45f;
            exitCreakSource.Play();
            yield return new WaitForSeconds(5f);
            exitCreakSource.Stop();
        }

        if (vo_reached_exit)
        {
            gd.PlayVO(vo_reached_exit);
            yield return new WaitForSeconds(vo_reached_exit.length + 0.1f);
        }

        if (vo_exit_final_narr)
        {
            gd.PlayVO(vo_exit_final_narr);
            yield return new WaitForSeconds(vo_exit_final_narr.length + 0.1f);
        }

        if (sfx_exit_orchestral_win && gd.sfx2D)
        {
            gd.PlaySFX(sfx_exit_orchestral_win, gd.sfx2D);
            yield return new WaitForSeconds(sfx_exit_orchestral_win.length + 0.2f);
        }

        gd.UnblockMicAfterNarration();
    }

    // ============================================================
    // HELPERS
    // ============================================================
    float DistTo(Transform t)
    {
        if (!t || !player) return 999f;
        return Vector3.Distance(player.position, t.position);
    }

    IEnumerator PlayVOAfterFootstep(GameDirector gd, AudioClip clip)
    {
        yield return new WaitForSeconds(0.12f);

        gd.PlayVO(clip);
        yield return new WaitForSeconds(clip.length + 0.1f);

        if (clip == vo_player_finally_wind)
            pendingExitAfterWalk = true;

        gd.UnblockMicAfterNarration();
    }
}
