using UnityEngine;

public class TurretZoneTrigger : MonoBehaviour
{
    [Header("Audio hookup (use one of the two)")]
    public AudioSource turretAudioSource; // Drag POI_TurretZone's AudioSource here
    public AudioClip turretWarningClip;   // Or drag the clip here and we'll call PlayOneShot on the source above

    [Header("Anti-spam")]
    public bool playOnlyOnce = true;
    public float cooldownSeconds = 2f;

    bool hasPlayed;
    float lastPlayTime = -999f;

    // Call this method wherever your game logic decides "we entered the turret zone"
    public void OnTurretZoneEntered()
    {
        if (playOnlyOnce && hasPlayed) return;
        if (Time.time - lastPlayTime < cooldownSeconds) return;

        if (turretAudioSource == null)
        {
            Debug.LogWarning("[TurretZoneTrigger] No AudioSource assigned.");
            return;
        }

        if (turretWarningClip != null)
        {
            turretAudioSource.PlayOneShot(turretWarningClip);
        }
        else
        {
            // If you put the clip on the AudioSource’s 'clip' field
            turretAudioSource.Play();
        }

        hasPlayed = true;
        lastPlayTime = Time.time;
    }
}
