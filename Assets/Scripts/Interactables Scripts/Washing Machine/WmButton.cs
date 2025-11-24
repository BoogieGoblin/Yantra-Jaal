using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WmButton : Interactables
{
    MeshRenderer meshRen;
    [SerializeField] GameObject bloodQuad;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip pickAud;

    float destroyDelay = 0.5f;

    private void Start()
    {
        meshRen = GetComponent<MeshRenderer>();
    }

    protected override void Interact()
    {
        meshRen.enabled = false;
        if(bloodQuad != null)
        {
            Destroy(bloodQuad);
        }
        if(!audS.isPlaying)
        {
            audS.PlayOneShot(pickAud);
        }
        

        Invoke("DestroyDelay", destroyDelay);
    }

    void DestroyDelay()
    {
        Destroy(gameObject);
    }

  

}
