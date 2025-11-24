using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrewBox : Interactables
{
    [SerializeField] Animator boxAnim;
    [SerializeField] BoxCollider woodenPiece;
    [SerializeField] GameObject screw1;
    [SerializeField] GameObject screw2;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip openSfx;
    [SerializeField] AudioClip cantOpen;

    private void Start()
    {
        woodenPiece.enabled = false;
    }
    protected override void Interact()
    {
        if(screw1 == null && screw2 == null)
        {
            if(!audS.isPlaying)
            {
                audS.PlayOneShot(openSfx);
            }
            
            boxAnim.SetBool("Gira", true);
            woodenPiece.enabled = true;
            gameObject.layer = default;
        }
        else
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(cantOpen);
            }
        }
        
    }
}
