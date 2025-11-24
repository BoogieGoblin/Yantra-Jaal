using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissingPainting : Interactables
{
    [SerializeField] GameObject missingPiece;
    [SerializeField] GameObject slidePainting;

    protected override void Interact()
    {
        if(missingPiece == null)
        {
            slidePainting.gameObject.layer = LayerMask.NameToLayer("Interactable");
            Destroy(gameObject);
        }
    }

}
