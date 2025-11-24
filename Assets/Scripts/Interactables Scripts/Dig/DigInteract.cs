using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DigInteract : Interactables
{
    [SerializeField] GameObject shovel;
    protected override void Interact()
    {
        if (shovel == null)
        {
            Destroy(gameObject);
        }
    }
}
