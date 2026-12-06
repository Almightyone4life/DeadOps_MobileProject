using System;
using UnityEngine.InputSystem;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private InputSystem_Actions _inputSystemActions;
    public event Action<Vector2> TouchStarted;
    public event Action<Vector2> TouchEnded;

    public event Action BombPressed;
    public Vector2 TouchStartPosition { get; private set; }
    public Vector2 TouchCurrentPosition { get; private set; }
    public bool TouchHeld { get; private set; } = false;

    [Header("Double Tap")]
    [SerializeField] private float _doubleTapTime = 0.3f;

    private float _lastTapTime = -1f;
    private float _lastClickTime = -1f;

    private void Awake()
    {
        _inputSystemActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _inputSystemActions.Enable();
        _inputSystemActions.Player.TouchPoint.performed += OnTouchPerformed;
        _inputSystemActions.Player.TouchPoint.canceled += OnTouchCancelled;
    }

    private void OnDisable()
    {
        _inputSystemActions.Player.TouchPoint.performed -= OnTouchPerformed;
        _inputSystemActions.Player.TouchPoint.canceled -= OnTouchCancelled;
        _inputSystemActions.Disable();
    }

    private void OnTouchPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Touch");
        // change public bool
        TouchHeld = true;
        // read position from input action
        Vector2 TouchPosition = context.ReadValue<Vector2>();
        // save start position
        TouchStartPosition = TouchPosition;
        //update current position - here it's our start
        TouchCurrentPosition = TouchPosition;
        // send event notification for listeners
        TouchStarted?.Invoke(TouchPosition);
        Debug.Log("Touch Start Pos: " + TouchStartPosition);

        if (_lastTapTime >= 0f &&
           Time.unscaledTime - _lastTapTime <= _doubleTapTime)
        {
            Debug.Log("Double tap detected!");
            BombPressed?.Invoke();
            _lastTapTime = -1f;
        }
        else
        {
            _lastTapTime = Time.unscaledTime;
        }
    }

    private void OnTouchCancelled(InputAction.CallbackContext context)
    {
        Debug.Log("Release");
        // change public bool
        TouchHeld = true;
        // send notification for listeners of last known position
        TouchEnded?.Invoke(TouchCurrentPosition);
        Debug.Log("Touch End Pos: " + TouchCurrentPosition);
        // clear out touch inputs when there's no input
        TouchStartPosition = Vector2.zero;
        TouchCurrentPosition = Vector2.zero;
    }

    private void Update()
    {
        if (TouchHeld)
        {
            TouchCurrentPosition =
                _inputSystemActions.Player.TouchPoint.ReadValue<Vector2>();
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (_lastClickTime >= 0f &&
                Time.unscaledTime - _lastClickTime <= _doubleTapTime)
            {
                Debug.Log("Double mouse click detected!");
                BombPressed?.Invoke();
                _lastClickTime = -1f;
            }
            else
            {
                _lastClickTime = Time.unscaledTime;
            }
        }
    }
}
