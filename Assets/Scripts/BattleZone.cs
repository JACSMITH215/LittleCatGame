using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleZone : MonoBehaviour
{
    public List<EnemyBehavior> enemies = new List<EnemyBehavior>();
    public int turn = 0;

    public void StartBattle()
    {
        for(int i = 0; i < enemies.Count; i++)
        {
            enemies[i].SetBattle(true, enemies[i].transform.position);
        }
    }
}
