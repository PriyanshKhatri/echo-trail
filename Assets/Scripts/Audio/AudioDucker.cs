// Assets/Scripts/Audio/AudioDucker.cs
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class AudioDucker : MonoBehaviour
{
    [Header("Assign your loop sources here (Ambience)")]
    public AudioSource[] ambienceSources;

    [Header("Assign your one-shot SFX sources here")]
    public AudioSource[] sfxSources;

    [Header("Ducking amounts (multipliers)")]
    [Tooltip("Ambience volume will be multiplied by this during VO")]
    [Range(0.1f, 1f)] public float ambienceDuckAmount = 0.6f;   // 40% dip
    [Tooltip("SFX volume will be multiplied by this during VO")]
    [Range(0.1f, 1f)] public float sfxDuckAmount = 0.8f;         // 20% dip

    [Header("Fade time (seconds)")]
    [Range(0.05f, 1f)] public float fadeTime = 0.3f;

    float[] ambienceOrig;
    float[] sfxOrig;
    Coroutine current;

    void Awake()
    {
        ambienceOrig = new float[ambienceSources.Length];
        for (int i = 0; i < ambienceSources.Length; i++)
            ambienceOrig[i] = ambienceSources[i] ? ambienceSources[i].volume : 1f;

        sfxOrig = new float[sfxSources.Length];
        for (int i = 0; i < sfxSources.Length; i++)
            sfxOrig[i] = sfxSources[i] ? sfxSources[i].volume : 1f;
    }

    public void DuckAll()
    {
        if (current != null) StopCoroutine(current);
        current = StartCoroutine(FadeRoutine(duck: true));
    }

    public void RestoreAll()
    {
        if (current != null) StopCoroutine(current);
        current = StartCoroutine(FadeRoutine(duck: false));
    }

    IEnumerator FadeRoutine(bool duck)
    {
        float t = 0f;
        float[] ambStart = new float[ambienceSources.Length];
        float[] sfxStart = new float[sfxSources.Length];

        for (int i = 0; i < ambienceSources.Length; i++)
            ambStart[i] = ambienceSources[i] ? ambienceSources[i].volume : 1f;
        for (int i = 0; i < sfxSources.Length; i++)
            sfxStart[i] = sfxSources[i] ? sfxSources[i].volume : 1f;

        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / fadeTime);

            for (int i = 0; i < ambienceSources.Length; i++)
                if (ambienceSources[i])
                    ambienceSources[i].volume = Mathf.Lerp(
                        ambStart[i],
                        duck ? ambienceOrig[i] * ambienceDuckAmount : ambienceOrig[i],
                        k
                    );

            for (int i = 0; i < sfxSources.Length; i++)
                if (sfxSources[i])
                    sfxSources[i].volume = Mathf.Lerp(
                        sfxStart[i],
                        duck ? sfxOrig[i] * sfxDuckAmount : sfxOrig[i],
                        k
                    );

            yield return null;
        }

        current = null;
    }

    void OnDisable()
    {
        // safety: restore volumes if object is disabled during a duck
        for (int i = 0; i < ambienceSources.Length; i++)
            if (ambienceSources[i]) ambienceSources[i].volume = ambienceOrig[i];
        for (int i = 0; i < sfxSources.Length; i++)
            if (sfxSources[i]) sfxSources[i].volume = sfxOrig[i];
    }

    // ✅ Added helper for GameDirector
    public void ForceRestore()
    {
        // Immediately restores ambience & SFX to original volumes (no fade)
        for (int i = 0; i < ambienceSources.Length; i++)
            if (ambienceSources[i]) ambienceSources[i].volume = ambienceOrig[i];

        for (int i = 0; i < sfxSources.Length; i++)
            if (sfxSources[i]) sfxSources[i].volume = sfxOrig[i];
    }
}
