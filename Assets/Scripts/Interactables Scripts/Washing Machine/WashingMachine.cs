using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WashingMachine : Interactables
{
    [SerializeField] GameObject buttton;
    [SerializeField] GameObject buttonD;

    [SerializeField] BoxCollider keyCollider;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip putButton;
    [SerializeField] AudioClip itemReqAud;

    private void Start()
    {
        buttton.SetActive(false);
        if(keyCollider != null)
        {
            keyCollider.enabled = false;
        }
    }


    protected override void Interact()
    {
        if (buttonD == null) 
        {
            gameObject.layer = 0;
            if(!audS.isPlaying)
            {
                audS.PlayOneShot(putButton);
            }
            buttton.SetActive(true);
        }
        else
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(itemReqAud);
            }
            
        }
    }

}
