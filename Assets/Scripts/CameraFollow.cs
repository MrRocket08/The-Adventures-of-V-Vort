using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public float followSpeed = 5f;
    public Transform target;

    [Range(0f, 1f)]
    public float mouseInfluence = 0.25f; // 0 = player only, 0.5 = exact midpoint, 1 = mouse only
    public float maxMouseDistance = 5f;  // Caps how far the cursor can pull the camera

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Get mouse position in 2D world space
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        mouseScreenPos.z = Mathf.Abs(transform.position.z);
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mouseScreenPos);

        // 2. Cap how far the mouse can pull away from the player
        Vector3 offset = mouseWorldPos - target.position;
        offset.z = 0f;
        offset = Vector3.ClampMagnitude(offset, maxMouseDistance);

        // 3. Average the player position and capped mouse position
        Vector3 targetPos = Vector3.Lerp(target.position, target.position + offset, mouseInfluence);
        targetPos.z = -10f;

        // 4. Smoothly move the camera
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
    }
}