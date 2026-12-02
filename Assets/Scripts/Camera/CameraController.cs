using UnityEngine;

namespace Camera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Camera camera;

        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private float zoomSpeed = 5f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 20f;
        [SerializeField] private float maxZ = -130;
        [SerializeField] private float minZ = -270;
        [SerializeField] private float minX = -70;
        [SerializeField] private float maxX = 70;
    
        private GameInput input;

        private void Awake()
        {
            input = new GameInput();
        }

        private void OnEnable()
        {
            input.Camera.Enable();
        }

        private void OnDisable()
        {
            input.Camera.Disable();
        }

        private void Update()
        {
            Move();
            Zoom();
        }

        private void Move()
        {
            Vector2 inputVector = input.Camera.Move.ReadValue<Vector2>();
            float boost = input.Camera.SpeedBoost.ReadValue<float>() * 2 + 2;
        
            Vector3 movement = new Vector3(
                inputVector.x,
                0f,
                inputVector.y
            ) * (boost * ((camera.orthographicSize - minZoom) / (maxZoom - minZoom) + .1f));

            Vector3 newPosition = transform.position + movement * (moveSpeed * Time.deltaTime);
        
            transform.position = new Vector3(
                Mathf.Clamp(newPosition.x, minX, maxX),
                newPosition.y,
                Mathf.Clamp(newPosition.z, minZ, maxZ)
            );
        }

        private void Zoom()
        {
            float scroll = input.Camera.Zoom.ReadValue<float>();

            camera.orthographicSize -= scroll * zoomSpeed;

            camera.orthographicSize = Mathf.Clamp(
                camera.orthographicSize,
                minZoom,
                maxZoom
            );
        }
    }
}