using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ElServicio.Presentation
{
    public sealed class PlayerWaiterController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4.6f;
        [SerializeField] private float colliderRadius = 0.28f;

        private Rect _outerBounds = new Rect(-10f, -6f, 20f, 12f);
        private readonly List<Rect> _wallColliders = new List<Rect>();
        private SpriteRenderer _spriteRenderer;
        private Sprite _idleSprite;
        private Sprite _walkSprite;
        private float _walkAnimTimer;
        private int _walkFrame;
        private bool _movementLocked;

        public Vector2 FacingDirection { get; private set; } = Vector2.down;

        public void ConfigureBounds(Vector2 halfExtents)
        {
            _outerBounds = new Rect(-halfExtents.x, -halfExtents.y, halfExtents.x * 2f, halfExtents.y * 2f);
        }

        public void ConfigureNavigation(Rect outerBounds, IReadOnlyList<Rect> wallColliders)
        {
            _outerBounds = outerBounds;
            _wallColliders.Clear();
            if (wallColliders != null)
            {
                _wallColliders.AddRange(wallColliders);
            }
        }

        public void ConfigureWalkSprites(Sprite idleSprite, Sprite walkSprite)
        {
            _idleSprite = idleSprite;
            _walkSprite = walkSprite;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer != null && _idleSprite != null)
            {
                _spriteRenderer.sprite = _idleSprite;
            }
        }

        public void SetMovementLocked(bool locked)
        {
            _movementLocked = locked;
            if (locked && _spriteRenderer != null && _idleSprite != null)
            {
                _spriteRenderer.sprite = _idleSprite;
            }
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
            if (input.sqrMagnitude <= 0.001f)
            {
                if (_spriteRenderer != null && _idleSprite != null)
                {
                    _spriteRenderer.sprite = _idleSprite;
                }

                return;
            }

            input.Normalize();
            FacingDirection = input;

            if (_spriteRenderer != null && Mathf.Abs(input.x) > 0.05f)
            {
                _spriteRenderer.flipX = input.x < 0f;
            }

            Vector2 current = transform.position;
            Vector2 delta = input * (moveSpeed * Time.deltaTime);

            Vector2 tryX = new Vector2(
                Mathf.Clamp(current.x + delta.x, _outerBounds.xMin, _outerBounds.xMax),
                current.y);
            if (!HitsAnyWall(tryX))
            {
                current.x = tryX.x;
            }

            Vector2 tryY = new Vector2(
                current.x,
                Mathf.Clamp(current.y + delta.y, _outerBounds.yMin, _outerBounds.yMax));
            if (!HitsAnyWall(tryY))
            {
                current.y = tryY.y;
            }

            transform.position = new Vector3(current.x, current.y, 0f);

            _walkAnimTimer += Time.deltaTime;
            if (_walkAnimTimer >= 0.16f && _spriteRenderer != null && _idleSprite != null && _walkSprite != null)
            {
                _walkAnimTimer = 0f;
                _walkFrame = 1 - _walkFrame;
                _spriteRenderer.sprite = _walkFrame == 0 ? _idleSprite : _walkSprite;
            }
        }

        private bool HitsAnyWall(Vector2 pos)
        {
            Rect playerBox = new Rect(
                pos.x - colliderRadius,
                pos.y - colliderRadius,
                colliderRadius * 2f,
                colliderRadius * 2f);

            for (int i = 0; i < _wallColliders.Count; i++)
            {
                if (playerBox.Overlaps(_wallColliders[i]))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
