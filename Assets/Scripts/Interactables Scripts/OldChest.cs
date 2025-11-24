using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class OldChest : PadLockPassword
{
    [SerializeField] BoxCollider bookCollider;
    [SerializeField] GameObject cabinet;
    [SerializeField] GameObject keyLock;
    float destroyingTime = 1f;

    FirstPersonMovement movementScript;

    [SerializeField] NavMeshSurface navMeshSurface;

    [SerializeField] GameObject padlockUI;

    [SerializeField] AudioSource audS;
    

    //[SerializeField] PadLockPassword padlock;
    bool cabinetOpen;

    private void Start()
    {
        unlockPassword = 0;
        bookCollider.enabled = false;

        // Assign the FirstPersonMovement script to movementScript
        movementScript = FindObjectOfType<FirstPersonMovement>();
        
        // Check if the movementScript was successfully assigned
        if (movementScript == null)
        {
            Debug.LogError("FirstPersonMovement script not found in the scene.");
        }

        // Initialize the keyLock state
        keyLock.SetActive(false);
    }

  

    protected override void Interact()
    {

        // Check if movementScript is assigned before using it
        if (movementScript != null)
        {
            cabinetOpen = !cabinetOpen;
            keyLock.SetActive(cabinetOpen);
            padlockUI.SetActive(cabinetOpen);
            movementScript.isDisable = cabinetOpen;
            

        }
        else
        {
            Debug.LogError("movementScript is null. Make sure it's assigned correctly.");
        }

        if (unlockPassword == 1)
        {
            cabinet.GetComponent<Animator>().SetBool("IsOpen", true);
            keyLock.SetActive(false);
            padlockUI.SetActive(false);
            movementScript.isDisable = false;
            bookCollider.enabled = true;

            StartCoroutine(DestroyPadlock());
        }

    }

    public static void OpenChest()
    {
        unlockPassword = 1;
    }

    IEnumerator DestroyPadlock()
    {
        yield return new WaitForSeconds(destroyingTime);
        navMeshSurface.BuildNavMesh();
        
        gameObject.layer = default;
        Destroy(keyLock);
        Destroy(padlockUI);
    }
}
