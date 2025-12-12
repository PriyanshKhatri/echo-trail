using UnityEngine;

public class LogObstacleTrigger : MonoBehaviour
{
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(2,1,2));
    }
}
