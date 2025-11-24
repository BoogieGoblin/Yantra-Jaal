using System.Collections;
using UnityEngine;

public class HintsOperate : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player"; // Player's tag
    [SerializeField] private Transform player; // Assign in Inspector
    [SerializeField] private Vector3 highlightedScale = new Vector3(2f, 2f, 2f);
    [SerializeField] private Vector3 highlightedScalesmall = new Vector3(1f, 1f, 1f);
    [SerializeField] private float transitionDuration = 0.5f;

    [SerializeField] private BoxCollider pickObj;
    private MeshRenderer hintMesh;
    private Coroutine scalingCoroutine;

    [SerializeField] private float activationDistance = 3f; // Distance at which scaling starts
    private bool isScalingUp = false;

    private void Start()
    {
        hintMesh = gameObject.GetComponent<MeshRenderer>();

        transform.localScale = highlightedScalesmall; // Ensure it starts at small scale

        // Ensure pickObj is valid before accessing its properties
        if (pickObj != null)
        {
            hintMesh.enabled = pickObj.enabled;
        }
        else
        {
            hintMesh.enabled = false;
        }

        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag(playerTag);
            if (foundPlayer != null)
                player = foundPlayer.transform;
            else
                Debug.LogError("Player not found! Assign the player manually in the Inspector.", this);
        }
    }

    private void Update()
    {
        if (player != null)
        {
            Vector3 lookAtPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(lookAtPosition);
            transform.Rotate(0, 180, 0);

            // Distance check
            float distance = Vector3.Distance(player.position, transform.position);
            if (distance < activationDistance && !isScalingUp)
            {
                isScalingUp = true;
                StartScaling(highlightedScale);
            }
            else if (distance >= activationDistance && isScalingUp)
            {
                isScalingUp = false;
                StartScaling(highlightedScalesmall);
            }
        }

        if(pickObj != null)
        {
            hintMesh.enabled = pickObj.enabled;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            hintMesh.enabled = true;
            StartScaling(highlightedScale);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            StartScaling(highlightedScalesmall);
        }
    }

    private void StartScaling(Vector3 targetScale)
    {
        if (scalingCoroutine != null) StopCoroutine(scalingCoroutine);
        scalingCoroutine = StartCoroutine(ScaleOverTime(targetScale, transitionDuration));
    }

    private IEnumerator ScaleOverTime(Vector3 targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;
            t = Mathf.SmoothStep(0f, 1f, t); // Smooth transition
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            time += Time.deltaTime;
            yield return null;
        }

        transform.localScale = targetScale;
    }

}
