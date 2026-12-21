using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OxideOld
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonMotor : MonoBehaviour
    {
        [SerializeField] private Transform cameraRoot;
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float sprintSpeed = 6.2f;
        [SerializeField] private float jumpHeight = 1.15f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float lookSensitivity = 0.08f;

        private CharacterController controller;
        private float verticalVelocity;
        private float pitch;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraRoot == null && Camera.main != null)
                cameraRoot = Camera.main.transform;
        }

        private void Update()
        {
            Vector2 move = Vector2.zero;
            Vector2 look = Vector2.zero;
            bool jump = false;
            bool sprint = false;

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                move = new Vector2(
                    (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0),
                    (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0));
                jump = Keyboard.current.spaceKey.wasPressedThisFrame;
                sprint = Keyboard.current.leftShiftKey.isPressed;
            }
            if (Mouse.current != null && Cursor.lockState == CursorLockMode.Locked)
                look = Mouse.current.delta.ReadValue();
#else
            move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            jump = Input.GetButtonDown("Jump");
            sprint = Input.GetKey(KeyCode.LeftShift);
            look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 10f;
#endif
            if (cameraRoot != null)
            {
                pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -85f, 85f);
                cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
                transform.Rotate(Vector3.up * look.x * lookSensitivity);
            }

            Vector3 planar = (transform.right * move.x + transform.forward * move.y).normalized;
            float speed = sprint ? sprintSpeed : walkSpeed;
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (controller.isGrounded && jump)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((planar * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        }

        private void OnEnable() => Cursor.lockState = CursorLockMode.Locked;
        private void OnDisable() => Cursor.lockState = CursorLockMode.None;
    }
}
