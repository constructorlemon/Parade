using UnityEngine;
using UnityEngine.InputSystem;

// Reference: SpawnCampGames, How to make a DOOM CLONE in Unity
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 20f;
    [SerializeField] private float friction = 1f;
    [SerializeField] private float gravity = -10f;

    // Character Controller values
    private CharacterController playerCC;
    private Vector3 inputVector = new Vector3();
    private Vector3 movementVector = new Vector3();

    // for Headbob animation
    [SerializeField] private Animator camAnim;
    // for the Gun Animation
    [SerializeField] private Animator gunAnim;
    private bool isWalking = false;


    void Start()
    {
        playerCC = GetComponent<CharacterController>();
    }

    void Update()
    {
        MovePlayer();
    }

    // Player Input Values, using New Input System
    private Vector2 moveInput = new();
    public void OnMove(InputValue value) {
        moveInput = value.Get<Vector2>();
        if (moveInput.magnitude == 0) return;
        inputVector.x = moveInput.x;
        inputVector.z = moveInput.y;
        inputVector.Normalize();
        //Debug.Log("Your movement: "+ movementVector.ToString());
    }

    void MovePlayer() {
        // make sure we're moving based on where we're facing
        movementVector = transform.TransformDirection(inputVector);
        // apply speed and gravity to our movement vector
        movementVector = movementVector * playerSpeed + (Vector3.up * gravity);

        CheckForHeadBob();

        // manage momentum
        if (moveInput.magnitude == 0)
        {
            inputVector.x = Mathf.MoveTowards(inputVector.x, 0, friction * Time.deltaTime);
            inputVector.z = Mathf.MoveTowards(inputVector.z, 0, friction * Time.deltaTime);
        }

        // move player based on our final vector
        playerCC.Move(movementVector * Time.deltaTime);
    }

    void CheckForHeadBob() {
        isWalking = moveInput.magnitude > 0.1f;
        camAnim.SetBool("isWalking", isWalking);
        if(gunAnim) gunAnim.SetBool("isWalking", isWalking);
    }
}
