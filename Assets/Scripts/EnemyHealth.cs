using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] HealthBar healthBar;

    public float health = 100;

    void Start()
    {
        healthBar.MaxHealth(health);
    }

    public void AddHealth(float amount)
    {
        health += amount;

        if (health > 100)
            health = 100;

        healthBar.SetHealth(health);
    }
    public void DecreaseHealth(float amount)
    {
        health -= amount;

        if (health < 0)
        {
            health = 0;
        }

        healthBar.SetHealth(health);
    }


}
