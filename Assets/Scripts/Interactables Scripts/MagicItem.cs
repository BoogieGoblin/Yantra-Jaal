using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MagicItem : Interactables
{
    [SerializeField] GameObject enemy;
    [SerializeField] GameObject doorSlamTrigger;
    MeshRenderer itemMesh;
    protected static int collectCount = 0;

    [SerializeField] ParticleSystem magicParticle;

    float waitingTime = 1.6f;
    float rotationSpeed = 165f;

    // Start is called before the first frame update
    void Start()
    {
        collectCount = 0;
        itemMesh = GetComponent<MeshRenderer>();
        
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    protected override void Interact()
    {
        if (gameObject != null)
        {
            StartCoroutine(CollectItem());
        }

        if(doorSlamTrigger != null)
        {
            doorSlamTrigger.SetActive(true);
        }
    }

    IEnumerator CollectItem()
    {
        collectCount++;
        itemMesh.enabled = false;
        gameObject.layer = default;

        if (enemy != null)
        {
            enemy.SetActive(true);
        }

        if (magicParticle != null)
        {
            magicParticle.Play();
        }

        yield return new WaitForSeconds(waitingTime);

        if(magicParticle != null)
        {
            Destroy(magicParticle);
        }
        
        Destroy(gameObject);
    }
}
