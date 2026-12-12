using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance;

    [SerializeField] private GrowTransition growTransition;
    [SerializeField] private BattleMenuTransition battleMenuTransition;
    [SerializeField] private FadeTransition fadeTransition;

    [SerializeField] private GameObject EnemyCamera;

    private Coroutine TransitionCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void StartTransitionToBattle()
    {
        if(TransitionCoroutine == null)
        {
            TransitionCoroutine = StartCoroutine(TransitionToBattle());
        }   
    }

    private IEnumerator TransitionToBattle()
    {
        growTransition.OpenTransition();

        while (growTransition.transitionIsActive())
        {
            yield return null;
        }
        GameManager.Instance.SetOnBattle(true);

        growTransition.CloseTransition();
        TransitionCoroutine = null;
    }

    public void ResetBattleMenu()
    {
        battleMenuTransition.ResetPosition();
    }

    public void HideBattleMenu()
    {
        if(TransitionCoroutine == null)
        {
            TransitionCoroutine = StartCoroutine(HideBattleMenuTransition());
        }   
    }

    private IEnumerator HideBattleMenuTransition()
    {
        battleMenuTransition.OpenTransition();

        while (battleMenuTransition.transitionIsActive())
        {
            yield return null;
        }
        EnemyCamera.SetActive(false);
        GameManager.Instance.currentLevel.SetMinionDisplayActive(false);
        TransitionCoroutine = null;
    }

    public void ShowBattleMenu()
    {
        if(TransitionCoroutine == null)
        {
            TransitionCoroutine = StartCoroutine(ShowBattleMenuTransition());
        }   
    }

    private IEnumerator ShowBattleMenuTransition()
    {
        EnemyCamera.SetActive(true);
        GameManager.Instance.currentLevel.SetMinionDisplayActive(true);
        battleMenuTransition.CloseTransition();

        while (battleMenuTransition.transitionIsActive())
        {
            yield return null;
        }
        TransitionCoroutine = null;
    }

    public void StartTransitionOffBattle()
    {
        if(TransitionCoroutine == null)
        {
            TransitionCoroutine = StartCoroutine(TransitionOffBattle());
        }   
    }

    private IEnumerator TransitionOffBattle()
    {
        fadeTransition.OpenTransition();

        while (fadeTransition.transitionIsActive())
        {
            yield return null;
        }
        GameManager.Instance.SetOnBattle(false);

        fadeTransition.CloseTransition();
        TransitionCoroutine = null;
    }

    public void StartInitialFade()
    {
        if(TransitionCoroutine == null)
        {
            TransitionCoroutine = StartCoroutine(InitialFade());
        }  
    }

    private IEnumerator InitialFade()
    {
        fadeTransition.CloseTransition();

        while (fadeTransition.transitionIsActive())
        {
            yield return null;
        }

        GameManager.Instance.SetRPGPlayerCanMove(true);
        DialogueSystem.Instance.SetMsg("", "La gatita se ha encogido?! Ahora es más pequeña que una araña!");
        DialogueSystem.Instance.SetMsg("Gatita", "miau, qué me paso? xq todo se ve taaan grande ahora???");
        DialogueSystem.Instance.SetMsg("Gatita", "DEBO ENCONTRAR QUIEN IZO EZTO >:3");
        
        TransitionCoroutine = null;
    }
}