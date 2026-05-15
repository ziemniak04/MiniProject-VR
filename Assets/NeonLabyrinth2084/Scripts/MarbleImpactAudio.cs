using UnityEngine;

namespace NeonLabyrinth2084
{
    public class MarbleImpactAudio : MonoBehaviour
    {
        public AudioSource audioSource;
        public CameraFollowShake cameraShake;
        public float maxExpectedVelocity = 12f;

        void OnCollisionEnter(Collision collision)
        {
            float impact = collision.relativeVelocity.magnitude;
            if (audioSource != null && impact > 1.2f)
            {
                audioSource.volume = Mathf.Clamp01(impact / maxExpectedVelocity);
                audioSource.pitch = Random.Range(0.85f, 1.15f);
                audioSource.Play();
            }
            if (cameraShake != null && impact > 5f)
                cameraShake.AddShake(Mathf.Clamp(impact / 60f, 0.04f, 0.18f));
        }
    }
}
