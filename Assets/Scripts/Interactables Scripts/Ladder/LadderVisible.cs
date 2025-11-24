using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LadderVisible : Interactables
{
    [SerializeField] GameObject pickLadder;
    [SerializeField] GameObject atticLadder;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip ladderAudio;

    protected override void Interact()
    {
        if (pickLadder == null)
        {
            ActivatingLadder();
        }
    }

    void ActivatingLadder ()
    {
        
            if(!audS.isPlaying)
            {
                audS.PlayOneShot(ladderAudio);
            }
            
            atticLadder.SetActive(true);
            Destroy(gameObject);
        
    }
}
