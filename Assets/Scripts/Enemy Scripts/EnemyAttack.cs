using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] protected float damage = 40f;

    [SerializeField] AudioSource audS;
    [SerializeField] AudioClip enemyHit;

    PlayerHealth target;

    void Start()
    {
        target = FindObjectOfType<PlayerHealth>();
    }

    public void AttackHitEvent()
    {
        if (target == null) return;
        target.PlayerTakeDamage(damage);
        target.GetComponent<DisplayDamage>().ShowDamage();

        if (!audS.isPlaying)
        {
            audS.PlayOneShot(enemyHit);
        }
        
    }

}
