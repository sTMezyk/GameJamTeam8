using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Vector2 _input;
    private Camera _cam;
    [SerializeField] private float speed = 10;
    [SerializeField] private float acceleration = 50;
    [SerializeField] private float deceleration = 65;
    [SerializeField] private FOV fov;

    void Start ()
    {
        _rb = GetComponent<Rigidbody2D>();
        _cam = Camera.main;
    }
    private void FixedUpdate()
    {  
        Vector2 targerVelocity = _input * speed;
        float rate = _input.sqrMagnitude >0.01f ? acceleration : deceleration;
        _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, targerVelocity, rate*Time.fixedDeltaTime);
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
    
    public void Movement(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>();
    }
}
