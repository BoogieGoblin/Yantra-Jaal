using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrewInteract : Interactables
{
    [SerializeField] GameObject[] objects;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip screwAud;

    float destroyDelay = 0.5f;
 
    protected override void Interact()
    {
        foreach (GameObject obj in objects)
        {
            if(obj != null)
            {
                Destroy(obj);
            }
        }

        if(!audS.isPlaying)
        {
            audS.PlayOneShot(screwAud);
        }
        

        Invoke("DestroyDelay", destroyDelay);
    }

    void DestroyDelay()
    {
        Destroy(gameObject);
    }

}
