using UnityEngine;

namespace OxideOld
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField, Min(0.5f)] private float reach = 3f;
        [SerializeField] private LayerMask interactableLayers = ~0;

        private void Awake()
        {
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
        }

        private void Update()
        {
            if (!PressedInteract() || playerCamera == null) return;
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
                out RaycastHit hit, reach, interactableLayers, QueryTriggerInteraction.Ignore))
            {
                ResourceNode node = hit.collider.GetComponentInParent<ResourceNode>();
                if (node != null)
                {
                    int gathered = node.Gather();
                    Debug.Log($"Gathered {gathered} {node.ResourceId}");
                }
            }
        }

        private static bool PressedInteract()
        {
#if ENABLE_INPUT_SYSTEM
            return UnityEngine.InputSystem.Keyboard.current != null &&
                   UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.E);
#endif
        }
    }
}
