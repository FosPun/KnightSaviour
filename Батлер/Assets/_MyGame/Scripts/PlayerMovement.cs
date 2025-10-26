using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    
    private Rigidbody _rigidbody;
    private Animator _animator;
    private Unit _unit;
    private CharacterController _characterController;
    
    private GameObject _joystickUI;
    private Joystick _joystick;
    
    [SerializeField] private Vector3 _movement;
    [SerializeField] private Vector3 _movementVector;
    
    [SerializeField] private float moveSpeed;
    
    [SerializeField] private float rotationSpeed;
    private bool _isWalking = false;
    private void Start()
    {
        _joystickUI = GameObject.FindGameObjectWithTag("JoyStick");
        if (_joystickUI != null)
        {
            _joystick = _joystickUI.GetComponent<Joystick>();
        }
        _animator = GetComponentInChildren<Animator>();
        _unit = GetComponent<Unit>();
        _characterController = GetComponent<CharacterController>();
        if (!Application.isMobilePlatform && _joystick != null)
        {
            _joystickUI.SetActive(false);
        }

    }

    private void FixedUpdate()
    {
        
        Move();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        
        _movementVector = context.ReadValue<Vector2>().normalized;
        
    }
    

    private void Move()
    {
        if (_unit.isMerging)
        {
            _movementVector = Vector3.zero;
            _animator.SetBool("isWalking", false);
            return;
        }

        if (Application.isMobilePlatform)
        {
            _movement = new Vector3(_joystick.Horizontal,0, _joystick.Vertical) * moveSpeed;
        }
        else
        {
            _movement = new Vector3(_movementVector.x, 0 , _movementVector.y ) * moveSpeed;
        }
        _characterController.Move(_movement * Time.fixedDeltaTime);
        _isWalking = _movement.magnitude > 0;
        _animator.SetBool("isWalking", _isWalking);
        
        if (_movement == Vector3.zero) return;
        Quaternion targetRotation = Quaternion.LookRotation(_movement);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}
