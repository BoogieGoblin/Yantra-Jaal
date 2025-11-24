using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedkitSpawnManager : MonoBehaviour
{
    public int spawnCount;
    public int destroyedMedkit;

    private void Awake()
    {
        spawnCount = 0;
        destroyedMedkit = 0;
    }

    public int SpawnCount()
    {
        spawnCount++;
        return spawnCount;
    } 

    public int DecreaseSpawnCount()
    {
        spawnCount--;
        return spawnCount;
    }

    public int DestroyedMedkit()
    {
        destroyedMedkit++;
        return destroyedMedkit;
    }
}
