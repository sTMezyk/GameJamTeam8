using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Vector2 _input;
    private Camera cam;
    [SerializeField] private float speed = 10;
    [SerializeField] private FOV fov;

    void Start ()
    {
        _rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }
    private void FixedUpdate()
    {  
        _rb.linearVelocity = _input * speed;
        Vector3 mousePos = Mouse.current.position.ReadValue();
        fov.SetAimDirection(mousePos);
        fov.SetOrigin(transform.position);
    }
    
    public void Movement(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>();
    }
}
