using System;
using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public sealed class StealthVisionSensor : MonoBehaviour
    {
        public DetectionSource SourceType { get; private set; }
        public float VisionRange { get; private set; } = 3.8f;
        public float HalfAngleDegrees { get; private set; } = 28f;
        public float SweepSpeed { get; private set; } = 35f;
        public float SweepArcDegrees { get; private set; } = 50f;
        public bool IsCamera { get; private set; }

        private float _baseAngle;
        private float _sweepPhase;
        private Transform _player;
        private Func<bool> _isPlayerExposed;
        private Action<DetectionSource> _onDetected;
        private bool _triggered;
        private Transform _coneVisual;

        public void InitializeCamera(
            float baseAngleDegrees,
            float visionRange,
            float sweepArcDegrees,
            float sweepSpeed,
            Transform player,
            Func<bool> isPlayerExposed,
            Action<DetectionSource> onDetected,
            Transform coneVisual)
        {
            SourceType = DetectionSource.Camera;
            IsCamera = true;
            _baseAngle = baseAngleDegrees;
            VisionRange = visionRange;
            SweepArcDegrees = sweepArcDegrees;
            SweepSpeed = sweepSpeed;
            _player = player;
            _isPlayerExposed = isPlayerExposed;
            _onDetected = onDetected;
            _coneVisual = coneVisual;
            _triggered = false;

            ApplyConeRotation(_baseAngle);
        }

        public void InitializeGuard(
            float visionRange,
            Transform player,
            Func<bool> isPlayerExposed,
            Action<DetectionSource> onDetected,
            Transform coneVisual)
        {
            SourceType = DetectionSource.Guard;
            IsCamera = false;
            VisionRange = visionRange;
            _player = player;
            _isPlayerExposed = isPlayerExposed;
            _onDetected = onDetected;
            _coneVisual = coneVisual;
            _triggered = false;
        }

        private void Update()
        {
            if (_triggered || _player == null)
            {
                return;
            }

            if (IsCamera)
            {
                _sweepPhase += Time.deltaTime * (SweepSpeed * 0.02f);
                float currentAngle = _baseAngle + Mathf.Sin(_sweepPhase) * SweepArcDegrees;
                ApplyConeRotation(currentAngle);
            }
            else
            {
                NpcAgentController agent = GetComponent<NpcAgentController>();
                if (agent != null && agent.FacingDirection.sqrMagnitude > 0.01f)
                {
                    float angle = Mathf.Atan2(agent.FacingDirection.y, agent.FacingDirection.x) * Mathf.Rad2Deg;
                    ApplyConeRotation(angle);
                }
            }

            if (_isPlayerExposed == null || !_isPlayerExposed())
            {
                return;
            }

            if (CanSee(_player.position))
            {
                _triggered = true;
                _onDetected?.Invoke(SourceType);
            }
        }

        private void ApplyConeRotation(float angleDegrees)
        {
            if (_coneVisual != null)
            {
                _coneVisual.localRotation = Quaternion.Euler(0f, 0f, angleDegrees);
            }
        }

        private bool CanSee(Vector3 worldPosition)
        {
            Vector2 toTarget = worldPosition - transform.position;
            float dist = toTarget.magnitude;
            if (dist > VisionRange || dist < 0.05f)
            {
                return false;
            }

            Vector2 forward = _coneVisual != null
                ? (Vector2)_coneVisual.right
                : Vector2.right;

            float angle = Vector2.Angle(forward, toTarget.normalized);
            return angle <= HalfAngleDegrees;
        }
    }
}
