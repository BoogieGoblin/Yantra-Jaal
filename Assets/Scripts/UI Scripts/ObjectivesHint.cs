using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ObjectivesHint : MonoBehaviour
{
    [SerializeField] BloodPot bloodPot;
    [SerializeField] GameObject objective;
    [SerializeField] TextMeshProUGUI objectiveText;

    [SerializeField] GameObject ritualBook;
    [SerializeField] GameObject magicDoll;
    [SerializeField] GameObject enemyWitch;

    [SerializeField] Image targetImage;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip newObjSFX;

    string brightcolor = "#FF573390";
    string originalcolor = "#050E2E90";

    float delayTime = 1.5f;

    bool colorChanged = false;
    bool dollAccquired = false;
    bool dollActivated = false;
    bool witchGone = false;

    private void Start()
    {
        Invoke("ObjectiveStart", delayTime);
    }

    private void Update()
    {
        ObjectiveItems();
        ObjectiveDoll();
        ObjectiveActiveDoll();
        ObjectiveBackyard();
    }

    void ObjectiveStart()
    {
        objective.SetActive(true);
        ChangeColor();
    }

    void ObjectiveItems()
    {
        if(ritualBook == null)
        {
            Invoke("ExploreHouse", delayTime);
        }
        
    }

    void ObjectiveDoll()
    {
            if (magicDoll.activeSelf)
            {
                Invoke("TrapEntity", delayTime);
            }
            
    }

    void ObjectiveActiveDoll()
    {
        if(bloodPot.ritualDollActive == 1)
        {
            Invoke("RiyalTrapping", delayTime);
        }
    }

    void ObjectiveBackyard()
    {
        if(enemyWitch == null)
        {
            Invoke("BuryDoll", delayTime);
        }
        
    }

    void ChangeColor()
    {
        if(!audS.isPlaying)
        {
            audS.PlayOneShot(newObjSFX);
        }
        if (targetImage != null && ColorUtility.TryParseHtmlString(brightcolor, out Color newColor1))
        {
            targetImage.color = newColor1;

            StartCoroutine(ColorDelay());
        }
    }

    IEnumerator ColorDelay()
    {
        yield return new WaitForSeconds(delayTime);
        if (targetImage != null && ColorUtility.TryParseHtmlString(originalcolor, out Color newColor2)) targetImage.color = newColor2;
    }

    void ExploreHouse()
    {
        if (ritualBook == null && !colorChanged)
        {
            objectiveText.text = "- Find all 5 magic items";

            ChangeColor();
            colorChanged = true;

        }
    }

    void TrapEntity()
    {
        if (magicDoll.activeSelf && !dollAccquired)
        {
            objectiveText.text = "- Dip the magic doll into the blood-filled pot in the basement.";

            ChangeColor();
            dollAccquired = true;

        }
    }

    void RiyalTrapping()
    {
        if(bloodPot.ritualDollActive == 1 && !dollActivated)
        {
            objectiveText.text = "- Trap the Entity [E] using the Magic Item (Doll)";

            ChangeColor();
            dollActivated = true;
        }
    }

    void BuryDoll ()
    {
        if (enemyWitch == null && !witchGone)
        {
            objectiveText.text = "- Bury the doll in the Backyard.";

            ChangeColor();
            witchGone = true;
        }
    }

}
