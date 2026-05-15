using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonLabyrinth2084
{
    public class BoardTiltController : MonoBehaviour
    {
        [Header("Tilt")]
        public float maxTilt = 14f;
        public float tiltSpeed = 10f;
        public float returnSpeed = 7f;
        public bool inputEnabled = true;

        public Vector2 CurrentTilt { get; private set; }
        Vector2 targetTilt;
        Vector2 tiltVelocity;
        Rigidbody boardBody;

        void Awake()
        {
            boardBody = GetComponent<Rigidbody>();
            if (boardBody == null)
                boardBody = gameObject.AddComponent<Rigidbody>();

            boardBody.isKinematic = true;
            boardBody.useGravity = false;
            boardBody.interpolation = RigidbodyInterpolation.Interpolate;
            boardBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        }

        void Update()
        {
            if (!inputEnabled)
                return;

            float horizontal = 0f;
            float vertical = 0f;
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                    horizontal -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                    horizontal += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
                    vertical -= 1f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
                    vertical += 1f;
            }
            Gamepad gamepad = Gamepad.current;
            if (gamepad != null && gamepad.leftStick.ReadValue().sqrMagnitude > 0.01f)
            {
                Vector2 stick = gamepad.leftStick.ReadValue();
                horizontal = stick.x;
                vertical = stick.y;
            }
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
            {
                Vector2 centered = mouse.position.ReadValue() - new Vector2(Screen.width, Screen.height) * 0.5f;
                horizontal = Mathf.Clamp(centered.x / (Screen.width * 0.35f), -1f, 1f);
                vertical = Mathf.Clamp(centered.y / (Screen.height * 0.35f), -1f, 1f);
            }
#else
            horizontal = Input.GetAxisRaw("Horizontal");
            vertical = Input.GetAxisRaw("Vertical");
            if (Input.GetMouseButton(0))
            {
                Vector2 centered = (Vector2)Input.mousePosition - new Vector2(Screen.width, Screen.height) * 0.5f;
                horizontal = Mathf.Clamp(centered.x / (Screen.width * 0.35f), -1f, 1f);
                vertical = Mathf.Clamp(centered.y / (Screen.height * 0.35f), -1f, 1f);
            }
#endif
            targetTilt = new Vector2(vertical * maxTilt, -horizontal * maxTilt);
        }

        void FixedUpdate()
        {
            if (!inputEnabled)
                targetTilt = Vector2.zero;
            float speed = targetTilt.sqrMagnitude > 0.01f ? tiltSpeed : returnSpeed;
            CurrentTilt = Vector2.SmoothDamp(CurrentTilt, targetTilt, ref tiltVelocity, 1f / Mathf.Max(0.01f, speed), Mathf.Infinity, Time.fixedDeltaTime);
            Quaternion targetRotation = Quaternion.Euler(CurrentTilt.x, 0f, CurrentTilt.y);
            if (boardBody != null)
                boardBody.MoveRotation(targetRotation);
            else
                transform.rotation = targetRotation;
        }

        public void ResetTilt()
        {
            targetTilt = Vector2.zero;
            tiltVelocity = Vector2.zero;
            CurrentTilt = Vector2.zero;
            if (boardBody != null)
                boardBody.MoveRotation(Quaternion.identity);
            else
                transform.rotation = Quaternion.identity;
        }
    }
}
