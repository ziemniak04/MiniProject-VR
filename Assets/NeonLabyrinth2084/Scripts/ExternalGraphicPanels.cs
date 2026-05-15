using UnityEngine;

namespace NeonLabyrinth2084
{
    public class ExternalGraphicPanels : MonoBehaviour
    {
        public enum PanelMode { MenuTerminal, BoardDecals }
        public PanelMode mode;
        public Transform targetRoot;

        static bool menuBuilt;

        void Start()
        {
            if (mode == PanelMode.MenuTerminal)
                BuildMenuGraphics();
            else
                BuildBoardGraphics();
        }

        public static void EnsureMenuGraphics()
        {
            if (menuBuilt)
                return;
            GameObject marker = new GameObject("External Menu Graphics");
            var panels = marker.AddComponent<ExternalGraphicPanels>();
            panels.mode = PanelMode.MenuTerminal;
            panels.BuildMenuGraphics();
        }

        public void BuildMenuGraphics()
        {
            if (menuBuilt || GameObject.Find("Imported Interface Panel") != null)
                return;

            Texture2D main = Resources.Load<Texture2D>("ExternalGraphics/terminal_interface_1");
            Texture2D side = Resources.Load<Texture2D>("ExternalGraphics/terminal_interface_2");
            if (main == null)
                return;

            Material mainMat = MakeMaterial("Imported Terminal Interface", main, Color.white);
            Material sideMat = MakeMaterial("Imported Terminal Side Interface", side != null ? side : main, Color.white);

            GameObject panel = CreateQuad("Imported Interface Panel", new Vector3(0f, 1.29f, 1.035f), new Vector3(3.55f, 1.55f, 1f), mainMat);
            panel.transform.rotation = Quaternion.Euler(78f, 0f, 0f);

            GameObject left = CreateQuad("Imported Side Panel L", new Vector3(-2.48f, 0.54f, 0.25f), new Vector3(0.9f, 0.55f, 1f), sideMat);
            left.transform.rotation = Quaternion.Euler(78f, 0f, 0f);

            GameObject right = CreateQuad("Imported Side Panel R", new Vector3(2.48f, 0.54f, 0.25f), new Vector3(0.9f, 0.55f, 1f), sideMat);
            right.transform.rotation = Quaternion.Euler(78f, 0f, 0f);

            menuBuilt = true;
        }

        public void BuildBoardGraphics()
        {
            if (targetRoot == null || targetRoot.Find("Imported Interface Board Decals") != null)
                return;

            Texture2D a = Resources.Load<Texture2D>("ExternalGraphics/terminal_interface_3");
            Texture2D b = Resources.Load<Texture2D>("ExternalGraphics/terminal_interface_4");
            if (a == null)
                return;

            Transform root = new GameObject("Imported Interface Board Decals").transform;
            root.SetParent(targetRoot, false);
            Material aMat = MakeMaterial("Imported Board Interface A", a, new Color(0.8f, 1f, 1f, 0.78f));
            Material bMat = MakeMaterial("Imported Board Interface B", b != null ? b : a, new Color(1f, 0.72f, 1f, 0.78f));

            CreateBoardDecal("Imported Start HUD", root, new Vector3(-6.7f, 0.272f, -5.25f), new Vector3(2.0f, 1.15f, 1f), aMat, 0f);
            CreateBoardDecal("Imported Exit HUD", root, new Vector3(6.7f, 0.274f, 5.25f), new Vector3(2.0f, 1.15f, 1f), bMat, 180f);
            CreateBoardDecal("Imported Mid HUD", root, new Vector3(0.2f, 0.276f, -2.2f), new Vector3(1.65f, 0.95f, 1f), aMat, 24f);
        }

        static GameObject CreateQuad(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.position = position;
            quad.transform.localScale = scale;
            quad.GetComponent<Renderer>().sharedMaterial = material;
            Collider col = quad.GetComponent<Collider>();
            if (col != null)
                Destroy(col);
            return quad;
        }

        static void CreateBoardDecal(string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material, float yRotation)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.localPosition = localPosition;
            quad.transform.localRotation = Quaternion.Euler(90f, yRotation, 0f);
            quad.transform.localScale = localScale;
            quad.GetComponent<Renderer>().sharedMaterial = material;
            Collider col = quad.GetComponent<Collider>();
            if (col != null)
                Destroy(col);
        }

        static Material MakeMaterial(string name, Texture2D texture, Color color)
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.name = name;
            material.mainTexture = texture;
            material.SetColor("_BaseColor", color);

            // Additive blending: black becomes invisible, bright parts glow
            material.SetFloat("_Surface", 1f);       // Transparent surface
            material.SetFloat("_Blend", 0f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            material.SetInt("_ZWrite", 0);
            material.renderQueue = 3110;
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");

            return material;
        }
    }
}
