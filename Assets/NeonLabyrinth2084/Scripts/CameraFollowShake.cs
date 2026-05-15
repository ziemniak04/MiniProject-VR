using UnityEngine;

namespace NeonLabyrinth2084
{
    public class CameraFollowShake : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 8f, -8f);
        public float followSpeed = 5f;
        public float rotationSpeed = 8f;
        public float shakeDecay = 8f;

        float shake;
        bool replayView;

        void LateUpdate()
        {
            if (replayView || target == null)
                return;

            // Smooth position follow
            Vector3 desired = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desired, followSpeed * Time.deltaTime);

            // Smooth rotation instead of hard LookAt
            Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Camera shake (very subtle, decays fast)
            if (shake > 0f)
            {
                transform.position += Random.insideUnitSphere * shake;
                shake = Mathf.MoveTowards(shake, 0f, shakeDecay * Time.deltaTime);
            }
        }

        public void AddShake(float amount)
        {
            shake = Mathf.Max(shake, amount);
        }

        public void BeginReplayView()
        {
            replayView = true;
            transform.position = new Vector3(0f, 24f, -4f);
            transform.rotation = Quaternion.Euler(78f, 0f, 0f);
        }
    }
}
