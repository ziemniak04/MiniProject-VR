using UnityEngine;

namespace NeonLabyrinth2084
{
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 localTravel = new Vector3(3f, 0f, 0f);
        public float speed = 1f;
        Vector3 startPosition;

        void Start()
        {
            startPosition = transform.localPosition;
        }

        void FixedUpdate()
        {
            transform.localPosition = startPosition + localTravel * ((Mathf.Sin(Time.time * speed) + 1f) * 0.5f);
        }
    }
}
