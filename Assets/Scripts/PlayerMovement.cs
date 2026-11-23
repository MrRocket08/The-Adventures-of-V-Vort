using System;
using System.Xml;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D PlayerRB;

    [Header ("Movement")]
    public float maxSpeed;
    public float acceleration;
    public float deceleration;
    public float turnAcceleration;

    private InputAction moveAction;
    private Vector2 moveDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable() {
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    void Update() {
        // Clamp diagonals at magnitude 1 (lowkey minecraft godbridging vibes iykyk)
        moveDirection = Vector2.Normalize(moveAction.ReadValue<Vector2>());
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 velocity = PlayerRB.linearVelocity;
        Vector2 target = moveDirection * maxSpeed;

        float rate;
        if (moveDirection == Vector2.zero)
            rate = deceleration;
        else if (Vector2.Dot(velocity, target) < 0f)
            rate = turnAcceleration;
        else
            rate = acceleration;

        PlayerRB.linearVelocity = Vector2.MoveTowards(velocity, target, rate * Time.fixedDeltaTime);
    }
}
