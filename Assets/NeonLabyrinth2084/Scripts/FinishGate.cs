using UnityEngine;

namespace NeonLabyrinth2084
{
    public class FinishGate : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && NeonGameManager.Instance != null)
                NeonGameManager.Instance.Finish();
        }
    }
}
