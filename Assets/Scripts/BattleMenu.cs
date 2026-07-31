using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BattleMenu : MonoBehaviour
{
    [SerializeField] private GameObject battleMenuGO;

    // Battle Buttons
    [SerializeField] private GameObject skillButton;
    [SerializeField] private GameObject attackButton;
    [SerializeField] private GameObject itemButton;

    public void OpenOptions()
    {
        if (!battleMenuGO.activeSelf)
        {
            battleMenuGO.SetActive(true);

            EventSystem.current.SetSelectedGameObject(null);

            if(attackButton != null){
                EventSystem.current.SetSelectedGameObject(attackButton);
                attackButton.transform.localScale = 1.2f*Vector3.one;
            }
        }
    }

    public void CloseOptions()
    {
        EventSystem.current.SetSelectedGameObject(null);
        battleMenuGO.SetActive(false);
    }

    void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == skillButton)
        {
            if(battleMenuGO.transform.GetChild(1) != skillButton)
            {
                battleMenuGO.transform.DetachChildren();
                itemButton.transform.SetParent(battleMenuGO.transform);
                skillButton.transform.SetParent(battleMenuGO.transform);
                attackButton.transform.SetParent(battleMenuGO.transform);

                skillButton.transform.localScale = 1f*Vector3.one;
                attackButton.transform.localScale = 0.8f*Vector3.one;
                itemButton.transform.localScale = 0.8f*Vector3.one;
            }
        }
        else if (EventSystem.current.currentSelectedGameObject == attackButton)
        {
            if(battleMenuGO.transform.GetChild(1) != attackButton)
            {
                battleMenuGO.transform.DetachChildren();
                skillButton.transform.SetParent(battleMenuGO.transform);
                attackButton.transform.SetParent(battleMenuGO.transform);
                itemButton.transform.SetParent(battleMenuGO.transform);

                skillButton.transform.localScale = 0.8f*Vector3.one;
                attackButton.transform.localScale = 1f*Vector3.one;
                itemButton.transform.localScale = 0.8f*Vector3.one;
            }
        }
        else if (EventSystem.current.currentSelectedGameObject == itemButton)
        {
            if(battleMenuGO.transform.GetChild(1) != skillButton)
            {
                battleMenuGO.transform.DetachChildren();
                attackButton.transform.SetParent(battleMenuGO.transform);
                itemButton.transform.SetParent(battleMenuGO.transform);
                skillButton.transform.SetParent(battleMenuGO.transform);

                skillButton.transform.localScale = 0.8f*Vector3.one;
                attackButton.transform.localScale = 0.8f*Vector3.one;
                itemButton.transform.localScale = 1f*Vector3.one;
            }
        }
    }
}