using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandling : MonoBehaviour
{
    public Camera currentCamera;

    public event Action ShotPerformed;

    private Bird _currentDrag;
    private bool _isDragging;

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 mousePos = mouse.position.ReadValue();
        Vector2 worldPos = currentCamera.ScreenToWorldPoint(mousePos);

        // Drag start
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPos);

            if (hit != null)
            {
                _currentDrag = hit.GetComponent<Bird>();

                if (_currentDrag != null)
                {
                    _isDragging = true;
                    _currentDrag.OnDragStart();
                }
            }
        }

        if (_currentDrag == null) return;

        // Dragging
        if (_isDragging && mouse.leftButton.isPressed)
        {
            _currentDrag.OnDrag(worldPos);
        }

        // Drag end
        if (_isDragging && mouse.leftButton.wasReleasedThisFrame)
        {
            _currentDrag.OnDragEnd();
            ShotPerformed?.Invoke();

            _isDragging = false;
            _currentDrag = null;
        }
    }
}