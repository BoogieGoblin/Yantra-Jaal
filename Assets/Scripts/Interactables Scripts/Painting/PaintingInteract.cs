using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PaintingInteract : Interactables
{
    [SerializeField] GameObject slidingPuzzle;
    [SerializeField] GameObject compExit;
    [SerializeField] GameObject slidingControls;
    [SerializeField] GameObject treePhoto;
    [SerializeField] FirstPersonMovement movementScript;

    protected override void Interact()
    {
        if(slidingPuzzle != null)
        {
            movementScript.isDisable = true;
            compExit.SetActive(true);
            slidingControls.SetActive(true);
            treePhoto.SetActive(true);
            slidingPuzzle.SetActive(true);
        }
    }

}
