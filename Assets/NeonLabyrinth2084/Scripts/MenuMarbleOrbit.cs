using UnityEngine;

namespace NeonLabyrinth2084
{
    public class MenuMarbleOrbit : MonoBehaviour
    {
        public Transform marble;
        public float rotationSpeed = 25f;
        public float bobHeight = 0.25f;

        Light marbleLight;
        AmbientNeonDust ambientDust;

        void Start()
        {
            EnsureMarbleLight();
            EnsureAmbientDust();
        }

        void Update()
        {
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
            if (marble != null)
            {
                Vector3 local = marble.localPosition;
                local.y = 1.2f + Mathf.Sin(Time.time * 2f) * bobHeight;
                marble.localPosition = local;
            }

            // Pulse the marble light for atmosphere
            if (marbleLight != null)
                marbleLight.intensity = 1.8f + Mathf.Sin(Time.time * 1.5f) * 0.6f;
        }

        void EnsureMarbleLight()
        {
            if (marble == null)
                return;
            marbleLight = marble.GetComponentInChildren<Light>();
            if (marbleLight == null)
            {
                var lightObj = new GameObject("Marble Glow Light");
                lightObj.transform.SetParent(marble, false);
                marbleLight = lightObj.AddComponent<Light>();
            }
            marbleLight.type = LightType.Point;
            marbleLight.color = new Color(0.5f, 0.2f, 1f);
            marbleLight.range = 4f;
            marbleLight.intensity = 1.8f;
            marbleLight.shadows = LightShadows.None;
        }

        void EnsureAmbientDust()
        {
            if (FindFirstObjectByType<AmbientNeonDust>() != null)
                return;
            var dustObj = new GameObject("Menu Ambient Dust");
            ambientDust = dustObj.AddComponent<AmbientNeonDust>();
            ambientDust.areaSize = 12f;
            ambientDust.heightRange = 6f;
            ambientDust.emissionRate = 6f;
        }
    }
}
