using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputFormatText : MonoBehaviour
{
    private Text textReg;
    private TextMeshProUGUI textTMP;
    private TextMeshPro textWorldTMP;

    private string initialText = "";
    private string text;

    private string keyCode = "";
    private string currentControlScheme = "";

    void Start()
    {
        VerifyTextUI();

        InitialSetText();
    }

    void Update()
    {
        if(currentControlScheme != "" && UserInput.Instance.playerInput.currentControlScheme != currentControlScheme)
        {
            UpdateText();

            UpdateInGameText(text);
        }
    }

    void InitialSetText()
    {
        if(initialText != "") return;

        if(textReg != null) initialText = textReg.text;
        if(textTMP != null) initialText = textTMP.text;
        if(textWorldTMP != null) initialText = textWorldTMP.text;

        if(initialText != "") SetText(initialText);
    }

    void VerifyTextUI()
    {
        if(textReg == null && textTMP == null && textWorldTMP == null)
        {
            if(TryGetComponent(out Text component)) textReg = component;
            if(TryGetComponent(out TextMeshProUGUI componentTMP)) textTMP = componentTMP;
            if(TryGetComponent(out TextMeshPro componentWorldTMP)) textWorldTMP = componentWorldTMP;
        }
    }

    public void SetText(string initialText)
    {
        VerifyTextUI();

        this.initialText = initialText;
        text = initialText;

        string pattern = @"<([^>]+)>";

        Match foundKey = Regex.Match(text, pattern);

        if (foundKey.Success)
        {
            keyCode = foundKey.Groups[1].Value;
            UpdateText();
        }

        UpdateInGameText(text);
    }

    public void DeleteText()
    {
        initialText = "";
        text = "";

        keyCode = "";
        currentControlScheme = "";

        
        UpdateInGameText("");
    }

    void UpdateInGameText(string text)
    {
        if(textReg != null) textReg.text = text;
        if(textTMP != null) textTMP.text = text;
        if(textWorldTMP != null) textWorldTMP.text = text;
    }

    void UpdateText()
    {
        var playerInput = UserInput.Instance.playerInput;
        var currentAction = playerInput.actions.FindAction(keyCode);

        if (currentAction != null)
        {
            text = initialText;

            int bindingIndex = currentAction.GetBindingIndex(group: playerInput.currentControlScheme);
            string keyName = currentAction.GetBindingDisplayString(bindingIndex);

            text = text.Replace("<"+keyCode+">", keyName);

            currentControlScheme = playerInput.currentControlScheme;
        }
    }
}