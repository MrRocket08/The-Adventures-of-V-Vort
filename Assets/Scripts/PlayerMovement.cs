using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Vector2 movement;
    public Rigidbody2D RB;
    public float speed;
    private InputAction moveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable() {
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    void Update() {
        movement = moveAction.ReadValue<Vector2>();
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        RB.MovePosition(RB.position + movement.normalized * speed * Time.fixedDeltaTime);
    }
}
