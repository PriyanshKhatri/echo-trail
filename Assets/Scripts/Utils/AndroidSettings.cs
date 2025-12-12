#if UNITY_ANDROID
using UnityEngine;

public static class AndroidSettings
{
    public static void OpenAppSettings()
    {
#if !UNITY_EDITOR
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                string packageName = activity.Call<string>("getPackageName");
                
                using (var uri = new AndroidJavaClass("android.net.Uri").CallStatic<AndroidJavaObject>("parse", "package:" + packageName))
                using (var intent = new AndroidJavaObject("android.content.Intent", "android.settings.APPLICATION_DETAILS_SETTINGS", uri))
                {
                    intent.Call<AndroidJavaObject>("addCategory", "android.intent.category.DEFAULT");
                    intent.Call<AndroidJavaObject>("addFlags", 0x10000000);
                    
                    activity.Call("startActivity", intent);
                    Debug.Log("[AndroidSettings] Opened app settings");
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("[AndroidSettings] Error: " + e.Message);
        }
#endif
    }
}
#endif