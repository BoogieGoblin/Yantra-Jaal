using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOvermenu : MonoBehaviour
{
   public void RestartButton()
    {
        SceneManager.LoadScene(2);
    }

    public void ExitToMain()
    {
        SceneManager.LoadScene(0);
    }
}
