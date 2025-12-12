using UnityEngine;
using System.Collections;

public static class MicUtil
{
    // Tracks if permission was denied by the user
    public static bool Denied { get; private set; } = false;

    // READY = true if the microphone is usable
    public static bool Ready
    {
        get
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone);
#else
            return Microphone.devices != null && Microphone.devices.Length > 0;
#endif
        }
    }

    // REQUEST PERMISSION (ANDROID) OR SIMULATE IN EDITOR
    public static IEnumerator RequestMicPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Denied = false;

        // If not authorized → request permission
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
        {
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
            yield return new WaitForSeconds(1f); // time for dialog
        }

        // After dialog result:
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
            Denied = true;
        else
            Denied = false;

#else
        // UNITY EDITOR — Simulate GRANTED
        Debug.Log("[MicUtil] Editor mode → Simulating microphone permission GRANTED.");
        Denied = false;
        yield return null;
#endif
    }

    // Helper: textual status
    public static string Status()
    {
        if (Denied) return "Denied";
        if (Ready) return "Granted";
        return "Not Requested";
    }
}
