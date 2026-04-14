using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction shootAction;

    private float speed = 10.0f;
    private Vector2 direction;
    private Vector2 velocity;
    protected Vector2 lastDirection;

    void Start()
    {
        moveAction = playerInput.actions.FindAction("Move");
        shootAction = playerInput.actions.FindAction("Shoot");
    }

    void Update()
    {
        if (shootAction.WasPressedThisFrame())
        {
            Attack();
        }

        Movement();
    }

    private void Movement()
    {
        direction = moveAction.ReadValue<Vector2>();
        direction.Normalize();
        velocity = speed * direction * Time.deltaTime;
        transform.Translate(velocity);

        if (moveAction.IsPressed())
        {
            lastDirection = direction;
        }    
    }

    protected virtual void Attack()
    {

    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }
}
