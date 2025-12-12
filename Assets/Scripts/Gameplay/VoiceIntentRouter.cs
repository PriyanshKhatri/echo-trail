using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class VoiceIntentRouter : MonoBehaviour
{
    public event Action<VoiceCommand> OnCommand;

    // --- MIC BLOCKING DURING NARRATION ---
    private bool micBlocked = false;

    // --- DEBOUNCE ---
    private float lastFireTime = -999f;
    private const float debounceSeconds = 0.45f;

    // ============================================================
    // PUBLIC: Block mic when narration starts
    // ============================================================
    public void BlockMic()
    {
        if (!micBlocked)
            Debug.Log("[Router] MIC BLOCKED");
        micBlocked = true;
    }

    // ============================================================
    // PUBLIC: Unblock mic when narration ends
    // ============================================================
    public void UnblockMic()
    {
        if (micBlocked)
            Debug.Log("[Router] MIC UNBLOCKED");

        micBlocked = false;

        // Resume listening
        EnableListening();
    }

    // ============================================================
    // ROUTE RAW TEXT (fallback for debugging)
    // ============================================================
    public void RouteRawText(string text)
    {
        if (micBlocked) return;
        if (string.IsNullOrWhiteSpace(text)) return;

        text = Normalize(text);

        // Debounce
        float now = Time.unscaledTime;
        if (now - lastFireTime < debounceSeconds) return;

        VoiceCommand cmd = MapIntent(text);

        if (cmd != VoiceCommand.None)
        {
            lastFireTime = now;
            Debug.Log("[Router] " + cmd);
            OnCommand?.Invoke(cmd);
        }
        else
        {
            Debug.Log("[Router] No match for: " + text);
        }
    }

    // ============================================================
    // INTENT MAPPING (Rhino + manual text)
    // ============================================================
    private VoiceCommand MapIntent(string text)
    {
        return text switch
        {
            // --- Meta ---
            "start" or "start_game" or "begin" or "play" => VoiceCommand.Start,
            "quit" or "exit" => VoiceCommand.Quit,
            "retry" or "restart" => VoiceCommand.Retry,          // ⭐ ADDED

            // --- Movement ---
            "walk" or "go" or "move" or "forward" or "walk_twice" => VoiceCommand.Walk,
            "run" => VoiceCommand.Run,
            "back" or "go_back" => VoiceCommand.Back,

            // --- Turns ---
            "turn_left" or "left" => VoiceCommand.TurnLeft,
            "turn_right" or "right" => VoiceCommand.TurnRight,
            "turn_around" => VoiceCommand.TurnAround,

            // --- Actions ---
            "jump" => VoiceCommand.Jump,
            "crawl" => VoiceCommand.Crawl,
            "pick_key" or "pick up key" => VoiceCommand.PickUpKey,
            "use_key" or "use key" => VoiceCommand.UseKey,

            // --- Help ---
            "help" => VoiceCommand.Help,

            _ => VoiceCommand.None
        };
    }

    // ============================================================
    // HANDLE RHINO INTENT DIRECTLY
    // ============================================================
    public void HandleCommand(string intent, Dictionary<string, string> slots)
    {
        if (micBlocked)
        {
            Debug.Log("[Router] Ignoring Rhino intent (mic blocked): " + intent);
            return;
        }

        Debug.Log("[Router] Rhino intent received: " + intent);

        // ⭐ Rhino tries to parse directly into VoiceCommand enum
        if (Enum.TryParse(intent, true, out VoiceCommand cmd))
        {
            OnCommand?.Invoke(cmd);
            return;
        }

        // Fallback: manual mapping
        RouteRawText(intent);
    }

    // ============================================================
    // ENABLE RHINO LISTENING
    // ============================================================
    public void EnableListening()
    {
        if (micBlocked)
        {
            Debug.Log("[Router] Not enabling listening (mic blocked).");
            return;
        }

        var pico = GetComponentInChildren<PicoRhinoController>();
        if (pico)
        {
            Debug.Log("[Router] Enabling Rhino listening...");
            pico.EnableListening();
        }
        else
        {
            Debug.LogWarning("[Router] No PicoRhinoController found!");
        }
    }

    // ============================================================
    // HELPER: Normalization
    // ============================================================
    private static string Normalize(string s)
    {
        s = s.ToLowerInvariant().Trim();
        s = Regex.Replace(s, @"[^\w\s]", " ");
        s = Regex.Replace(s, @"\s+", " ");
        return s;
    }
}
