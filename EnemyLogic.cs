using UnityEngine;

public class EnemyLogic : MonoBehaviour
{
    public int health = 10;
    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
