using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WorldItem : Interactable
{
    [SerializeField] private ItemInfo item;
    [SerializeField] private int amount = 1;

    [Multiline]
    public string itemGetMsg;

    public override bool Interact()
    {
        DialogueSystem.Instance.SetMsg(null, itemGetMsg.Replace("<item>", item.itemName).Replace("<amount>", ""+amount));
        GameManager.Instance.AddItemToInventory(item,amount);

        Destroy(this.gameObject);
        return true;
    }
}