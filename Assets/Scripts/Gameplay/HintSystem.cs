using UnityEngine;

public class HintSystem : MonoBehaviour
{
    public RoomController room;

    [Header("Hint Clips")]
    public AudioClip hint_pickup_key;
    public AudioClip hint_overcome_obstacle;
    public AudioClip hint_use_key;
    public AudioClip hint_exit;

    public AudioSource narrator;

    void Start()
    {
        if (!room) room = FindObjectOfType<RoomController>();
        if (!narrator)
        {
            var gd = FindObjectOfType<GameDirector>();
            if (gd) narrator = gd.narrator;
        }
    }

    public void PlayHint(NarrationQueue queue)
    {
        if (!room || !narrator) return;

        // 1️⃣ Obstactle not cleared → give log hint
        if (!room.ClearedLog)
        {
            if (hint_overcome_obstacle)
                queue.Enqueue(hint_overcome_obstacle, narrator);
            return;
        }

        // 2️⃣ Needs to pick key
        if (!room.HasKey)
        {
            if (hint_pickup_key)
                queue.Enqueue(hint_pickup_key, narrator);
            return;
        }

        // 3️⃣ Needs to use key at turret
        if (room.HasKey && !room.TurretsOff)
        {
            if (hint_use_key)
                queue.Enqueue(hint_use_key, narrator);
            return;
        }

        // 4️⃣ Final hint
        if (hint_exit)
            queue.Enqueue(hint_exit, narrator);
    }
}
