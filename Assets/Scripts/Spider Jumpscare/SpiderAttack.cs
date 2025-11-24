using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderAttack : MonoBehaviour
{
    [SerializeField] Animator spideyAnim;
    [SerializeField] float speed = -50;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip spiderJumpscare;
    private void Start()
    {
        spideyAnim.SetBool("IsWalking", true);
        if(!audS.isPlaying)
        {
            audS.PlayOneShot(spiderJumpscare);
        }

        StartCoroutine(MoveOverTime(new Vector3(0, 0, speed), 5f));
    }

    private IEnumerator MoveOverTime(Vector3 offset, float duration)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + offset;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos; // Ensure it lands exactly at the final position
        Destroy(gameObject);
    }
}
