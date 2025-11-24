using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glassbox : Interactables
{
    [SerializeField] GameObject hammer;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip glassBreak;
    [SerializeField] AudioClip itemReqAud;

    float destroyDelay = 0.5f;

    MeshRenderer glassboxMesh;

    private void Start()
    {
        glassboxMesh = GetComponent<MeshRenderer>();
    }

    protected override void Interact()
    {
        if(hammer == null)
        {
            glassboxMesh.enabled = false;

            if (!audS.isPlaying)
            {
                audS.PlayOneShot(glassBreak);
            }

            Invoke("GlassDestroy", destroyDelay);
            
        }
        else
        {
            if (!audS.isPlaying)
            {
                audS.PlayOneShot(itemReqAud);
            }
        }
    }

    void GlassDestroy()
    {
        Destroy(gameObject);
    }
}
