using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI.Table;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _dragSensitivity = 0.005f;

    private CharacterController _characterController;

    private Vector2 _startDragPosition;
    private Vector2 _currentPointerPosition;



    private bool _isDragging;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void OnDragStarted(InputAction.CallbackContext context)
    {
        if (!context.started)
            return;

        _isDragging = true;
        _startDragPosition = _currentPointerPosition;
    }

    public void OnDragCanceled(InputAction.CallbackContext context)
    {
        if (!context.canceled)
            return;

        _isDragging = false;
    }

    public void OnPointerPosition(InputAction.CallbackContext context)
    {
        _currentPointerPosition = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        if (!_isDragging)
            return;

        Vector2 dragDirection =
            _currentPointerPosition - _startDragPosition;

        FlipSprite(dragDirection.x);

        Vector2 movementInput = dragDirection * _dragSensitivity;

        movementInput = Vector2.ClampMagnitude(movementInput, 1f);

        Vector3 movement = new Vector3(
            movementInput.x,
            0f,
            movementInput.y
        );

        _characterController.Move(
            movement * _moveSpeed * Time.deltaTime
        );
    }
    private void FlipSprite(float horizontalDirection)
    {
        // Deadband stops rapid flipping when aligned vertically with the player
        //if (Mathf.Abs(horizontalDirection) < FlipDeadband) return;

        // Method B: Flip entire Transform (use this if weapons/hitboxes are child objects)
        Vector3 scale = transform.localScale;
        scale.x = horizontalDirection > 0f ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }
}