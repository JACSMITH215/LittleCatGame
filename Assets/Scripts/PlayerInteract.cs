using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private InputFormatText OverHeadMsg;

    private Interactable CurrentInteractable;

    void Update()
    {
        ManageInteract();
    }

    public void SetInteractable(Interactable interactable)
    {
        CurrentInteractable = interactable;
        
        if(interactable != null)
        {
            SetText(interactable.Msg);
            Debug.Log("Current Interactable: "+interactable.gameObject);
        }
        else
        {
            DeleteText();
        }
    }

    public void SetText(string text)
    {
        OverHeadMsg.gameObject.SetActive(true);
        OverHeadMsg.SetText(text);
    }

    public void DeleteText()
    {
        OverHeadMsg.DeleteText();
        OverHeadMsg.gameObject.SetActive(false);
    }

    public void ManageInteract()
    {
        if (UserInput.Instance.InteractInput)
        {
            Debug.Log("Interact");
            if (CurrentInteractable != null && CurrentInteractable.Interact())
            {
                SetInteractable(null);
            }
        }
    }
}
