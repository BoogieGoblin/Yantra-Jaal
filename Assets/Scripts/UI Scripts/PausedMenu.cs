using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PausedMenu : MonoBehaviour
{
    public static bool gameIsPaused = false;
    public GameObject pauseMenuUI;

    [SerializeField] AudioSource enemyAudSource;

 
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(gameIsPaused)
            {
                Resume();
                enemyAudSource.enabled = true;
            }
            else
            {
                Paused();
                if (enemyAudSource.isPlaying)
                {
                    enemyAudSource.enabled = false;
                }
                if(!enemyAudSource.isPlaying)
                {
                    enemyAudSource.enabled = false;
                }
                
            }
        }
    }

    public void Resume()
    {
        enemyAudSource.enabled = true;
        Cursor.visible = false;  // Show the cursor
        Cursor.lockState = CursorLockMode.Locked; // Unlock cursor
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        gameIsPaused = false;
        EventSystem.current.SetSelectedGameObject(null);
    }

    void Paused()
    {
        Cursor.visible = true;  // Show the cursor
        Cursor.lockState = CursorLockMode.None; // Unlock cursor
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        gameIsPaused = true;
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void SettingsMenu()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void MainMenu()
    {
        Cursor.visible = false;  // Show the cursor
        Cursor.lockState = CursorLockMode.Locked; // Unlock cursor
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        gameIsPaused = false;
        EventSystem.current.SetSelectedGameObject(null);
        SceneManager.LoadScene(0);
    }
}
