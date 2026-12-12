using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CatAttack : MonoBehaviour
{
    private int damage;

    List<Enemy2DBehavior> damagedEnemies = new List<Enemy2DBehavior>();

    public void SetInitialInfo(int damage, bool flip = false)
    {
        this.damage = damage;
        GetComponent<SpriteRenderer>().flipX = flip;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent(out Enemy2DBehavior enemy))
        {
            if (!damagedEnemies.Contains(enemy))
            {
                enemy.DealDamage(damage);
                damagedEnemies.Add(enemy);
            }
        }
    }
}
