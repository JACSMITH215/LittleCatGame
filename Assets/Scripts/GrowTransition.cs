using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GrowTransition : Transition
{
    [SerializeField] private GameObject growTarget;
    [SerializeField] private float fadeRate = 2f;
    [SerializeField] private float maxScale = 200;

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

    public IEnumerator FadeIn()
    {
        growTarget.SetActive(true);
        float scale = 0.1f;

        while (scale < maxScale)
        {
            growTarget.transform.localScale = scale*Vector3.one;
            scale += fadeRate*Time.unscaledDeltaTime;

            yield return null;
        }

        growTarget.transform.localScale = maxScale*Vector3.one;
        FadeCoroutine = null;
    }

    public IEnumerator FadeOut()
    {
        growTarget.SetActive(true);
        float scale = maxScale;

        while (scale > 0.1f)
        {
            growTarget.transform.localScale = scale*Vector3.one;
            scale -= fadeRate*Time.unscaledDeltaTime;

            yield return null;
        }

        growTarget.transform.localScale = 0.1f*Vector3.one;
        FadeCoroutine = null;
        growTarget.SetActive(false);
    }
}
