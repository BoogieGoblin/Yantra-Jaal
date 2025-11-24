using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainInteract : Interactables
{
    [SerializeField] GameObject plier;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip chainBreak;
    [SerializeField] AudioClip itemReqAud;

    [SerializeField] GameObject[] objects;

    float destroyDelay = 0.5f;

    protected override void Interact()
    {
        if(plier == null)
        {
            foreach (GameObject obj in objects)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }

            if (!audS.isPlaying)
            {
                audS.PlayOneShot(chainBreak);
            }
            

            Invoke("DestroyDelay", destroyDelay);
        }

        else
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(itemReqAud);
            }
        }
    }

    void DestroyDelay ()
    {
        Destroy(gameObject);
        
    }
}
