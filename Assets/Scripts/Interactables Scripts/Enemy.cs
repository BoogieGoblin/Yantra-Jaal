using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Interactables
{
    EnemyAI script1;

    Animator anim;
    [SerializeField] ParticleSystem bloodParticle;

    [SerializeField] GameObject witchModel;
    [SerializeField] GameObject venomCam;

    float destroyEnemyDelayTime = 2f;
    float shortDelay = 1f;

    private void Start()
    {
        anim = GetComponent<Animator>();
        script1 = GetComponent<EnemyAI>();
    }

    protected override void Interact()
    {
            DestroyEnemy();
    }

    void DestroyEnemy()
    {
        if (script1 != null)
        {
            script1.enabled = false; // Disable Script1
            if (anim != null)
            {
                bloodParticle.Play();
                anim.enabled = false;
            }
            
        }
            Invoke("TrapEnemy", destroyEnemyDelayTime);
    }

    void TrapEnemy()
    {
        witchModel.SetActive(false);

        Invoke("VenomCamOn", destroyEnemyDelayTime);
        
    }

    void VenomCamOn()
    {
        bloodParticle.Stop();
        Invoke("VenomCamEnabled", shortDelay);
    }

    void VenomCamEnabled()
    {
        venomCam.SetActive(true);
        Destroy(gameObject);
    }
}
