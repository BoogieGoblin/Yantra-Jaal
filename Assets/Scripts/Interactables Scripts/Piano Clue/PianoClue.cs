using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PianoClue : Interactables
{
    [SerializeField] GameObject pianoClueUI;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip page_aud;
    protected override void Interact()
    {
        if(!pianoClueUI.active)
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(page_aud);
            }

            gameObject.layer = default;
            pianoClueUI.SetActive(true);
        }
        
    }
}
