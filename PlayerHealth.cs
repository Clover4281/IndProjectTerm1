using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health;
    public int maxHealth = 20;

    
    void Start()
    {
        health = maxHealth;
    }

    
   public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
