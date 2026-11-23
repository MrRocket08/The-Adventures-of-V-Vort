using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Rigidbody2D PlayerRB;
    public Rigidbody2D BulletRB;
    private InputAction shootAction;
    private Vector2 shootDirection;

    // OnEnable is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        shootAction = InputSystem.actions.FindAction("Attack");
        shootAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        shootDirection = Vector2.Normalize((Vector2)Input.mousePosition - PlayerRB.position);
    }

    void FixedUpdate()
    {
        
    }
}
