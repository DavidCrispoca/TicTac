using UnityEngine;

namespace ElServicio.Presentation
{
    public sealed class PartyHardCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float smoothSpeed = 6f;
        [SerializeField] private float wideEventOrthoSize = 6.8f;
        [SerializeField] private float homeOrthoSize = 3.7f;
        [SerializeField] private Vector2 horizontalBounds = new Vector2(-4f, 4f);
        [SerializeField] private Vector2 verticalBounds = new Vector2(-2.5f, 2.5f);

        private Camera _camera;
        private bool _eventMode;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_camera != null)
            {
                _camera.orthographic = true;
            }
        }

        public void SetHomeMode(Vector3 focusPoint)
        {
            _eventMode = false;
            target = null;
            if (_camera != null)
            {
                _camera.orthographicSize = homeOrthoSize;
            }

            transform.position = new Vector3(focusPoint.x, focusPoint.y, -10f);
        }

        public void SetEventMode(Transform playerTransform, Vector2 xBounds, Vector2 yBounds, float orthoSize = 6.8f)
        {
            _eventMode = true;
            target = playerTransform;
            horizontalBounds = xBounds;
            verticalBounds = yBounds;
            wideEventOrthoSize = orthoSize;

            if (_camera != null)
            {
                _camera.orthographicSize = wideEventOrthoSize;
            }

            if (target != null)
            {
                transform.position = ClampCameraPosition(target.position);
            }
        }

        private void LateUpdate()
        {
            if (!_eventMode || target == null)
            {
                return;
            }

            Vector3 desired = ClampCameraPosition(target.position);
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smoothSpeed);
        }

        private Vector3 ClampCameraPosition(Vector3 focus)
        {
            float clampedX = Mathf.Clamp(focus.x, horizontalBounds.x, horizontalBounds.y);
            float clampedY = Mathf.Clamp(focus.y, verticalBounds.x, verticalBounds.y);
            return new Vector3(clampedX, clampedY, -10f);
        }
    }
}
