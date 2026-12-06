using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Vector2 _input;
    private Camera _cam;
    [SerializeField] private float speed = 10;
    [SerializeField] private float acceleration = 50;
    [SerializeField] private float deceleration = 65;
    [SerializeField] private FOV fov;

    void Start ()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _cam = Camera.main;
    }
    private void FixedUpdate()
    {  
        Vector2 targerVelocity = _input * speed;
        float rate = _input.sqrMagnitude >0.01f ? acceleration : deceleration;
        _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, targerVelocity, rate*Time.fixedDeltaTime);
        Flip();
    }

    private void Update(){
        HandleFov();
    }

    
    private void HandleFov()
    {
        Vector3 mousePos = _cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        fov.SetAimDirection(mousePos-transform.position);
        fov.SetOrigin(transform.position);
    }

    private void Flip()
    {
        if (_input.x > 0)
            _spriteRenderer.flipX = false;
        else if (_input.x < 0)
            _spriteRenderer.flipX = true;
    }
    
    public void Movement(InputAction.CallbackContext context)
    {
        _animator.SetBool("IsMoving", true);
        if(context.canceled)
            _animator.SetBool("IsMoving", false);
        
        _input = context.ReadValue<Vector2>();
        _animator.SetFloat("InputX", _input.x);
        _animator.SetFloat("InputY", _input.y);
    }
}
