using UnityEngine;


/// <summary>
/// Controls the zoom functionality for a Cinemachine virtual camera
/// based on mouse scroll input. Allows setting of customizable
/// zoom speed, minimum, and maximum zoom levels.
/// </summary>
public class ZoomController : MonoBehaviour
{
    [Header("Zoom Configuration")]
    [Tooltip("The Cinemachine virtual camera to control the zoom level.")]
    public Unity.Cinemachine.CinemachineVirtualCamera cinemachineCamera;

    [Tooltip("Speed at which the camera zooms in/out.")]
    [Range(1f, 20f)]
    public float zoomSpeed = 5f;

    [Tooltip("Minimum allowed field of view (zoomed in).")]
    [Range(5f, 30f)]
    public float minZoom = 10f;

    [Tooltip("Maximum allowed field of view (zoomed out).")]
    [Range(40f, 90f)]
    public float maxZoom = 60f;

    private void Awake()
    {
        if (cinemachineCamera == null)
            cinemachineCamera = GetComponent<Unity.Cinemachine.CinemachineVirtualCamera>();

        if (cinemachineCamera == null)
        {
            Debug.LogWarning("Assign a Cinemachine virtual camera to enable zoom.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        float scrollData = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scrollData) > 0.01f)
            AdjustZoom(scrollData);
    }

    /// <summary>
    /// Adjusts the camera's field of view (FOV) based on scroll input.
    /// </summary>
    /// <param name="scrollInput">Scroll input from the mouse wheel.</param>
    private void AdjustZoom(float scrollInput)
    {
        if (cinemachineCamera == null) return;

        // Calculate the new field of view based on scroll input and speed
        float currentFOV = cinemachineCamera.m_Lens.FieldOfView;
        float targetFOV = Mathf.Clamp(currentFOV - scrollInput * zoomSpeed, minZoom, maxZoom);

        // Set the camera's field of view to the clamped target value
        cinemachineCamera.m_Lens.FieldOfView = targetFOV;
    }
}
