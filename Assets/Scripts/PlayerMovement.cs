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
        Vector3 mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        fov.SetAimDirection(mousePos-transform.position);
        fov.SetOrigin(transform.position);
    }
    
    public void Movement(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>();
    }
}
