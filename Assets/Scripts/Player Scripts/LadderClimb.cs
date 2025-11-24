using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class LadderClimb : MonoBehaviour
{
    [SerializeField] CharacterController controller;
    [SerializeField] FirstPersonMovement movementScript; // Reference to your movement script

    private Vector3 climbVelocity;

    [SerializeField] float climbSpeed = 3f;

    private bool isClimbing = false;
    private bool isNearLadder = false;

    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");

        if (isNearLadder && Mathf.Abs(verticalInput) > 0.1f)
        {
            if (!isClimbing)
            {
                StartClimbing();
            }

            climbVelocity = new Vector3(0, verticalInput * climbSpeed, 0);
            controller.Move(climbVelocity * Time.deltaTime);
        }
        else if (isClimbing)
        {
            climbVelocity = Vector3.zero;
            controller.Move(climbVelocity * Time.deltaTime);
        }

        if (isClimbing && Input.GetKeyDown(KeyCode.Space))
        {
            StopClimbing(); // Exit ladder on jump
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            isNearLadder = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            isNearLadder = false;
            StopClimbing();
        }
    }

    private void StartClimbing()
    {
        isClimbing = true;
        movementScript.enabled = false; // Disable your main movement script
    }

    private void StopClimbing()
    {
        isClimbing = false;
        movementScript.enabled = true; // Re-enable it
    }
}
