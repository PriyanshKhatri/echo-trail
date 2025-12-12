using UnityEngine;

public class KeyPickupTrigger : MonoBehaviour
{
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.7f);
    }
}
