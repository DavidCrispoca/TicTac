using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public sealed class PartyHardCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float smoothSpeed = 7f;
        [SerializeField] private float localEventOrthoSize = 4.3f;
        [SerializeField] private float homeOrthoSize = 3.7f;
        [SerializeField] private Vector2 horizontalBounds = new Vector2(-12f, 12f);
        [SerializeField] private Vector2 verticalBounds = new Vector2(-8f, 8f);

        private Camera _camera;
        private bool _eventMode;
        private RoomDefinition _activeRoom;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_camera != null)
            {
                _camera.orthographic = true;
            }
        }

        public void SetSmoothSpeed(float speed)
        {
            smoothSpeed = Mathf.Clamp(speed, 4f, 12f);
        }

        public void SetHomeMode(Vector3 focusPoint)
        {
            _eventMode = false;
            _activeRoom = null;
            target = null;
            if (_camera != null)
            {
                _camera.orthographicSize = homeOrthoSize;
            }

            transform.position = new Vector3(focusPoint.x, focusPoint.y, -10f);
        }

        public void SetEventMode(Transform playerTransform, Vector2 xBounds, Vector2 yBounds, float orthoSize = 4.3f)
        {
            _eventMode = true;
            target = playerTransform;
            horizontalBounds = xBounds;
            verticalBounds = yBounds;
            localEventOrthoSize = orthoSize;

            if (_camera != null)
            {
                _camera.orthographicSize = localEventOrthoSize;
            }

            if (target != null)
            {
                transform.position = ClampCameraPosition(target.position);
            }
        }

        public void SetActiveRoomFocus(RoomDefinition room, float mapHalfWidth, float mapHalfHeight)
        {
            _activeRoom = room;
            if (_camera == null)
            {
                return;
            }

            float halfVert = _camera.orthographicSize;
            float halfHoriz = halfVert * _camera.aspect;

            if (room != null)
            {
                float maxX = Mathf.Max(0f, mapHalfWidth - halfHoriz);
                float maxY = Mathf.Max(0f, mapHalfHeight - halfVert);
                horizontalBounds = new Vector2(-maxX, maxX);
                verticalBounds = new Vector2(-maxY, maxY);
            }
        }

        private void LateUpdate()
        {
            if (!_eventMode || target == null)
            {
                return;
            }

            Vector3 desiredFocus = target.position;
            if (_activeRoom != null)
            {
                // Keep camera focused tightly inside the player's current room rather than showing the whole map.
                desiredFocus.x = Mathf.Lerp(target.position.x, _activeRoom.CenterX, 0.35f);
                desiredFocus.y = Mathf.Lerp(target.position.y, _activeRoom.CenterY, 0.35f);
            }

            Vector3 clamped = ClampCameraPosition(desiredFocus);
            transform.position = Vector3.Lerp(transform.position, clamped, Time.deltaTime * smoothSpeed);
        }

        private Vector3 ClampCameraPosition(Vector3 focus)
        {
            float clampedX = Mathf.Clamp(focus.x, horizontalBounds.x, horizontalBounds.y);
            float clampedY = Mathf.Clamp(focus.y, verticalBounds.x, verticalBounds.y);
            return new Vector3(clampedX, clampedY, -10f);
        }
    }
}
