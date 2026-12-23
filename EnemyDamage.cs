using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public PlayerHealth ph; // referencing player health script
    public int damage = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            ph.TakeDamage(1);
        }
    }
}
