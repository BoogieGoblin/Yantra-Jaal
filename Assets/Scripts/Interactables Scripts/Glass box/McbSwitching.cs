using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class McbSwitching : Interactables
{

    [SerializeField] GameObject appearSwitch;
    [SerializeField] GameObject pickedSwitch;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip mcbSound;
    [SerializeField] AudioClip itemReqAud;

    float notAnyMoreInteractDelay = 0.15f;

    private void Start()
    {
        appearSwitch.SetActive(false);
    }

    protected override void Interact()
    {
        if(!pickedSwitch)
        {
            if(!audS.isPlaying)
            {
                audS.PlayOneShot(mcbSound);
            }

            appearSwitch.SetActive(true);
            Invoke("NotInteract", notAnyMoreInteractDelay);
        }
        else
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(itemReqAud);
            }
        }
    }

    void NotInteract()
    {
        gameObject.layer = default;
    }

}
