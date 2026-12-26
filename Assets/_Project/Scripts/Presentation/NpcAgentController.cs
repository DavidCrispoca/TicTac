using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public sealed class NpcAgentController : MonoBehaviour
    {
        private Vector3[] _waypoints = new Vector3[0];
        private int _currentWaypointIndex;
        private float _moveSpeed = 1.4f;
        private float _pauseTimer;
        private float _pauseDuration = 1.8f;

        public NpcDialogueDefinition Dialogue { get; private set; }
        public Vector2 FacingDirection { get; private set; } = Vector2.right;
        public bool IsPaused { get; set; }

        public void Initialize(NpcDialogueDefinition dialogue, Vector3[] waypoints, float moveSpeed = 1.4f, float pauseDuration = 1.8f)
        {
            Dialogue = dialogue;
            _waypoints = waypoints ?? new Vector3[0];
            _moveSpeed = Mathf.Max(0.2f, moveSpeed);
            _pauseDuration = Mathf.Max(0.2f, pauseDuration);
            _currentWaypointIndex = 0;

            if (_waypoints.Length > 0)
            {
                transform.position = _waypoints[0];
            }
        }

        public bool IsWatchingPosition(Vector3 worldPosition, float visionRange = 3.2f, float coneDotThreshold = 0.25f)
        {
            Vector2 delta = worldPosition - transform.position;
            if (delta.sqrMagnitude > visionRange * visionRange)
            {
                return false;
            }

            if (delta.sqrMagnitude < 0.01f)
            {
                return true;
            }

            return Vector2.Dot(FacingDirection.normalized, delta.normalized) >= coneDotThreshold;
        }

        private void Update()
        {
            if (IsPaused || _waypoints.Length < 2)
            {
                return;
            }

            if (_pauseTimer > 0f)
            {
                _pauseTimer -= Time.deltaTime;
                return;
            }

            Vector3 target = _waypoints[_currentWaypointIndex];
            Vector3 diff = target - transform.position;
            if (diff.sqrMagnitude <= 0.04f)
            {
                _pauseTimer = _pauseDuration;
                _currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Length;
                return;
            }

            Vector3 dir = diff.normalized;
            FacingDirection = dir;
            transform.position += dir * (_moveSpeed * Time.deltaTime);
        }
    }
}
