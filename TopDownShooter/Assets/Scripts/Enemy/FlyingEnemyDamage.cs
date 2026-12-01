using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingEnemyDamage : MonoBehaviour
{
    [SerializeField] int damage = 3;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
    }
}