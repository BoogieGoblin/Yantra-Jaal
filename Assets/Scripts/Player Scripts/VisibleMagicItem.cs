using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class VisibleMagicItem : MagicItem
{
    GameObject dollItem;
    //bool canTrapEnemy = false;

    [SerializeField] int magicItemCount = 5;

    [SerializeField] GameObject ItemCollected;
    [SerializeField] GameObject dollCountImg;
    [SerializeField] TextMeshProUGUI itemCountTxt;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip magicItemCollectsfx;

    float delayTime = 1f;
    float delayLong = 2f;
    float lastShownCount = 0;

    public int isDollVisible = 0;

    private void Start()
    {
        // Automatically find the child object named "MagicItem"
        dollItem = transform.Find("MagicDoll")?.gameObject;

        dollItem.SetActive(false);
        collectCount = 0;
    }

    private void Update()
    {
        ActivateDollitem();
        if(collectCount >= 1)
        {
            dollCountImg.SetActive(true);

            if(itemCountTxt != null)
            {
                itemCountTxt.text = collectCount.ToString() + " / 5";
            }
            
        }

    }

    void ActivateDollitem()
    {

        if (collectCount > lastShownCount && collectCount <= 5)
        {
            lastShownCount = collectCount;
            Invoke("ShowCollectedUI", delayTime);
        }

        if (collectCount >= magicItemCount)
        {
           
            dollItem.SetActive(true);
            isDollVisible = 1;

            //canTrapEnemy = true;

            //Draw radius to Destroy Enemy

            //Change Enemy Layer to interactable

            //Destroy enemy code
        }
        else
        {
            dollItem.SetActive(false);
        }
    }

    void ShowCollectedUI()
    {
        ItemCollected.SetActive(true);
        if(!audS.isPlaying)
        {
            audS.PlayOneShot(magicItemCollectsfx);
        }
        
        StartCoroutine(StartCollectedUI());
    }

    IEnumerator StartCollectedUI()
    {
        yield return new WaitForSeconds(delayLong);
        ItemCollected.SetActive(false);
    }

}
