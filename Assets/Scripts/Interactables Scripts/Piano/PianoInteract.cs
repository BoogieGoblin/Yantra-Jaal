using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PianoInteract : Interactables
{
    [SerializeField] SphereCollider magicSphere;
    [SerializeField] GameObject missingKeys;
    [SerializeField] GameObject pianoKeys;

    [SerializeField] GameObject keyAccess;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip chordsAud;
    [SerializeField] AudioClip itemReqAud;

    private void Start()
    {
        magicSphere.enabled = false;
        keyAccess.SetActive(false);
    }

    protected override void Interact()
    {
        if (!pianoKeys) 
        {

            Destroy(missingKeys);

            if(!audS.isPlaying)
            {
                audS.PlayOneShot(chordsAud);
            }
            
            gameObject.layer = default;
            if(keyAccess != null)
            {
                keyAccess.SetActive(true);
            }
            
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
