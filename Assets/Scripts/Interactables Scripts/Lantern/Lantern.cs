using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lantern : Interactables
{
   

    protected override void Interact()
    {

        Destroy(gameObject);
        
    }

   
}
