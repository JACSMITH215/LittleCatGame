using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    public static IntroManager Instance;

    [Header("Player")]
    public Animator player;

    [Header("Camera")]
    public CinemachineCamera cinemachine;

    [Header("Sounds")]
    public AudioClip magicSound;
    public AudioClip fadeSound;

    [Header("Transitions")]
    [SerializeField] private FadeTransition fadeLightTransition;
    [SerializeField] private FadeTransition fadeTransition;

    private int phase = 0;
    private bool canStartPhase;

    private float waitForDialogue = -1;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        player.Play("Sleep");
        fadeTransition.CloseTransition();
    }

    void StartIntro()
    {
        canStartPhase = true;
    }

    public void StartButton()
    {
        Invoke(nameof(StartIntro), 2f);
    }

    void Update()
    {
        if(canStartPhase)
        {
            if(phase == 0)
            {
                DialogueSystem.Instance.SetMsg(null, "Durante años, esta familia ha criado gatos con mucho cariño y ternura");
                DialogueSystem.Instance.SetMsg(null, "Como agradecimiento, los gatos de la familia solían cazar ratas, ratones, y otros animales pequeños que infestaban la casa");
                DialogueSystem.Instance.SetMsg(null, "Ahora mismo la casa está siendo cuidada por una pequeña gatita de 3 meses");
                DialogueSystem.Instance.SetMsg(null, "Sin embargo estaba a punto de pasar algo que pondría a prueba a esta pequeña felina...");

                canStartPhase = false;
                waitForDialogue = 1f;
            }
            else if(phase == 1)
            {
                player.Play("Magic");
                if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(magicSound, transform.position);

                canStartPhase = false;
                Invoke(nameof(NextPhase), 1f);
            }
            else if(phase == 2)
            {
                DialogueSystem.Instance.SetMsg(null, "¡Oh no! ¡El mago ratón ha hechizado a la gatita!");

                canStartPhase = false;
                waitForDialogue = 0.5f;
            }
            else if(phase == 3)
            {
                fadeLightTransition.OpenTransition();
                if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(fadeSound, transform.position);

                canStartPhase = false;
                Invoke(nameof(NextPhase), 2f);
            }
            else if(phase == 4)
            {
                fadeTransition.SetActive(true);
                fadeLightTransition.CloseTransition();

                canStartPhase = false;
                Invoke(nameof(NextPhase), 2f);
            }
            else if(phase == 5)
            {
                SceneManager.LoadScene("MainScene");

                canStartPhase = false;
            }
        }

        if (waitForDialogue >= 0 && !DialogueSystem.Instance.MsgCurrentlyShowing())
        {
            Invoke(nameof(NextPhase), waitForDialogue);
            
            waitForDialogue = -1;
        }
    }

    void NextPhase()
    {
        phase += 1;
        canStartPhase = true;
    }
}
