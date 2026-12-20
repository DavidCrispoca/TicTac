using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TicTac.Presentation
{
    public sealed class DraggableDocumentView
    {
        private readonly VisualElement _document;
        private readonly VisualElement _container;
        private readonly Action _onPickup;

        private bool _isDragging;
        private Vector2 _pointerStart;
        private Vector2 _elementStart;
        private int _activePointerId = -1;

        public DraggableDocumentView(VisualElement document, VisualElement container, Action onPickup)
        {
            _document = document;
            _container = container;
            _onPickup = onPickup;

            _document.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _document.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            _document.RegisterCallback<PointerUpEvent>(OnPointerUp);
            _document.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (evt.button != 0)
            {
                return;
            }

            _isDragging = true;
            _activePointerId = evt.pointerId;
            _pointerStart = evt.position;
            _elementStart = new Vector2(_document.resolvedStyle.left, _document.resolvedStyle.top);

            _document.BringToFront();
            _document.CapturePointer(evt.pointerId);
            _document.style.borderTopColor = new Color(0.95f, 0.78f, 0.35f, 1f);
            _document.style.borderRightColor = new Color(0.95f, 0.78f, 0.35f, 1f);
            _document.style.borderBottomColor = new Color(0.95f, 0.78f, 0.35f, 1f);
            _document.style.borderLeftColor = new Color(0.95f, 0.78f, 0.35f, 1f);

            _onPickup?.Invoke();
            evt.StopPropagation();
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (!_isDragging || evt.pointerId != _activePointerId)
            {
                return;
            }

            Vector2 current = evt.position;
            Vector2 delta = current - _pointerStart;
            float nextLeft = _elementStart.x + delta.x;
            float nextTop = _elementStart.y + delta.y;

            float maxLeft = Mathf.Max(0f, _container.resolvedStyle.width - _document.resolvedStyle.width);
            float maxTop = Mathf.Max(0f, _container.resolvedStyle.height - _document.resolvedStyle.height);

            _document.style.left = Mathf.Clamp(nextLeft, 0f, maxLeft);
            _document.style.top = Mathf.Clamp(nextTop, 0f, maxTop);
            evt.StopPropagation();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (!_isDragging || evt.pointerId != _activePointerId)
            {
                return;
            }

            ReleaseDrag();
            evt.StopPropagation();
        }

        private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            if (_isDragging)
            {
                ReleaseDrag();
            }
        }

        private void ReleaseDrag()
        {
            _isDragging = false;
            if (_activePointerId >= 0 && _document.HasPointerCapture(_activePointerId))
            {
                _document.ReleasePointer(_activePointerId);
            }

            _activePointerId = -1;
            Color idleBorder = new Color(0.32f, 0.24f, 0.16f, 0.9f);
            _document.style.borderTopColor = idleBorder;
            _document.style.borderRightColor = idleBorder;
            _document.style.borderBottomColor = idleBorder;
            _document.style.borderLeftColor = idleBorder;
        }
    }
}
