using System.Collections;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial VO")]
    public AudioClip vo_tut_move_turn;
    public AudioClip vo_tut_jump_crawl;
    public AudioClip vo_tut_pick_use;
    public AudioClip vo_tut_help_repeat;

    [Header("End of Tutorial VO")]
    public AudioClip vo_tutorial_ended;   // ⭐ NEW

    [Header("General")]
    public float gapBetweenLines = 0.2f;

    /// <summary>
    /// Entry point called by GameDirector.
    /// Plays all four tutorial lines in sequence.
    /// </summary>
    public IEnumerator Intro(GameDirector gd)
    {
        Debug.Log("[Tutorial] Starting Tutorial Sequence.");

        gd.BlockMicForNarration();

        // PLAY LINE 1
        yield return PlayTutorialLine(gd, vo_tut_move_turn);

        // PLAY LINE 2
        yield return PlayTutorialLine(gd, vo_tut_jump_crawl);

        // PLAY LINE 3
        yield return PlayTutorialLine(gd, vo_tut_pick_use);

        // PLAY LINE 4
        yield return PlayTutorialLine(gd, vo_tut_help_repeat);

        // ⭐ NEW — PLAY FINAL TUTORIAL ENDED VO
        if (vo_tutorial_ended)
        {
            gd.PlayVO(vo_tutorial_ended);
            yield return new WaitForSeconds(vo_tutorial_ended.length + 0.1f);
        }

        Debug.Log("[Tutorial] Tutorial finished.");

        // GameDirector will reset level + unblock mic
        gd.OnTutorialFinished();
    }


    /// <summary>
    /// Plays a single tutorial VO clip through the narrator.
    /// </summary>
    private IEnumerator PlayTutorialLine(GameDirector gd, AudioClip clip)
    {
        if (!clip)
        {
            Debug.LogWarning("[Tutorial] Missing tutorial clip.");
            yield break;
        }

        gd.BlockMicForNarration();

        gd.PlayVO(clip);

        yield return new WaitForSeconds(clip.length + gapBetweenLines);

        gd.UnblockMicAfterNarration();
    }


    /// <summary>
    /// Called when the player says "help" during tutorial.
    /// </summary>
    public void RepeatHelpLine(NarrationQueue queue)
    {
        if (!vo_tut_help_repeat) return;

        Debug.Log("[Tutorial] Repeating help line.");
        queue.Enqueue(vo_tut_help_repeat,
            FindObjectOfType<GameDirector>().narrator);
    }
}
