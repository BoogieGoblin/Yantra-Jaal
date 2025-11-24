using System.Collections;
using UnityEngine;

public class Medkit : Interactables
{
    [SerializeField] MedkitSpawnManager medkitSpawnManager;
    PlayerHealth playerHealth;

    [SerializeField] float healValue = 100f;
    [SerializeField] float waitDelay = 0.5f;

    [SerializeField] AudioSource audSource;
    [SerializeField] AudioClip cantHealAud;
 
    private bool isTryingToHeal = false;
    private float holdTimer = 0f;
    private bool actionTriggered = false;

    protected override void Interact()
    {
        // Find PlayerHealth from collider or scene
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<PlayerHealth>();
            }
        }

        if (playerHealth != null)
        {
            isTryingToHeal = true;
        }
        else
        {
            Debug.LogWarning("PlayerHealth not found.");
        }
    }

    private void Update()
    {
        if (isTryingToHeal && Input.GetKey(KeyCode.E) && playerHealth.healthCheck() != 100f)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= 2f && !actionTriggered)
            {
                actionTriggered = true;
                playerHealth.PlayerHeal(healValue);
                StartCoroutine(DestroyMedkit());
                medkitSpawnManager.DestroyedMedkit();
                medkitSpawnManager.DecreaseSpawnCount();
                Destroy(gameObject);
            }
            
        }

        else if (Input.GetKey(KeyCode.E) && playerHealth != null && playerHealth.healthCheck() == 100f)
        {
            if (!audSource.isPlaying)
            {
                audSource.PlayOneShot(cantHealAud);
            }
        }

        else
        { 
            isTryingToHeal = false;
            holdTimer = 0f;
            actionTriggered = false;
        }
    }

    IEnumerator DestroyMedkit()
    {
        yield return new WaitForSeconds(waitDelay);
    }
}
