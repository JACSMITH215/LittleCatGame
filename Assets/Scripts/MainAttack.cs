using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MainAttack : MonoBehaviour
{
    private bool canHit;
    private int damage;

    public void SetInitialInfo(int damage, bool flip = false)
    {
        this.damage = damage;
        GetComponent<SpriteRenderer>().flipX = flip;
    }

    public void SetCanHit()
    {
        canHit = true;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (canHit && other.gameObject.TryGetComponent(out MainEnemy enemy))
        {
            GameManager.Instance.AddEnemyHP(-damage);
            canHit = false;
        }
    }
}
