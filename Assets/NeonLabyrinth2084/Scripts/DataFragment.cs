using UnityEngine;

namespace NeonLabyrinth2084
{
    public class DataFragment : MonoBehaviour
    {
        public float spinSpeed = 130f;
        public GameObject pickupEffect;
        public Color glowColor = new Color(0.2f, 1f, 0.3f, 1f);

        Light fragmentLight;
        Vector3 basePosition;
        float bobOffset;

        void Start()
        {
            basePosition = transform.localPosition;
            bobOffset = Random.Range(0f, Mathf.PI * 2f);
            EnsureLight();
        }

        void Update()
        {
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);

            // Gentle floating bob
            Vector3 pos = basePosition;
            pos.y += Mathf.Sin(Time.time * 2.2f + bobOffset) * 0.12f;
            transform.localPosition = pos;

            // Pulse the light
            if (fragmentLight != null)
                fragmentLight.intensity = 1.4f + Mathf.Sin(Time.time * 3.5f + bobOffset) * 0.5f;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;
            SpawnPickupBurst();
            if (NeonGameManager.Instance != null)
            {
                NeonGameManager.Instance.Collect(this);
                // Small camera shake on pickup
                CameraFollowShake cam = FindFirstObjectByType<CameraFollowShake>();
                if (cam != null)
                    cam.AddShake(0.03f);
            }
            gameObject.SetActive(false);
        }

        void SpawnPickupBurst()
        {
            if (pickupEffect != null)
            {
                Instantiate(pickupEffect, transform.position, Quaternion.identity);
                return;
            }

            // Procedural burst effect
            GameObject burstObj = new GameObject("Data Pickup Burst");
            burstObj.transform.position = transform.position;
            var ps = burstObj.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = false;
            main.duration = 0.5f;
            main.startLifetime = 0.5f;
            main.startSpeed = 4f;
            main.startSize = 0.08f;
            main.startColor = glowColor;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.3f;
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 28) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;

            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            // Add a brief light flash
            var flashLight = burstObj.AddComponent<Light>();
            flashLight.type = LightType.Point;
            flashLight.color = glowColor;
            flashLight.intensity = 4f;
            flashLight.range = 5f;

            ps.Play();
            Destroy(burstObj, 1f);
        }

        void EnsureLight()
        {
            fragmentLight = GetComponentInChildren<Light>();
            if (fragmentLight == null)
            {
                var lightObj = new GameObject("Fragment Glow");
                lightObj.transform.SetParent(transform, false);
                fragmentLight = lightObj.AddComponent<Light>();
            }
            fragmentLight.type = LightType.Point;
            fragmentLight.color = glowColor;
            fragmentLight.range = 3f;
            fragmentLight.intensity = 1.4f;
            fragmentLight.shadows = LightShadows.None;
        }
    }
}
