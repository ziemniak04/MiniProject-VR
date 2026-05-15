using UnityEngine;

namespace NeonLabyrinth2084
{
    public class PistonObstacle : MonoBehaviour
    {
        public Vector3 localTravel = new Vector3(0f, 0f, 2f);
        public float speed = 1.6f;
        Rigidbody body;
        Vector3 startPosition;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            startPosition = transform.position;
        }

        void FixedUpdate()
        {
            Vector3 target = startPosition + transform.TransformDirection(localTravel) * ((Mathf.Sin(Time.time * speed) + 1f) * 0.5f);
            if (body != null)
                body.MovePosition(target);
            else
                transform.position = target;
        }
    }
}
