using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    // ref: https://www.youtube.com/watch?v=Coch-PkHY54
    [Tooltip("A multiplier to the input; Set to a negative value fo flip horizontal rotation")]
    [SerializeField] private float faceSensitivity = 15f;
    [Tooltip("A multiplier to the input; Set to a negative value fo flip vertical rotation")]
    [SerializeField] private float lookSensitivity = 15f;
    [Tooltip("Maximum amount the player can rotate in a frame")]
    [SerializeField] private float maxFaceSpeed = 1.5f;
    [Tooltip("Maximum amount the player can tilt (up/down) in a frame")]
    [SerializeField] private float maxTiltSpeed = 1.5f;
    [SerializeField] private Camera playerCamera;
    [Tooltip("Limit to looking upwards")]
    [SerializeField] private float lookUpLimit = 90f;
    [Tooltip("Limit to looking downwards")]
    [SerializeField] private float lookDownLimit = -90f;

    private Vector2 lookInput = new();
    private float facingDirection = 0; // angle for looking right and left
    private float lookingDirection = 0; // angle for looking up and down


    private void Start()
    {
        // lock and hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        facingDirection += Mathf.Clamp(lookInput.x * Time.deltaTime * faceSensitivity, -maxFaceSpeed, maxFaceSpeed);
        lookingDirection += Mathf.Clamp(lookInput.y * Time.deltaTime * lookSensitivity, -maxTiltSpeed,  maxTiltSpeed);
        lookingDirection = Mathf.Clamp(lookingDirection, lookDownLimit, lookUpLimit) % 360;
        facingDirection %= 360;

        // Debug.Log("facingDirection:" + facingDirection.ToString());
        // Debug.Log("lookingDirection:" + lookingDirection.ToString());
        // applies the rotation (around the y axis) to the game object
        transform.localRotation = Quaternion.AngleAxis(facingDirection, transform.up);

        // applies the y rotation to the camera
        playerCamera.transform.localRotation = Quaternion.Euler(-lookingDirection, 0, 0) ;
    }

    // Getting look value
    public void OnLook(InputValue value) {
        lookInput = value.Get<Vector2>();
        // Debug.Log("lookInput "+ lookInput.ToString());
    }
}
