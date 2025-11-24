using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintingOpen : Interactables
{
    [SerializeField] GameObject missingPiece;
    [SerializeField] Animator paintingAnim;

    protected override void Interact()
    {
        if(missingPiece == null)
        {
            paintingAnim.SetBool("IsOpen", true);
            gameObject.layer = default;
        }
    }
}
