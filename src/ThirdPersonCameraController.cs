using UnityEngine;

public class ThirdPersonCameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _PlayerTransform;
    [SerializeField] private Transform _OrientationTransform;
    [SerializeField] private Transform _PlayerVisualTransform;

    [Header("Camera Settings")]
    [SerializeField] private float _mouseSensitivity = 3f;
    [SerializeField] private float _cameraDistance = 6f;
    [SerializeField] private float _cameraHeight = 1.5f;
    [SerializeField] private float _minPitch = -20f;
    [SerializeField] private float _maxPitch = 55f;
    [SerializeField] private float _cameraSmoothSpeed = 15f;

    [Header("Player Settings")]
    [SerializeField] private float _rotationSpeed = 7f;

    private float _yaw;
    private float _pitch;

    private bool _isCursorLocked = true;

    private void Start()
    {
        SyncToCurrentCamera();
    }

    public void SyncToCurrentCamera()
    {
        Vector3 cameraAngles = transform.eulerAngles;

        _yaw = cameraAngles.y;
        _pitch = cameraAngles.x;

        if (_pitch > 180f)
        {
            _pitch -= 360f;
        }

        _pitch = Mathf.Clamp(
            _pitch,
            _minPitch,
            _maxPitch
        );
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursorForUI();
        }

        if (!CanControlCamera())
        {
            UnlockCursorForUI();
            return;
        }

        if (!_isCursorLocked)
        {
            return;
        }

        ReadMouseInput();
        UpdateOrientation();
        RotatePlayerVisual();
    }

    private void LateUpdate()
    {
        if (!CanControlCamera() || !_isCursorLocked)
        {
            return;
        }

        MoveCamera();
    }

    private void ReadMouseInput()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        _yaw += mouseX * _mouseSensitivity;
        _pitch -= mouseY * _mouseSensitivity;

        _pitch = Mathf.Clamp(
            _pitch,
            _minPitch,
            _maxPitch
        );
    }

    private void MoveCamera()
    {
        Vector3 cameraTargetPosition =
            _PlayerTransform.position +
            Vector3.up * _cameraHeight;

        Quaternion cameraRotation = Quaternion.Euler(
            _pitch,
            _yaw,
            0f
        );

        Vector3 desiredCameraPosition =
            cameraTargetPosition -
            cameraRotation * Vector3.forward * _cameraDistance;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredCameraPosition,
            _cameraSmoothSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            cameraRotation,
            _cameraSmoothSpeed * Time.deltaTime
        );
    }

    private void UpdateOrientation()
    {
        Quaternion horizontalRotation = Quaternion.Euler(
            0f,
            _yaw,
            0f
        );

        _OrientationTransform.forward =
            horizontalRotation * Vector3.forward;
    }

    private void RotatePlayerVisual()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection =
            _OrientationTransform.forward * verticalInput +
            _OrientationTransform.right * horizontalInput;

        if (inputDirection.sqrMagnitude < 0.01f)
        {
            return;
        }

        _PlayerVisualTransform.forward = Vector3.Slerp(
            _PlayerVisualTransform.forward,
            inputDirection.normalized,
            _rotationSpeed * Time.deltaTime
        );
    }

    private bool CanControlCamera()
    {
        if (GameManager.Instance == null)
        {
            return true;
        }

        GameState currentState =
            GameManager.Instance.GetCurrentGameState();

        return currentState == GameState.Play ||
               currentState == GameState.Resume;
    }

    public void LockCursorForGameplay()
    {
        _isCursorLocked = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursorForUI()
    {
        _isCursorLocked = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}