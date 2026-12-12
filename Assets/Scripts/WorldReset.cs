using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WorldReset : Interactable
{
    public override bool Interact()
    {
        DialogueSystem.Instance.SetFinalMsg(null, "Muchas gracias por jugar!!!");

        return true;
    }
}