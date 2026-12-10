using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MinionDisplay : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] minions;
    [SerializeField] private float displayWidth;

    public void SetMinions(Enemy2DBehavior[] enemies)
    {
        int nEnemies = enemies.Length;

        for(int i = 0; i < minions.Length; i++)
        {
            if(i < nEnemies)
            {
                minions[i].gameObject.SetActive(true);
                minions[i].sprite = enemies[i].GetSprite();
                minions[i].transform.localPosition = new Vector3((i+1)*displayWidth/(nEnemies+1)-0.5f*displayWidth,0,0);
            }
            else
            {
                minions[i].gameObject.SetActive(false);
            }
        }
    }
}