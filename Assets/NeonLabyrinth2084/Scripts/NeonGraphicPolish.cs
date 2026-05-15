using UnityEngine;

namespace NeonLabyrinth2084
{
    public class NeonGraphicPolish : MonoBehaviour
    {
        public Transform board;

        Material cyanDecal;
        Material pinkDecal;
        Material warningDecal;
        Material gridDecal;

        public void Build()
        {
            if (board == null || board.Find("Runtime Graphic Decals") != null)
                return;

            Transform root = new GameObject("Runtime Graphic Decals").transform;
            root.SetParent(board, false);

            cyanDecal = MakeDecalMaterial("Cyan Circuit Decal", MakeCircuitTexture(new Color(0f, 0.9f, 1f, 0.82f), new Color(0f, 0.04f, 0.06f, 0f)));
            pinkDecal = MakeDecalMaterial("Pink Route Decal", MakeRouteTexture(new Color(1f, 0.08f, 0.78f, 0.86f)));
            warningDecal = MakeDecalMaterial("Warning Stripe Decal", MakeWarningTexture());
            gridDecal = MakeDecalMaterial("Grid Label Decal", MakeGridTexture());

            CreateDecal("Start Circuit Print", root, new Vector3(-6.9f, 0.248f, -6.9f), new Vector3(2.5f, 2.5f, 1f), cyanDecal, 0f);
            CreateDecal("Checkpoint Print", root, new Vector3(-0.7f, 0.252f, 1.1f), new Vector3(2.4f, 2.4f, 1f), gridDecal, 0f);
            CreateDecal("Fan Direction Arrows", root, new Vector3(-2.5f, 0.254f, -0.35f), new Vector3(3.0f, 2.4f, 1f), pinkDecal, 0f);
            CreateDecal("Gravity Warning Ring", root, new Vector3(4.2f, 0.256f, 3.3f), new Vector3(4.0f, 4.0f, 1f), warningDecal, 0f);
            CreateDecal("Exit Data Print", root, new Vector3(7.25f, 0.258f, 6.8f), new Vector3(2.7f, 2.7f, 1f), cyanDecal, 45f);

            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("Overdrive"))
            {
                CreateDecal("Overdrive Warning Strip A", root, new Vector3(0f, 0.262f, 0.4f), new Vector3(5.6f, 1.6f, 1f), warningDecal, 0f);
                CreateDecal("Overdrive Bridge Print", root, new Vector3(2.1f, 0.264f, -5.8f), new Vector3(4.8f, 1.4f, 1f), pinkDecal, 0f);
                CreateDecal("Overdrive Well Print", root, new Vector3(-5.8f, 0.266f, 1.8f), new Vector3(4.3f, 4.3f, 1f), warningDecal, 0f);
            }
        }

        static void CreateDecal(string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material, float yRotation)
        {
            GameObject decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
            decal.name = name;
            decal.transform.SetParent(parent, false);
            decal.transform.localPosition = localPosition;
            decal.transform.localRotation = Quaternion.Euler(90f, yRotation, 0f);
            decal.transform.localScale = localScale;
            decal.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = decal.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);
        }

        static Material MakeDecalMaterial(string name, Texture2D texture)
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.name = name;
            material.mainTexture = texture;
            material.SetColor("_BaseColor", Color.white);

            // Additive blending for decals: transparent areas stay invisible
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            material.SetInt("_ZWrite", 0);
            material.renderQueue = 3100;
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");

            return material;
        }

        static Texture2D MakeCircuitTexture(Color ink, Color clear)
        {
            const int size = 256;
            Texture2D tex = NewTransparentTexture(size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool line = x % 48 < 4 || y % 48 < 4 || Mathf.Abs((x % 96) - (y % 96)) < 3;
                    bool node = Vector2.Distance(new Vector2(x % 64, y % 64), new Vector2(32f, 32f)) < 8f;
                    tex.SetPixel(x, y, line || node ? ink : clear);
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D MakeRouteTexture(Color ink)
        {
            const int size = 256;
            Texture2D tex = NewTransparentTexture(size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float yy = Mathf.Abs(y - size * 0.5f);
                    bool center = yy < 8f;
                    bool arrow = x % 64 > 38 && Mathf.Abs(yy - (x % 64 - 38)) < 7f;
                    tex.SetPixel(x, y, center || arrow ? ink : Color.clear);
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D MakeWarningTexture()
        {
            const int size = 256;
            Texture2D tex = NewTransparentTexture(size);
            Color pink = new Color(1f, 0.04f, 0.75f, 0.84f);
            Color cyan = new Color(0f, 0.95f, 1f, 0.72f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(128f, 128f));
                    bool ring = dist > 88f && dist < 98f;
                    bool stripe = ((x + y) / 18) % 2 == 0 && dist > 54f && dist < 70f;
                    tex.SetPixel(x, y, ring ? cyan : stripe ? pink : Color.clear);
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D MakeGridTexture()
        {
            const int size = 256;
            Texture2D tex = NewTransparentTexture(size);
            Color cyan = new Color(0f, 0.85f, 1f, 0.72f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool grid = x % 32 < 2 || y % 32 < 2;
                    bool border = x < 6 || y < 6 || x > size - 7 || y > size - 7;
                    tex.SetPixel(x, y, grid || border ? cyan : Color.clear);
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D NewTransparentTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }
    }
}
