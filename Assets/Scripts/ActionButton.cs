using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class ActionButton : MonoBehaviour, ISelectHandler, IDeselectHandler 
{
    private bool hasInitialValues;
    [SerializeField] private string actionName;
    private Button btn;
    private Image img;
    private Vector3 startPosition;
    private Vector3 selectedRelativePosition;
    [SerializeField] private float offset;

    void Awake()
    {
        SetInitialValues();
    }

    void Start()
    {
        SetInitialValues();
    }

    public void SetInitialValues()
    {
        if(!hasInitialValues){
            btn = GetComponent<Button>();
            img = GetComponent<Image>();

            startPosition = transform.localPosition;
            selectedRelativePosition = offset*transform.localPosition.normalized;

            hasInitialValues = true;
        }
    }

    void Update()
    {
        img.SetNativeSize();
    }

    public void OnSelect(BaseEventData eventData)
    {
        if(AudioManager.Instance != null) AudioManager.Instance.PlayMenuTickSound();
        transform.localPosition = startPosition+selectedRelativePosition;
        BattleMenu.Instance.SetActionText(actionName);
    }

    public void OnDeselect(BaseEventData data) 
	{
        transform.localPosition = startPosition;
	}
}
