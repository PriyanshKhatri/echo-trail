using UnityEngine;
using UnityEditor;

public class FindMissingScripts
{
    [MenuItem("Tools/Find Missing Scripts in Scene")]
    public static void Find()
    {
        GameObject[] objects = GameObject.FindObjectsOfType<GameObject>();
        int count = 0;

        foreach (GameObject go in objects)
        {
            Component[] comps = go.GetComponents<Component>();

            foreach (Component c in comps)
            {
                if (c == null)
                {
                    Debug.LogError($"❌ Missing script FOUND on GameObject: {go.name}", go);
                    count++;
                }
            }
        }

        if (count == 0)
            Debug.Log("✅ No missing scripts in this scene.");
        else
            Debug.Log($"❌ TOTAL missing scripts: {count}");
    }
}
