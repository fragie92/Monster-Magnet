using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestAbility : MonoBehaviour
{
    public float damageAmount = 10;


    private void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.TryGetComponent(out EnemyHealth health))
        {
            health.DecreaseHealth(damageAmount);
        }
        print("Collide");
    }
}
