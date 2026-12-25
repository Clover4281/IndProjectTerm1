using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AttackArea : MonoBehaviour
{
    int damage;
    void Start()
    {
        damage = Random.Range(1, 5); // range between 1 and 5
    }

    private void OnTriggerEnter(Collider other)
    {

        if(other.GetComponent<EnemyLogic>() != null)
        {
            EnemyLogic h = other.GetComponent<EnemyLogic>();
            h.health = Mathf.RoundToInt(Mathf.Clamp(h.health - damage, 1, 10));
        }
    }
}
