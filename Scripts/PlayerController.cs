using UnityEngine;

// Moves the player with the arrow keys.
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 14f;
    public float RotateSpeed = 160f;

    public CharacterController characterController;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Input and movement both run here, so Move() is called once per frame.
    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal"); // left and right arrows
        float z = Input.GetAxisRaw("Vertical");   // up and down arrows

        // Left and right turn the player.
        transform.Rotate(0f, x * RotateSpeed * Time.deltaTime, 0f);

        // Up and down move the player along the direction it is facing.
        Vector3 moveDirection = transform.forward * z;
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
}