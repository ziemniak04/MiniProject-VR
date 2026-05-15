using UnityEngine;

namespace NeonLabyrinth2084
{
    public class KillZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && NeonGameManager.Instance != null)
                NeonGameManager.Instance.Respawn();
        }
    }
}
