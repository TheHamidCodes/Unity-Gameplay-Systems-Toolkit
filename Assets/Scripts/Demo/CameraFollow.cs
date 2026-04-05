using UnityEngine;

/// <summary>
/// Third-person camera with mouse-look orbit around the player.
/// Press Escape to unlock/lock cursor for UI interaction.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Header("Distance")]
    [SerializeField] private float distance = 8f;
    [SerializeField] private float height = 2f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 60f;

    [Header("Smoothing")]
    [SerializeField] private float smoothSpeed = 10f;

    private float yaw;
    private float pitch = 20f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (target != null)
        {
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            transform.position = target.position + rot * new Vector3(0f, height, -distance);
            transform.LookAt(target.position + Vector3.up * height * 0.5f);
        }
    }

    private void Update()
    {
        if (target == null) return;

        // P toggles cursor lock for UI interaction
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        // Only rotate when cursor is locked
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw   += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch  = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPos = target.position + rotation * new Vector3(0f, height, -distance);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * height * 0.5f);
    }
}
