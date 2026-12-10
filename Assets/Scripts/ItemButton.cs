using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    private Button btn;

    // Battle Buttons
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemDesc;
    private int amount;
    [SerializeField] private TextMeshProUGUI itemAmount;


    void Start()
    {
        btn = GetComponent<Button>();

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => UseItem());
    }

    public void SetInitialInfo(Sprite img, string name, string desc, int amount)
    {
        itemIcon.sprite = img;
        itemName.text = name;
        itemDesc.text = desc;
        this.amount = amount;
        itemAmount.text = ""+amount;
    }

    void UseItem()
    {
        if(GameManager.Instance.UseItem(itemName.text)){
            ItemMenu.Instance.SetButtons();
            ItemMenu.Instance.CloseMenu();
            BattleMenu.Instance.SetItemBtnEnabled(false);
        }
    }

    public int GetAmount()
    {
        return amount;
    }
}