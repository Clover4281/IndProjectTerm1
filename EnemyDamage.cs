using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public PlayerHealth ph; // referencing player health script
    public int damage = 2;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            ph.TakeDamage(1);
        }
    }
}
