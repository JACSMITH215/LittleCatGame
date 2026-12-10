using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DataListHolder : MonoBehaviour
{
    public static DataListHolder Instance;

    public List<ItemInfo> itemList;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }
}