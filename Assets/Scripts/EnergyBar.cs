using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class EnergyBar : MonoBehaviour
{
    public Slider slider;
    void Update()
    {
        if(GameManager.Instance != null)
        {
            slider.value = (float)GameManager.Instance.playerEnergy/(float)GameManager.Instance.playerMaxEnergy;
        }
    }
}
