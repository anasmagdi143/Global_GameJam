using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target; // Drag your player object here

    [Header("Settings")]
    public float smoothTime = 0.25f; // Lower value = faster follow
    public Vector3 offset = new Vector3(0f, 1f, -10f); // Adjust Z to stay visible

    private Vector3 velocity = Vector3.zero;

    // LateUpdate is used for cameras to prevent jitter
    // It runs after the player has finished moving for the frame
    void LateUpdate()
    {
        if (target == null) return;

        // Define where the camera should be
        Vector3 targetPosition = new Vector3(target.position.x + offset.x, transform.position.y, transform.position.z);

        // Smoothly move the camera towards that target position
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}
