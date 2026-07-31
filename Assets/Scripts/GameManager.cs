using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Transform player;
    public Transform player2D;

    public CinemachineCamera cinemachine;

    public GameObject OverworldContent;
    public GameObject OverworldUI;
    public GameObject BattleContent;
    public GameObject BattleUI;

    public bool onBattle;

    public int playerHP;
    public int playerMaxHP = 100;

    public float immuneTime = 1f;
    public float immuneTimer;
    public AudioClip hurtSound;

    public bool gameOver;


    public Transform SpawnPosition;
    public GameObject Platform2DEnemy;
    public float timeToSpawn = 2f;
    public float timeVariation = 0.8f;
    private float spawnTimer = 3f;

    public AudioClip worldMusic;
    public AudioClip battleMusic;

    public GameObject GameOverUI;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        playerHP = playerMaxHP;
    }

    void Update()
    {
        if (!gameOver)
        {
            if(immuneTimer > 0) immuneTimer -= Time.deltaTime;

            if (onBattle)
            {
                if(spawnTimer <= 0)
                {
                    Instantiate(Platform2DEnemy, SpawnPosition.position, Quaternion.identity);
                    spawnTimer = timeToSpawn + UnityEngine.Random.Range(-0.5f*timeVariation,0.5f*timeVariation);
                }

                if(spawnTimer > 0) spawnTimer -= Time.deltaTime;
            }
        }
    }

    public void SetCameraTarget(Transform target)
    {
        cinemachine.Target.TrackingTarget = target;
    }

    public void DealDamage(int amount)
    {
        if(!gameOver && immuneTimer <= 0)
        {
            playerHP = Math.Clamp(playerHP-amount, 0, playerMaxHP);
            if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(hurtSound, transform.position);
            if(playerHP > 0)
            {
                immuneTimer = immuneTime;
            }
            else
            {
                GameOver();
            }
        }
    }

    public void SetOnBattle(bool active)
    {
        onBattle = active;

        OverworldContent.SetActive(!active);
        BattleContent.SetActive(active);

        OverworldUI.SetActive(!active);
        BattleUI.SetActive(active);

        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAudio(active?battleMusic:worldMusic, true);
        }
    }

    public void GameOver()
    {
        gameOver = true;

        OverworldContent.SetActive(false);
        BattleContent.SetActive(false);

        OverworldUI.SetActive(false);
        BattleUI.SetActive(false);

        GameOverUI.SetActive(true);
    }
}
