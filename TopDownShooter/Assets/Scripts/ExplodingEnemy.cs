using UnityEngine;
public class EnemySelfDestruct : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float FuseTime = 5f;
    [SerializeField] float explosionDistance = 1.5f;
    [SerializeField] private GameObject deathEffect;
    float stopMovingTimer = 0;
    GameObject FlyingEnemy;
    void Explode()
    {
        if (explosionDistance <= 2 && FuseTime >= 0) ;
        Destroy(gameObject);
      
        




    }



































    } 