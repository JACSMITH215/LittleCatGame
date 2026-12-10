using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogueSystem : MonoBehaviour
{
    public static DialogueSystem Instance;

    [SerializeField] private GameObject DialoguePanelGO;
    [SerializeField] private Button nextMsgBtn;
    [SerializeField] private GameObject TitleGO;
    [SerializeField] private TextMeshProUGUI emitterText;
    [SerializeField] private TextMeshProUGUI msgText;

    private List<DialogueInfo> nextMsgs = new List<DialogueInfo>();

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        nextMsgBtn.onClick.RemoveAllListeners();
        nextMsgBtn.onClick.AddListener(() => PassMsg());
    }

    void Update()
    {
        if (nextMsgBtn.gameObject.activeSelf)
        {
            EventSystem.current.SetSelectedGameObject(nextMsgBtn.gameObject);
        }
    }

    public void SetMsg(string emitter, string msg)
    {
        if (DialoguePanelGO.activeSelf)
        {
            if (!nextMsgBtn.gameObject.activeSelf)
            {
                nextMsgBtn.gameObject.SetActive(true);

                UpdateMsg(emitter, msg);
            }
            else
            {
                nextMsgs.Add(new DialogueInfo(emitter, msg));
            }
        }
    }

    public void PassMsg()
    {
        if(nextMsgs.Count > 0)
        {
            UpdateMsg(nextMsgs[0].emitter, nextMsgs[0].msg);
            nextMsgs.RemoveAt(0);
        }
        else
        {
            nextMsgBtn.gameObject.SetActive(false);
        }
    }

    private void UpdateMsg(string emitter, string msg)
    {
        if(emitter != null && emitter != "")
        {
            TitleGO.SetActive(true);
            emitterText.text = emitter;
        }
        else
        {
            emitterText.text = "";
            TitleGO.SetActive(false);
        }

        msgText.text = msg;
    }
}

class DialogueInfo
{
    public string emitter;
    public string msg;

    public DialogueInfo(string emitter, string msg)
    {
        this.emitter = emitter;
        this.msg = msg;
    }
}
