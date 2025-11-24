using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class DoorBreak : MonoBehaviour
{
    [SerializeField] GameObject magicItem;
    [SerializeField] NavMeshSurface navMeshSurface;

    [SerializeField] GameObject doorSlam;
    [SerializeField] BoxCollider doorCollider;

    [SerializeField] GameObject textSlam;

    [SerializeField] AudioSource audSource;
    [SerializeField] AudioClip doorSlamAud;

    float waitDestroy = 8f;
    [SerializeField] float longDelayStart = 2.1f;
    [SerializeField] float shortdelayStart = 1.1f;

    private void Start()
    {
        Invoke("DoorSlamNow", longDelayStart);
    }

    void DoorSlamNow()
    {
        if(magicItem == null)
        {
            if(!audSource.isPlaying)
            {
                audSource.PlayOneShot(doorSlamAud);
            }
            
            doorSlam.GetComponent<Animator>().SetBool("IsFallen", true);
            doorCollider.enabled = false;

            StartCoroutine(DestroyDoorSlamTrigger());
        }
    }

    IEnumerator DestroyDoorSlamTrigger()
    {
        Invoke("DoorSlamTextActivator", shortdelayStart);
        yield return new WaitForSeconds(waitDestroy);
        navMeshSurface.BuildNavMesh();
        Destroy(textSlam);
        Destroy(gameObject);
    }

    void DoorSlamTextActivator()
    {
        textSlam.SetActive(true);
    }
}
