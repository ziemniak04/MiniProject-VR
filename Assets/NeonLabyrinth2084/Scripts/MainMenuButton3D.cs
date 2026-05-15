using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonLabyrinth2084
{
    public class MainMenuButton3D : MonoBehaviour
    {
        public enum MenuAction { StartGame, LevelSelect, Exit }
        public MenuAction action;
        public string sceneName = "TheGrid";
        public Renderer targetRenderer;
        public Color idleEmission = Color.magenta;
        public Color hoverEmission = Color.cyan;
        Vector3 baseScale;
        bool hovered;
        float hoverLerp;

        void Start()
        {
            baseScale = transform.localScale;
            ApplyEmission(idleEmission);
            ExternalGraphicPanels.EnsureMenuGraphics();
        }

        void Update()
        {
            bool hitThisButton = IsPointerOverThisButton();
            if (hitThisButton != hovered)
            {
                hovered = hitThisButton;
            }

            // Smooth scale and emission transition
            float targetLerp = hovered ? 1f : 0f;
            hoverLerp = Mathf.MoveTowards(hoverLerp, targetLerp, Time.deltaTime * 6f);
            transform.localScale = Vector3.Lerp(baseScale, baseScale * 1.1f, hoverLerp);
            ApplyEmission(Color.Lerp(idleEmission, hoverEmission, hoverLerp));

            if (hovered && WasPrimaryClickPressed())
                Activate();
        }

        void OnMouseDown()
        {
            Activate();
        }

        void Activate()
        {
            if (action == MenuAction.Exit)
            {
                Application.Quit();
                return;
            }
            if (!string.IsNullOrEmpty(sceneName))
                SceneManager.LoadScene(sceneName);
        }

        bool IsPointerOverThisButton()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return false;

            Vector2 screenPosition;
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null)
                return false;
            screenPosition = Mouse.current.position.ReadValue();
#else
            screenPosition = Input.mousePosition;
#endif
            Ray ray = cam.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f))
                return false;
            return hit.collider != null && (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform));
        }

        bool WasPrimaryClickPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }

        void ApplyEmission(Color color)
        {
            Renderer rendererToUse = targetRenderer != null ? targetRenderer : GetComponent<Renderer>();
            if (rendererToUse != null)
            {
                var mat = rendererToUse.material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 2.8f);
            }
        }

    }
}
