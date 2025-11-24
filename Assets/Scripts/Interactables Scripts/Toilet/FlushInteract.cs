using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlushInteract : Interactables
{
    [SerializeField] BoxCollider keyCollider;
    [SerializeField] GameObject flushWater;
    [SerializeField] ParticleSystem flushParticles;

    [SerializeField] GameObject basementKey;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip flushAud;

    float flushDestroy = 1.5f;

    private void Start()
    {
        keyCollider.enabled = false;
        basementKey.SetActive(false);
    }

    protected override void Interact()
    {
        if (flushWater != null)
        {
            flushParticles.Play();

            if(!audS.isPlaying)
            {
                audS.PlayOneShot(flushAud);
            }
            
        }
        StartCoroutine(Flushing());
        
    }

    IEnumerator Flushing()
    {
        if (flushWater != null)
        {
            yield return new WaitForSeconds(flushDestroy);
            keyCollider.enabled = true;
            basementKey.SetActive(true);
            Destroy(flushWater);

            Invoke("DestroyParticle", flushDestroy);
        }
    }

    void DestroyParticle()
    {
        Destroy(flushParticles);
    }
}
