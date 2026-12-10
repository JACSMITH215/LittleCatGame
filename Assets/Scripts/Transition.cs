using System.Collections;
using UnityEngine;
public abstract class Transition : MonoBehaviour
{
    protected Coroutine FadeCoroutine = null;

    public virtual void OpenTransition()
    {
    }

    public virtual void CloseTransition()
    {
    }

    public bool transitionIsActive()
    {
        return FadeCoroutine != null;
    }
}
