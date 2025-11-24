using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonMovement : MonoBehaviour
{
    private AudioSource footstepAudioSource; // For footsteps
    private AudioSource jumpAudioSource;     // For jump sound

    [SerializeField] private AudioClip footstepsSfx;
    [SerializeField] private AudioClip jumpSfx;

    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;

    public bool isDisable = false;

    public Transform cameraTransform; // Reference to the camera for looking around

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked; // Lock the cursor to the screen center

        // Add two separate AudioSources
        footstepAudioSource = gameObject.AddComponent<AudioSource>();
        jumpAudioSource = gameObject.AddComponent<AudioSource>();

        footstepAudioSource.clip = footstepsSfx;
        footstepAudioSource.loop = true; // Make footsteps loopable
    }

    void Update()
    {

        if (isDisable)
        {
            footstepAudioSource.Stop();
            jumpAudioSource.Stop();
            return;
        }

        if (!PausedMenu.gameIsPaused)
        {
            // Ground Check
            isGrounded = characterController.isGrounded;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f; // Ensure the player sticks to the ground
            }

            // Movement Input
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            Vector3 move = transform.right * moveX + transform.forward * moveZ;

            // Play footsteps only when moving and grounded, and not jumping
            if ((Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveZ) > 0.1f) && isGrounded && velocity.y <= 0)
            {
                if (!footstepAudioSource.isPlaying)
                {
                    footstepAudioSource.Play(); // Start playing footsteps if moving and on the ground
                }
            }
            else
            {
                if (footstepAudioSource.isPlaying)
                {
                    footstepAudioSource.Stop(); // Stop footsteps when not moving or jumping
                }
            }

            // Apply movement
            characterController.Move(move * moveSpeed * Time.deltaTime);

            // Jumping
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                jumpAudioSource.PlayOneShot(jumpSfx); // Play jump sound
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity); // Apply jump force
            }

            // Apply gravity
            velocity.y += gravity * Time.deltaTime;
            characterController.Move(velocity * Time.deltaTime);

            // Mouse Look (Camera Rotation)
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX); // Rotate the player horizontally
            cameraTransform.localRotation = Quaternion.Euler(cameraTransform.localRotation.eulerAngles.x - mouseY, 0f, 0f); // Rotate the camera vertically
        } 
        else
        {
            footstepAudioSource.Stop();
            jumpAudioSource.Stop();
        }
    }
}
