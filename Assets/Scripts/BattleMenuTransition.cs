using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BattleMenuTransition : Transition
{
    [SerializeField] private RectTransform battleMenu;
    [SerializeField] private RectTransform cameraMask;
    [SerializeField] private float fadeRate = 2f;
    private float moveDistance;

    public override void OpenTransition()
    {
        if(FadeCoroutine != null || !battleMenu.gameObject.activeSelf) return;

        moveDistance = Camera.main.pixelWidth;

        FadeCoroutine = StartCoroutine(FadeIn());
    }

    public override void CloseTransition()
    {
        if(FadeCoroutine != null || !battleMenu.gameObject.activeSelf) return;

        FadeCoroutine = StartCoroutine(FadeOut());
    }

    public void ResetPosition()
    {
        battleMenu.localPosition = new Vector3(0,0,0);
        cameraMask.localPosition = new Vector3(17.3f, 9.9f, cameraMask.localPosition.z);
    }

    public IEnumerator FadeIn()
    {
        float progress = 0f;
        UpdateElementsPosition(0);

        while (progress < 1f)
        {
            UpdateElementsPosition(progress*moveDistance);
            progress += fadeRate*Time.unscaledDeltaTime;

            yield return null;
        }
        
        UpdateElementsPosition(moveDistance);

        FadeCoroutine = null;
    }

    public IEnumerator FadeOut()
    {
        float progress = 1f;
        UpdateElementsPosition(moveDistance);

        while (progress > 0f)
        {
            UpdateElementsPosition(progress*moveDistance);
            progress -= fadeRate*Time.unscaledDeltaTime;

            yield return null;
        }

        UpdateElementsPosition(0);

        FadeCoroutine = null;
    }

    private void UpdateElementsPosition(float xPos)
    {
        battleMenu.localPosition = new Vector3(xPos,0,0);
        Vector3 maskPosition = Camera.main.ScreenToWorldPoint(battleMenu.position) + ((Vector3)cameraMask.GetWorldRect().center-cameraMask.position);
        //cameraMask.position = new Vector3(maskPosition.x,0,10);
        cameraMask.localPosition = new Vector3(maskPosition.x, maskPosition.y, cameraMask.localPosition.z);
    }
}
