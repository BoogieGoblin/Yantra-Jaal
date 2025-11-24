using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class McbInteract : Interactables
{
    [SerializeField] GameObject mcbDoor;

    bool doorOpen;

    protected override void Interact()
    {
        
            doorOpen = !doorOpen;
            mcbDoor.GetComponent<Animator>().SetBool("IsOpen", doorOpen);
    }
}
