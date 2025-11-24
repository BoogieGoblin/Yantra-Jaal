using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonWM : Interactables
{

    [SerializeField] GameObject hatch;
    bool hatchOpen;

    [SerializeField] BoxCollider keyCollider;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip hatchSound;

    private void Start()
    {
        keyCollider.enabled = false;
    }

    protected override void Interact()
    {
        hatchOpen = !hatchOpen;
        hatch.GetComponent<Animator>().SetBool("IsOpen", hatchOpen);
        if(!audS.isPlaying)
        {
            audS.PlayOneShot(hatchSound);
        }
        
        if (keyCollider != null)
        {
            keyCollider.enabled = hatchOpen;
            
        }

    }
}
