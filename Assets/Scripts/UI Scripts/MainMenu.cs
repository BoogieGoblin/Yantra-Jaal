using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] static int indexOfScene = 0;
   public void PlayButton()
    {
        if(indexOfScene == 0)
        {
            SceneManager.LoadScene(5);
            indexOfScene++;
        }
        else
        {
            SceneManager.LoadScene(1);
        }
        
    }

    public void ExitButton()
    {
        Application.Quit();
    }
}
