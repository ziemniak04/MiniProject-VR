using UnityEngine;

namespace NeonLabyrinth2084
{
    public class AmbientNeonDust : MonoBehaviour
    {
        public Color dustColorA = new Color(0f, 0.9f, 1f, 0.5f);
        public Color dustColorB = new Color(1f, 0.1f, 0.8f, 0.4f);
        public float emissionRate = 8f;
        public float areaSize = 18f;
        public float heightRange = 6f;

        ParticleSystem dust;

        void Start()
        {
            EnsureDust();
        }

        void EnsureDust()
        {
            var dustObj = new GameObject("Ambient Neon Dust");
            dustObj.transform.SetParent(transform, false);
            dustObj.transform.localPosition = Vector3.up * 2f;
            dust = dustObj.AddComponent<ParticleSystem>();

            // Stop immediately so we can configure without errors
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = dust.main;
            main.loop = true;
            main.duration = 10f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.07f);
            main.startColor = new ParticleSystem.MinMaxGradient(dustColorA, dustColorB);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.01f;
            main.maxParticles = 120;

            var emission = dust.emission;
            emission.rateOverTime = emissionRate;

            var shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(areaSize, heightRange, areaSize);

            var noise = dust.noise;
            noise.enabled = true;
            noise.strength = 0.3f;
            noise.frequency = 0.4f;
            noise.scrollSpeed = 0.15f;

            var sizeOverLifetime = dust.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, 
                AnimationCurve.EaseInOut(0f, 0f, 0.2f, 1f));

            var colorOverLifetime = dust.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.6f, 0.2f), new GradientAlphaKey(0.6f, 0.7f), new GradientAlphaKey(0f, 1f) }
            );
            colorOverLifetime.color = gradient;

            var renderer = dust.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            dust.Play();
        }
    }
}
