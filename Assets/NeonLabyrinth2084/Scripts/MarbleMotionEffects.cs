using UnityEngine;

namespace NeonLabyrinth2084
{
    public class MarbleMotionEffects : MonoBehaviour
    {
        public Transform board;
        public Color slowColor = new Color(0.2f, 0.9f, 1f, 1f);
        public Color fastColor = new Color(1f, 0.15f, 0.85f, 1f);
        public float speedForFullEffect = 12f;

        Rigidbody body;
        TrailRenderer trail;
        ParticleSystem sparks;
        Light pulseLight;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            EnsureTrail();
            EnsureSparks();
            EnsureLight();
        }

        void Update()
        {
            float speed = body != null ? body.linearVelocity.magnitude : 0f;
            float amount = Mathf.Clamp01(speed / speedForFullEffect);
            Color effectColor = Color.Lerp(slowColor, fastColor, amount);

            if (trail != null)
            {
                trail.startColor = effectColor;
                trail.endColor = new Color(effectColor.r, effectColor.g, effectColor.b, 0f);
                trail.time = Mathf.Lerp(0.18f, 0.7f, amount);
                trail.startWidth = Mathf.Lerp(0.03f, 0.14f, amount);
            }

            if (pulseLight != null)
            {
                pulseLight.color = effectColor;
                pulseLight.intensity = Mathf.Lerp(0.35f, 2.4f, amount);
                pulseLight.range = Mathf.Lerp(1.8f, 4.5f, amount);
            }

            if (sparks != null)
            {
                var emission = sparks.emission;
                emission.rateOverTime = IsGrounded() ? Mathf.Lerp(0f, 42f, amount) : 0f;
                var main = sparks.main;
                main.startColor = effectColor;
            }
        }

        bool IsGrounded()
        {
            Vector3 up = board != null ? board.up : Vector3.up;
            return Physics.Raycast(transform.position + up * 0.08f, -up, 0.95f);
        }

        void EnsureTrail()
        {
            trail = GetComponent<TrailRenderer>();
            if (trail == null)
                trail = gameObject.AddComponent<TrailRenderer>();

            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.time = 0.35f;
            trail.minVertexDistance = 0.05f;
            trail.autodestruct = false;
            trail.emitting = true;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        void EnsureSparks()
        {
            Transform existing = transform.Find("Rolling Sparks");
            GameObject sparkObject = existing != null ? existing.gameObject : new GameObject("Rolling Sparks");
            sparkObject.transform.SetParent(transform, false);
            sparkObject.transform.localPosition = Vector3.down * 0.32f;

            sparks = sparkObject.GetComponent<ParticleSystem>();
            if (sparks == null)
                sparks = sparkObject.AddComponent<ParticleSystem>();

            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = sparks.main;
            main.loop = true;
            main.startLifetime = 0.22f;
            main.startSpeed = 0.55f;
            main.startSize = 0.055f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = sparks.emission;
            emission.rateOverTime = 0f;

            var shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.22f;

            var renderer = sparks.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            if (!sparks.isPlaying)
                sparks.Play();
        }

        void EnsureLight()
        {
            pulseLight = GetComponentInChildren<Light>();
            if (pulseLight == null)
            {
                var lightObject = new GameObject("Speed Pulse Light");
                lightObject.transform.SetParent(transform, false);
                pulseLight = lightObject.AddComponent<Light>();
            }

            pulseLight.type = LightType.Point;
            pulseLight.range = 2.5f;
            pulseLight.intensity = 0.8f;
            pulseLight.shadows = LightShadows.None;
        }
    }
}
