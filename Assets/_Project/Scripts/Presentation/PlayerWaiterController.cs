using UnityEngine;
using UnityEngine.InputSystem;

namespace ElServicio.Presentation
{
    public sealed class PlayerWaiterController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4.6f;
        [SerializeField] private Vector2 arenaHalfExtents = new Vector2(8.5f, 4.8f);

        private bool _movementLocked;
        public Vector2 FacingDirection { get; private set; } = Vector2.down;

        public void ConfigureBounds(Vector2 halfExtents)
        {
            arenaHalfExtents = halfExtents;
        }

        public void SetMovementLocked(bool locked)
        {
            _movementLocked = locked;
        }

        private void Update()
        {
            if (_movementLocked)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            float moveX = 0f;
            float moveY = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                moveX -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                moveX += 1f;
            }

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            {
                moveY -= 1f;
            }

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            {
                moveY += 1f;
            }

            Vector2 input = new Vector2(moveX, moveY);
            if (input.sqrMagnitude > 0.001f)
            {
                input.Normalize();
                FacingDirection = input;
                Vector3 next = transform.position + (Vector3)(input * (moveSpeed * Time.deltaTime));
                next.x = Mathf.Clamp(next.x, -arenaHalfExtents.x, arenaHalfExtents.x);
                next.y = Mathf.Clamp(next.y, -arenaHalfExtents.y, arenaHalfExtents.y);
                transform.position = next;
            }
        }
    }
}
