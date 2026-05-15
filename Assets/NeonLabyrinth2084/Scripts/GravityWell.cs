using UnityEngine;

namespace NeonLabyrinth2084
{
    public class GravityWell : MonoBehaviour
    {
        public float pullStrength = 11f;
        public float radius = 4.6f;
        public float maxPullAcceleration = 8f;
        public float innerDeadZone = 0.75f;
        public float swirlStrength = 1.15f;
        public bool planarPull = true;
        public Light pulseLight;
        Transform board;
        Vector3 baseScale;
        LineRenderer rangeRing;

        void Start()
        {
            BoardTiltController boardController = FindFirstObjectByType<BoardTiltController>();
            if (boardController != null)
                board = boardController.transform;
            baseScale = transform.localScale;
            EnsureRangeRing();
        }

        void Update()
        {
            if (pulseLight != null)
                pulseLight.intensity = 1.25f + Mathf.Sin(Time.time * 3.2f) * 0.35f;
            transform.Rotate(0f, 70f * Time.deltaTime, 0f, Space.Self);
            transform.localScale = baseScale * (1f + Mathf.Sin(Time.time * 3.2f) * 0.045f);
            UpdateRangeRing();
        }

        void FixedUpdate()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            foreach (Collider hit in hits)
            {
                if (!hit.CompareTag("Player"))
                    continue;
                Rigidbody body = hit.attachedRigidbody;
                if (body == null)
                    continue;
                Vector3 toWell = transform.position - body.position;
                Vector3 up = board != null ? board.up : Vector3.up;
                if (planarPull)
                    toWell = Vector3.ProjectOnPlane(toWell, up);

                float distance = toWell.magnitude;
                if (distance < 0.001f || distance < innerDeadZone)
                    continue;

                float distanceFactor = 1f - Mathf.Clamp01((distance - innerDeadZone) / Mathf.Max(0.01f, radius - innerDeadZone));
                float smoothFactor = distanceFactor * distanceFactor * (3f - 2f * distanceFactor);
                Vector3 pull = toWell.normalized * Mathf.Min(maxPullAcceleration, pullStrength * smoothFactor);
                Vector3 swirl = Vector3.Cross(up, toWell.normalized) * (swirlStrength * smoothFactor);
                body.AddForce(pull + swirl, ForceMode.Acceleration);
            }
        }

        void EnsureRangeRing()
        {
            GameObject ring = new GameObject("Gravity Well Range Ring");
            Transform ringParent = transform.parent != null ? transform.parent : transform;
            ring.transform.SetParent(ringParent, false);
            ring.transform.localPosition = transform.localPosition + Vector3.down * 0.44f;
            rangeRing = ring.AddComponent<LineRenderer>();
            rangeRing.loop = true;
            rangeRing.useWorldSpace = false;
            rangeRing.positionCount = 72;
            rangeRing.startWidth = 0.045f;
            rangeRing.endWidth = 0.045f;
            rangeRing.material = new Material(Shader.Find("Sprites/Default"));
            rangeRing.startColor = new Color(0.15f, 0.9f, 1f, 0.55f);
            rangeRing.endColor = new Color(1f, 0.15f, 0.85f, 0.55f);
            UpdateRangeRing();
        }

        void UpdateRangeRing()
        {
            if (rangeRing == null)
                return;

            float shownRadius = radius * (0.98f + Mathf.Sin(Time.time * 2.1f) * 0.025f);
            for (int i = 0; i < rangeRing.positionCount; i++)
            {
                float angle = (Mathf.PI * 2f * i) / rangeRing.positionCount;
                rangeRing.SetPosition(i, new Vector3(Mathf.Cos(angle) * shownRadius, 0f, Mathf.Sin(angle) * shownRadius));
            }
        }
    }
}
