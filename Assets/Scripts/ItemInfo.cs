using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewRPGItem", menuName = "Game Data/RPG Item")]
public class ItemInfo : ScriptableObject
{
    public string itemName;
    [Multiline]
    public string itemDesc;
    public Sprite itemImg;
}

public class ItemInventory
{
    public ItemInfo itemInfo;
    public int amount;

    public ItemInventory(ItemInfo itemInfo, int amount)
    {
        this.itemInfo = itemInfo;
        this.amount = amount;
    }
}