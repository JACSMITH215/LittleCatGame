using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ScrollRect))]
public class ScrollRectEnsureVisible : MonoBehaviour
{
    RectTransform scrollRectTransform;
    RectTransform contentPanel;
    RectTransform selectedRectTransform;
    GameObject lastSelected;

    void Start()
    {
        scrollRectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        //just incase content panel gets created in start.
        if(contentPanel == null) contentPanel = GetComponent<ScrollRect>().content;

        GameObject selected = EventSystem.current.currentSelectedGameObject;

        if (selected == null)
        {
            return;
        }
        if (selected.transform.parent != contentPanel.transform)
        {
            return;
        }
        if (selected == lastSelected)
        {
            return;
        }

        float panelAnchoredPositionY = contentPanel.anchoredPosition.y;

        selectedRectTransform = selected.GetComponent<RectTransform>();
        if (panelAnchoredPositionY < (- selectedRectTransform.localPosition.y + (selectedRectTransform.rect.height/2) - scrollRectTransform.rect.height))
        {
            panelAnchoredPositionY = - (selectedRectTransform.localPosition.y) + (selectedRectTransform.rect.height/2) - (scrollRectTransform.rect.height);
        }
        else if (panelAnchoredPositionY > - selectedRectTransform.localPosition.y - (selectedRectTransform.rect.height/2))
        {
            panelAnchoredPositionY = - (selectedRectTransform.localPosition.y) - (selectedRectTransform.rect.height/2);
        }

        contentPanel.anchoredPosition = new Vector2(contentPanel.anchoredPosition.x,panelAnchoredPositionY);

        lastSelected = selected;
    }
}