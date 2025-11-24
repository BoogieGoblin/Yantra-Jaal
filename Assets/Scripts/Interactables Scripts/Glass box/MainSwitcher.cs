using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainSwitcher : Interactables
{
    [SerializeField] GameObject lightsBack;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip switchOnAud;

    protected override void Interact()
    {
        if(lightsBack.activeSelf == false)
        {
            if(!audS.isPlaying)
            {
                audS.PlayOneShot(switchOnAud);
            }
            lightsBack.SetActive(true);
        }
    }
}
