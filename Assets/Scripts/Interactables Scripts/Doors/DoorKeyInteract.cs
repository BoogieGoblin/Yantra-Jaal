using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class DoorKeyInteract : Interactables
{
    [SerializeField] private GameObject door;
    [SerializeField] GameObject keyItem;
    private bool doorOpen;
    float delayTime = 0.5f;

    AudioSource doorAud;
    [SerializeField] AudioClip lockedDoorAud;
    [SerializeField] AudioClip unlockedDoorAud;

    [SerializeField] private NavMeshSurface navMeshSurface;


    private void OnTriggerEnter(Collider other)
    {
        if (keyItem == null)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                doorOpen = true;
                door.GetComponent<Animator>().SetBool("IsOpen", doorOpen);
                Invoke("UpdateNavMesh", delayTime);
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        doorAud = GetComponent<AudioSource>();
        // Optional: Check if NavMeshSurface is assigned
        if (navMeshSurface == null)
        {
            Debug.LogWarning("NavMeshSurface not assigned!");
        }
    }

    protected override void Interact()
    {
        if (keyItem == null)
        {
            // Toggle the door state
            doorAud.PlayOneShot(unlockedDoorAud);
            doorOpen = !doorOpen;
            door.GetComponent<Animator>().SetBool("IsOpen", doorOpen);

            // Update NavMesh after interacting with the door
            Invoke("UpdateNavMesh", delayTime);
        }
        else
        {
            doorAud.PlayOneShot(lockedDoorAud);
        }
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


