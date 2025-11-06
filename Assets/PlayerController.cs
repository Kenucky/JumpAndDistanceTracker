using UnityEngine;
using TMPro;


public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float gravity = -50f;

    public TextMeshProUGUI distanceText;

    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 startPosition;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;
    }

    void Update()
    {
        MovePlayer();
        UpdateDistanceUI();
    }

    void MovePlayer()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Input movement
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        controller.Move(move * moveSpeed * Time.deltaTime);


        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void UpdateDistanceUI()
    {
        if (distanceText)
        {
            float distance = Vector3.Distance(startPosition, transform.position);
            distanceText.text = $"Distance: {distance:F2} m";
        }
    }
}
