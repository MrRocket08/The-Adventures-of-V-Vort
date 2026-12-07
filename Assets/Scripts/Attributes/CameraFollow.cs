using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public float followSpeed = 5f;
    public Transform target;

    [Range(0f, 1f)]
    public float mouseInfluence = 0.25f; // 0 = player only, 0.5 = exact midpoint, 1 = mouse only
    public float maxMouseDistance = 5f;  // Caps how far the cursor can pull the camera
    public float mouseSmoothTime = 0.12f; // How smoothly the camera pans

    private Camera cam;
    private Vector3 currentMouseOffset;
    private Vector3 offsetVelocity;

    void Start()
    {
        cam = GetComponent<Camera>();
    }
    
    // The following function was generated with the use of Claude Code to add mouse-tracking on top of MrRocket08's boilerplate
    void LateUpdate()
    {
        if (target == null || Mouse.current == null) return;

        // 1. Calculate where the mouse is relative to the CENTER of the screen (-0.5 to +0.5)
        // Using viewport coordinates prevents the camera's own movement from causing a feedback loop!
        Vector2 rawMousePos = Mouse.current.position.ReadValue();
        Vector3 viewportPos = cam.ScreenToViewportPoint(new Vector3(rawMousePos.x, rawMousePos.y, 0f));
        Vector2 centeredMouse = new Vector2(viewportPos.x - 0.5f, viewportPos.y - 0.5f) * 2f; // Range: -1 to +1

        // 2. Convert that screen offset into world units and clamp it
        Vector3 desiredOffset = mouseInfluence * maxMouseDistance * new Vector3(centeredMouse.x, centeredMouse.y, 0f);
        desiredOffset = Vector3.ClampMagnitude(desiredOffset, maxMouseDistance * mouseInfluence);

        // 3. Smoothly damp ONLY the mouse offset
        currentMouseOffset = Vector3.SmoothDamp(currentMouseOffset, desiredOffset, ref offsetVelocity, mouseSmoothTime);

        // 4. Lock directly onto the player's position + the smoothed mouse offset
        transform.position = new Vector3(
            target.position.x + currentMouseOffset.x,
            target.position.y + currentMouseOffset.y,
            -10f
        );
    }
}