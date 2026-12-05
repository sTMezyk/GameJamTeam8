using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Vector2 _input;

    [SerializeField] private float speed = 10;
    [SerializeField] private FOV fov;

    void Start ()
    {
        _rb = GetComponent<Rigidbody2D>(); 
    }
    private void FixedUpdate()
    {  
        _rb.linearVelocity = _input * speed;
        fov.SetAimDirection(Mouse.current.position.ReadValue()*(-1));
        fov.SetOrigin(transform.position);
    }
    
    public void Movement(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>();
    }
}
