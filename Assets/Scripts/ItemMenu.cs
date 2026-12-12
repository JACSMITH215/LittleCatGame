using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemMenu : MonoBehaviour
{
    public static ItemMenu Instance;

    [SerializeField] private GameObject ItemMenuGO;

    // Battle Buttons
    [SerializeField] private GameObject itemButtonPrefab;
    [SerializeField] private Transform itemButtonContainer;
    private GameObject initialSelection;

    [SerializeField] private Button backButton;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(() => CloseMenu());
    }

    public void OpenMenu()
    {
        ItemMenuGO.SetActive(true);
        if(itemButtonContainer.childCount != GameManager.Instance.itemsInInventory.Count) SetButtons();

        UpdateSelectedObject();
    }

    public void UpdateSelectedObject()
    {
        initialSelection = backButton.gameObject;
        foreach(Transform button in itemButtonContainer)
        {
            if(button.GetComponent<ItemButton>().GetAmount() > 0)
            {
                initialSelection = button.gameObject;
                break;
            }
        }
        EventSystem.current.SetSelectedGameObject(initialSelection);
    }

    public void SetButtons()
    {
        DeleteButtons();

        foreach(ItemInventory item in GameManager.Instance.itemsInInventory.Values)
        {
            GameObject itemBtn = Instantiate(itemButtonPrefab, itemButtonContainer);
            itemBtn.GetComponent<ItemButton>().SetInitialInfo(item.itemInfo.itemImg, item.itemInfo.itemName, item.itemInfo.itemDesc, item.amount);
        }
    }

    void DeleteButtons()
    {
        int numChildren = itemButtonContainer.childCount;
        for(int i = numChildren-1; i >= 0; i--)
        {
            Destroy(itemButtonContainer.GetChild(i).gameObject);
        }
    }

    public void CloseMenu()
    {
        if(AudioManager.Instance != null) AudioManager.Instance.PlayMenuTickSound();
        ItemMenuGO.SetActive(false);
        BattleMenu.Instance.OpenOptions();
    }
}