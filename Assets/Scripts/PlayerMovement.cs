using System;
using System.Xml;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D RB;

    [Header ("Movement")]
    public float maxSpeed;
    public float acceleration;
    public float deceleration;
    public float turnAcceleration;

    private InputAction moveAction;
    private Vector2 input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable() {
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    void Update() {
        // Clamp diagonals at magnitude 1 (lowkey minecraft godbridging vibes iykyk)
        input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 velocity = RB.linearVelocity;
        Vector2 target = input * maxSpeed;

        float rate;
        if (input == Vector2.zero)
            rate = deceleration;
        else if (Vector2.Dot(velocity, target) < 0f)
            rate = turnAcceleration;
        else
            rate = acceleration;

        RB.linearVelocity = Vector2.MoveTowards(velocity, target, rate * Time.fixedDeltaTime);
    }
}
