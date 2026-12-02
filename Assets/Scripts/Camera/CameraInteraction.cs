using Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;


namespace Camera
{
    public class CameraInteraction : MonoBehaviour
    {
        public const int INTERACTION_RANGE = 100;
        
        [SerializeField] private UnityEngine.Camera camera;
        private IInteractable currentInteractable;
        private GameInput input;

        private void Awake()
        {
            input = new GameInput();
        }

        private void OnEnable()
        {
            input.Camera.Enable();
            input.Camera.Interact.started += OnInteractStarted;
        }

        private void OnInteractStarted(InputAction.CallbackContext obj)
        {
            CheckForInteractable();
            currentInteractable?.Interact();
        }

        private void OnDisable()
        {
            input.Camera.Disable();
        }
        

        void CheckForInteractable()
        {
            currentInteractable = null;

            Ray ray = camera.ScreenPointToRay(input.Camera.MousePosition.ReadValue<Vector2>());

            if (Physics.Raycast(ray, out RaycastHit hit, camera.farClipPlane))
            {
                currentInteractable = hit.collider.GetComponentInParent<IInteractable>();
            }
            
            Debug.DrawRay(
                ray.origin,
                ray.direction * camera.farClipPlane,
                Color.green,
                20
            );
        }
    }
}