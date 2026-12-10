using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BattleMenu : MonoBehaviour
{
    public static BattleMenu Instance;

    [SerializeField] private GameObject battleMenuGO;

    [Header("Battle Buttons")]
    [SerializeField] private ActionButton attackButton;
    [SerializeField] private ActionButton blockButton;
    [SerializeField] private ActionButton itemButton;
    [SerializeField] private ActionButton fleeButton;
    
    [SerializeField] private GameObject initialSelection;

    [Header("Main variables")]
    [SerializeField] private TextMeshProUGUI actionText;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        attackButton.GetComponent<Button>().onClick.RemoveAllListeners();
        attackButton.GetComponent<Button>().onClick.AddListener(() => AttackAction());

        blockButton.GetComponent<Button>().onClick.RemoveAllListeners();
        blockButton.GetComponent<Button>().onClick.AddListener(() => BlockAction());

        itemButton.GetComponent<Button>().onClick.RemoveAllListeners();
        itemButton.GetComponent<Button>().onClick.AddListener(() => ItemAction());

        fleeButton.GetComponent<Button>().onClick.RemoveAllListeners();
        fleeButton.GetComponent<Button>().onClick.AddListener(() => FleeAction());
    }

    public void OpenOptions()
    {
        battleMenuGO.SetActive(true);

        attackButton.SetInitialValues();

        SetItemBtnEnabled(true);

        EventSystem.current.SetSelectedGameObject(initialSelection!=null?initialSelection:attackButton.gameObject);
    }

    public void CloseOptions()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void SetActionText(string text)
    {
        actionText.text = text;
    }

    public void AttackAction()
    {
        GameManager.Instance.SetCurrentBattlePhase(GameManager.BattlePhase.Attack);
        initialSelection = attackButton.gameObject;
    }

    public void BlockAction()
    {
        GameManager.Instance.SetCurrentBattlePhase(GameManager.BattlePhase.Block);
        initialSelection = blockButton.gameObject;
    }

    public void ItemAction()
    {
        ItemMenu.Instance.OpenMenu();
        initialSelection = itemButton.gameObject;
    }

    public void FleeAction()
    {
        initialSelection = fleeButton.gameObject;
    }

    public void SetItemBtnEnabled(bool enabled)
    {
        itemButton.GetComponent<Button>().interactable = enabled;
        if(!enabled){
            initialSelection = attackButton.gameObject;
            EventSystem.current.SetSelectedGameObject(initialSelection);
        }
    }
}