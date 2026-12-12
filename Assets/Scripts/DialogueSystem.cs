using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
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

    private bool finalMsg;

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

    public void SetFinalMsg(string emitter, string msg)
    {
        SetMsg(emitter, msg);
        finalMsg = true;
    }

    public void PassMsg(bool sound = true)
    {
        if(sound && AudioManager.Instance != null) AudioManager.Instance.PlayMenuTickSound();

        if (finalMsg)
        {
            SceneManager.LoadScene("IntroScene");
            return;
        }

        if(nextMsgs.Count > 0)
        {
            UpdateMsg(nextMsgs[0].emitter, nextMsgs[0].msg);
            nextMsgs.RemoveAt(0);
        }
        else
        {
            nextMsgBtn.gameObject.SetActive(false);
            if(GameManager.Instance != null && GameManager.Instance.onBattle) BattleMenu.Instance.OpenOptions();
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

    public void CloseAllMsgs()
    {
        nextMsgs = new List<DialogueInfo>();
        PassMsg();
    }

    public bool MsgCurrentlyShowing()
    {
        return DialoguePanelGO.activeSelf && nextMsgBtn.gameObject.activeSelf;
    }
}

[Serializable]
class DialogueInfo
{
    public string emitter;
    [Multiline]
    public string msg;

    public DialogueInfo(string emitter, string msg)
    {
        this.emitter = emitter;
        this.msg = msg;
    }
}
