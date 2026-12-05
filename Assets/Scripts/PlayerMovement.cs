 using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Vector2 _input;

    [SerializeField] private float speed = 10;

    void Start ()
    {
        _rb = GetComponent<Rigidbody2D>(); 
    }

    private void FixedUpdate()
    {  
        _rb.linearVelocity = _input * speed;
    }
    
    public void Movement(InputAction.CallbackContext context)
    {
        _input = context.ReadValue<Vector2>();
    }
}
