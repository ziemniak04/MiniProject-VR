using UnityEngine;

namespace NeonLabyrinth2084
{
    public class FanZone : MonoBehaviour
    {
        public Vector3 localForce = new Vector3(0f, 0f, 16f);
        public float pulse = 4f;

        void OnTriggerStay(Collider other)
        {
            Rigidbody body = other.attachedRigidbody;
            if (body == null || !other.CompareTag("Player"))
                return;
            float strength = 1f + Mathf.Sin(Time.time * pulse) * 0.25f;
            body.AddForce(transform.TransformDirection(localForce) * strength, ForceMode.Acceleration);
        }
    }
}
