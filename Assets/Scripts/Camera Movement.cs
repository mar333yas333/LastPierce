using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLookAndZoom : MonoBehaviour
{
    public InputAction lookAction;
    public InputAction zoomActionU;
    public InputAction zoomActionD;

    [Header("Look Settings")]
    public float lookSensitivity = 0.2f;
    public float ZoomLookSensitivity = 1f;
    private float xRotation = 0f;
    private float yRotation = 0f;

    [Header("Zoom Settings")]
    public float zoomSpeed = 3.0f;
    public float minFOV = 10f;
    public float maxFOV = 60f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void OnEnable()
    {
        lookAction.Enable();
        zoomActionU.Enable();
        zoomActionD.Enable();
    }

    void OnDisable()
    {
        lookAction.Disable();
        zoomActionU.Disable();
        zoomActionD.Disable();
    }

    void Start()
    {
        // Locks cursor to center so moving mouse doesn't leave the game window
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (PauseMenu.IsPaused || Time.timeScale == 0f) return;

        // 1. Rotate View (Left, Right, Up, Down)
        Vector2 mouseDelta = lookAction.ReadValue<Vector2>() * lookSensitivity * ZoomLookSensitivity;
        yRotation += mouseDelta.x;
        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -80f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);

        // 2. Zoom FOV (Scroll Wheel)
        float scrollUp = zoomActionU.ReadValue<float>();
        float scrollDown = zoomActionD.ReadValue<float>();
        cam.fieldOfView -= scrollUp * zoomSpeed;
        cam.fieldOfView += scrollDown * zoomSpeed;
        ZoomLookSensitivity = 1f * (cam.fieldOfView / 60f);
        cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minFOV, maxFOV);
    }
}
