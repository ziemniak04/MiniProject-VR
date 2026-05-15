using UnityEngine;

namespace NeonLabyrinth2084
{
    public class CheckpointTrigger : MonoBehaviour
    {
        public Renderer beaconRenderer;
        public Color activatedColor = Color.cyan;
        bool activated;

        void OnTriggerEnter(Collider other)
        {
            if (activated || !other.CompareTag("Player"))
                return;
            activated = true;
            if (beaconRenderer != null)
                beaconRenderer.material.SetColor("_EmissionColor", activatedColor * 3f);
            if (NeonGameManager.Instance != null)
                NeonGameManager.Instance.SetCheckpoint(transform.position);
        }
    }
}
