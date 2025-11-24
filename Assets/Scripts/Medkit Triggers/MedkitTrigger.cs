using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedkitTrigger : MonoBehaviour
{
    [SerializeField] GameObject medkit;
    [SerializeField] MedkitSpawnManager medkitSpawnManager;
    private void OnTriggerStay(Collider other)
    {
            if (other.gameObject.tag == "Player")
            {
                if (medkitSpawnManager.spawnCount < 1 && medkitSpawnManager.destroyedMedkit <= 1)
                {
                    if(medkit != null)
                {
                    medkit.SetActive(true);
                    medkitSpawnManager.SpawnCount();
                }
                    
                }

            }   
    }
}
