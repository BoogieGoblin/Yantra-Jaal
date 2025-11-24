using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClosePianoClue : MonoBehaviour
{

    FirstPersonMovement movementScript;
    [SerializeField] GameObject letterUI;

    private void Start()
    {
        movementScript = FindAnyObjectByType<FirstPersonMovement>();
        movementScript.isDisable = true;
    }

    private void Update()
    {
        movementScript.isDisable = true;
        if (Input.GetKeyDown(KeyCode.E))
        {
            letterUI.layer = LayerMask.NameToLayer("Interactable");
            movementScript.isDisable = false;
            gameObject.SetActive(false);
        }
    }

}
