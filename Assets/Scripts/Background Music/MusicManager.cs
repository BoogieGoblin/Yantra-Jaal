using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{

    public BackMusic backMusic; // Reference to BackMusic script
    public float delayMusicTime = 4.5f;

    void Start()
    {
        StartCoroutine(DelayAndStartMusic());
    }

    IEnumerator DelayAndStartMusic()
    {
        yield return new WaitForSeconds(delayMusicTime);

        if (BackMusic.instance != null)
        {
            BackMusic.instance.StartMusic();
        }
        else
        {
            Debug.LogWarning("BackMusic instance not found.");
        }
    }

}

