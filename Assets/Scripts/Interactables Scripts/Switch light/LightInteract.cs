using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightInteract : Interactables
{

    [SerializeField] GameObject lightSource;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip switchAudio;

    [SerializeField] public bool onOff;

    protected override void Interact()
    {
        onOff = !onOff;
        lightSource.SetActive(onOff);

        if (!audS.isPlaying)
        {
            audS.PlayOneShot(switchAudio);
        }
        
    }

}
