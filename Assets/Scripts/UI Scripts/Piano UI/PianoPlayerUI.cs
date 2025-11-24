using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PianoPlayerUI : MonoBehaviour
{
    [SerializeField] SphereCollider magicSphere;
    [SerializeField] GameObject pianoBox;
    FirstPersonMovement movementScript;
    [SerializeField] PlayerLantern lanternScript;

    [SerializeField] Button[] keys; // White keys
    private Dictionary<KeyCode, Button> keyButtonMap;

    [SerializeField] Button[] keysbb; // Black keys
    private Dictionary<KeyCode, Button> keybButtonMap;

    [SerializeField] AudioSource audioSource; // Audio source
    [SerializeField] AudioClip[] whiteKeySounds; // Assign different sounds for white keys
    [SerializeField] AudioClip[] blackKeySounds; // Assign different sounds for black keys
    [SerializeField] AudioClip drawerAud;

    private Dictionary<KeyCode, AudioClip> keySoundMap; // White keys sound map
    private Dictionary<KeyCode, AudioClip> keybSoundMap; // Black keys sound map

    float disableDelay = 0.2f;
    float clickedDelay = 1f;
    bool isPianoDisabled = false;
    bool isOpen = false;

    string hexColor = "#383838";

    private List<KeyCode> inputSequence = new List<KeyCode>();
    private KeyCode[] targetSequence = { KeyCode.S, KeyCode.F, KeyCode.G, KeyCode.L, KeyCode.X, KeyCode.B };

    private void Start()
    {
        keyButtonMap = new Dictionary<KeyCode, Button>();
        keybButtonMap = new Dictionary<KeyCode, Button>();
        keySoundMap = new Dictionary<KeyCode, AudioClip>();
        keybSoundMap = new Dictionary<KeyCode, AudioClip>();

        // White keys
        KeyCode[] whiteKeys = { KeyCode.A, KeyCode.D, KeyCode.G, KeyCode.H, KeyCode.K, KeyCode.Z, KeyCode.C, KeyCode.V, KeyCode.N, KeyCode.M };
        int whiteKeyCount = Mathf.Min(keys.Length, whiteKeySounds.Length, whiteKeys.Length);

        for (int i = 0; i < whiteKeyCount; i++)
        {
            keyButtonMap[whiteKeys[i]] = keys[i];
            keySoundMap[whiteKeys[i]] = whiteKeySounds[i]; // Assign corresponding sounds
        }

        // Black keys
        KeyCode[] blackKeys = { KeyCode.S, KeyCode.F, KeyCode.J, KeyCode.L, KeyCode.X, KeyCode.B, KeyCode.M };
        int blackKeyCount = Mathf.Min(keysbb.Length, blackKeySounds.Length, blackKeys.Length);

        for (int i = 0; i < blackKeyCount; i++)
        {
            keybButtonMap[blackKeys[i]] = keysbb[i];
            keybSoundMap[blackKeys[i]] = blackKeySounds[i]; // Assign corresponding sounds
        }

        movementScript = FindObjectOfType<FirstPersonMovement>();
        movementScript.isDisable = true;
        lanternScript.enabled = false;
        magicSphere.enabled = isOpen;
    }


    void Update()
    {
        if (movementScript != null && !isPianoDisabled)
        {
            movementScript.isDisable = true;
            lanternScript.enabled = false;
        }

        // Check white keys
        foreach (KeyCode key in keyButtonMap.Keys)
        {
            if (Input.GetKeyDown(key))
            {
                inputSequence.Add(key);
                StartCoroutine(ButtonClicked(keyButtonMap[key]));

                if (keySoundMap.ContainsKey(key))
                {
                    audioSource.PlayOneShot(keySoundMap[key]); // Play sound
                }

                if (ContainsTargetSequence(inputSequence, targetSequence))
                {
                    OpenPiano();
                }
            }
        }

        // Check black keys
        foreach (KeyCode key in keybButtonMap.Keys)
        {
            if (Input.GetKeyDown(key))
            {
                inputSequence.Add(key);
                StartCoroutine(ButtonClickedb(keybButtonMap[key]));

                if (keybSoundMap.ContainsKey(key))
                {
                    audioSource.PlayOneShot(keybSoundMap[key]); // Play sound
                }

                if (ContainsTargetSequence(inputSequence, targetSequence))
                {
                    OpenPiano();
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            DisablePiano();
        }
    }

    void OpenPiano()//correct sequence entered
    {
        isOpen = true;
        pianoBox.GetComponent<Animator>().SetBool("IsOpen", isOpen);
        audioSource.PlayOneShot(drawerAud);
        magicSphere.enabled = isOpen;
        inputSequence.Clear();
        Invoke("DestroyGameobj", clickedDelay);
    }

    bool ContainsTargetSequence(List<KeyCode> input, KeyCode[] target)
    {
        if (input.Count < target.Length)
            return false;

        // Check only the last `target.Length` inputs
        for (int i = 0; i < target.Length; i++)
        {
            if (input[input.Count - target.Length + i] != target[i])
            {
                return false; // Sequence does not match exactly
            }
        }

        return true; // Sequence matches perfectly
    }


    void DisablePiano()
    {
        isPianoDisabled = true;

        if (movementScript != null)
        {
            movementScript.isDisable = false;
            lanternScript.enabled = true;
        }

        StartCoroutine(HidePiano());
    }

    IEnumerator HidePiano()
    {
        yield return new WaitForSeconds(disableDelay);
        isPianoDisabled = false;
        if(gameObject != null)
        {
            gameObject.SetActive(false);
        }
        
    }

    IEnumerator ButtonClicked(Button btn)
    {
        btn.GetComponent<Image>().color = Color.grey;
        yield return new WaitForSeconds(clickedDelay);
        btn.GetComponent<Image>().color = Color.white;
    }

    IEnumerator ButtonClickedb(Button btn)
    {
        btn.GetComponent<Image>().color = Color.black;
        yield return new WaitForSeconds(clickedDelay);
        if (ColorUtility.TryParseHtmlString(hexColor, out Color newColor))
        {
            btn.GetComponent<Image>().color = newColor;
        }
    }

    void DestroyGameobj()
    {
        if(gameObject != null)
        {
            movementScript.isDisable = false;
            lanternScript.enabled = true;
            Destroy(gameObject);
        }
    }

    
        
}
