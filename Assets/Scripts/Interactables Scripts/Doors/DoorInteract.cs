using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class DoorInteract : Interactables
{
    [SerializeField] private GameObject door;
    private AudioSource doorSound;
    private bool doorOpen;
    float delayTime = 0.5f;

    [SerializeField] private NavMeshSurface navMeshSurface;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            doorOpen = true;
            door.GetComponent<Animator>().SetBool("IsOpen", doorOpen);
            Invoke("UpdateNavMesh", delayTime);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        doorSound = GetComponent<AudioSource>();
        // Check if NavMeshSurface is assigned
        if (navMeshSurface == null)
        {
            Debug.LogWarning("NavMeshSurface not assigned!");
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    protected override void Interact()
    {
        // Toggle the door state
        if (doorSound != null)
        {
            doorSound.Play();
        }
        doorOpen = !doorOpen;
        door.GetComponent<Animator>().SetBool("IsOpen", doorOpen);

        // Update NavMesh after interacting with the door
        Invoke("UpdateNavMesh", delayTime);
    }

    void UpdateNavMesh()
    {
        if (doorOpen)
        {
            // Disable NavMeshObstacle if present
            NavMeshObstacle obstacle = door.GetComponent<NavMeshObstacle>();
            if (obstacle != null)
            {
                obstacle.enabled = false;
            }

            // Build NavMesh synchronously with optimized settings
            if (navMeshSurface != null)
            {
                navMeshSurface.BuildNavMesh();
            }
            else
            {
                Debug.LogError("NavMeshSurface is null!");
            }
        }
        else
        {
            // Re-enable NavMeshObstacle when door is closed
            NavMeshObstacle obstacle = door.GetComponent<NavMeshObstacle>();
            if (obstacle != null)
            {
                obstacle.enabled = true;
            }
        }
    }
}