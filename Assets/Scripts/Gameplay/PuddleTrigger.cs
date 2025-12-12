using UnityEngine;

public class PuddleTrigger : MonoBehaviour
{
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 1.0f);
    }
}
