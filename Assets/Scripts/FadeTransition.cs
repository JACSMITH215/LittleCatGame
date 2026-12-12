using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FadeTransition : Transition
{
    [SerializeField] private Image FadeTarget;
    [SerializeField] private float fadeRate = 1f;

    public override void OpenTransition()
    {
        if(FadeCoroutine != null) return;

        FadeCoroutine = StartCoroutine(FadeIn());
    }

    public override void CloseTransition()
    {
        if(FadeCoroutine != null) return;

        FadeCoroutine = StartCoroutine(FadeOut());
    }

    public void SetActive(bool active)
    {
        if (active)
        {
            FadeTarget.gameObject.SetActive(true);
            FadeTarget.color = new Color(FadeTarget.color.r, FadeTarget.color.g, FadeTarget.color.b, 1f);
        }
        else
        {
            FadeTarget.gameObject.SetActive(false);
        }
    }

    public IEnumerator FadeIn()
    {
        FadeTarget.gameObject.SetActive(true);
        float opacity = 0f;

        while (opacity < 1f)
        {
            FadeTarget.color = new Color(FadeTarget.color.r, FadeTarget.color.g, FadeTarget.color.b, opacity);
            opacity += fadeRate*Time.unscaledDeltaTime;

            yield return null;
        }

        FadeTarget.color = new Color(FadeTarget.color.r, FadeTarget.color.g, FadeTarget.color.b, 1f);
        FadeCoroutine = null;
    }

    public IEnumerator FadeOut()
    {
        FadeTarget.gameObject.SetActive(true);
        float opacity = 1f;

        while (opacity > 0f)
        {
            FadeTarget.color = new Color(FadeTarget.color.r, FadeTarget.color.g, FadeTarget.color.b, opacity);
            opacity -= fadeRate*Time.unscaledDeltaTime;

            yield return null;
        }

        FadeTarget.color = new Color(FadeTarget.color.r, FadeTarget.color.g, FadeTarget.color.b, 0f);
        FadeCoroutine = null;
        FadeTarget.gameObject.SetActive(false);
    }
}
