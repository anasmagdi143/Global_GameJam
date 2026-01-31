using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;

    [Header("Settings")]
    public float smoothTime = 0.25f;
    public Vector3 offset = new Vector3(0f, 1f, -10f);
    public float minY = 0f; // The camera will NEVER go below this height

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Calculate X (Follow player normally)
        float targetX = target.position.x + offset.x;

        // 2. Calculate Y (Follow player, but STOP at minY)
        // Mathf.Max(A, B) returns the larger number. 
        // If 'target.y' is -5 and 'minY' is 0, it picks 0.
        float rawY = target.position.y + offset.y;
        float clampedY = Mathf.Max(rawY, minY);

        // 3. Combine them into the final position
        Vector3 targetPosition = new Vector3(targetX, clampedY, -10f);

        // 4. Smoothly move
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}