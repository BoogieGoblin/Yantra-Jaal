using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DollBury : Interactables
{
    [SerializeField] ParticleSystem dirtFly;
    [SerializeField] GameObject dirt1;
    [SerializeField] GameObject dirt2;

    bool dirt1appear = false;

    float dirtDelay = 1f;
    float gameWindelay = 2f;

    protected override void Interact()
    {
        if(!dirt1appear)
        {
            dirtFly.Play();
            Invoke("DirtPlatform", dirtDelay);
        }

        if(dirt1appear)
        {
            dirtFly.Play();
            DirtPlatform2();
            
        }
        
    }

    void DirtPlatform()
    {
        dirtFly.Stop();
        dirt1.SetActive(true);
        dirt1appear = true;
    }

    void DirtPlatform2()
    {
        gameObject.layer = default;
        Invoke("DirtPlatform3", dirtDelay);

        
    }

    void DirtPlatform3()
    {
        dirtFly.Stop();
        dirt2.SetActive(true);
        gameObject.layer = default;

        Invoke("GameWin", gameWindelay);

    }

    void GameWin()
    {
        SceneManager.LoadScene(0);
    }
}
