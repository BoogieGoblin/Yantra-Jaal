using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] GameObject screenSplatter1;
    [SerializeField] GameObject screenSplatter2;

    [SerializeField] GameObject medkitTriggers;

    [SerializeField] public float playerHealth;
    float maxHealth = 100f;

    private void Start()
    {
        playerHealth = maxHealth;
    }

    public void PlayerTakeDamage(float damage)
    {
        playerHealth = playerHealth - damage;

        if(playerHealth < 70)
        {
            medkitTriggers.SetActive(true);
            screenSplatter1.SetActive(true);
            screenSplatter2.SetActive(false);
        }
        

        if(playerHealth < 40)
        {
            screenSplatter1.SetActive(false);
            screenSplatter2.SetActive(true);
        }
        

        if (playerHealth <= 0)
        {
            //Player died
            SceneManager.LoadScene(3);
        }
    }

    public void PlayerHeal(float heal)
    {
        playerHealth += heal;
        if(playerHealth > maxHealth)
        {
            playerHealth = maxHealth;
        }

        if (playerHealth > 70)
        {
            medkitTriggers.SetActive(false);
            screenSplatter1.SetActive(false);
            screenSplatter2.SetActive(false);
        }
    }

    public float healthCheck()
    {
        return playerHealth;
    }
}
