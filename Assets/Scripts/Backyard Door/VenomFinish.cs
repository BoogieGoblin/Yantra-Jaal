using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenomFinish : MonoBehaviour
{
    [SerializeField] ParticleSystem destroyParticle;
    [SerializeField] GameObject venomObj;

    [SerializeField] GameObject backyardDoor;

    float delayTime = 2f;

    void Start()
    {
        StartCoroutine(VenomDestroying());
    }

    IEnumerator VenomDestroying()
    {
        destroyParticle.Play();
        yield return new WaitForSeconds(delayTime);
        Destroy(venomObj);
        backyardDoor.layer = LayerMask.NameToLayer("Interactable");
        Invoke("DestroyCam", delayTime);
    }

    void DestroyCam()
    {
        Destroy(gameObject);
    }
}
