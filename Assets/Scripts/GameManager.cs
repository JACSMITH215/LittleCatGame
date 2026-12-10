using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Players")]
    public RPG2DPlayer player;
    public Platform2DPlayer player2D;

    [Header("Camera")]
    public CinemachineCamera cinemachine;

    [Header("Phases GameObjects")]
    public GameObject[] OverworldContent;
    public GameObject[] BattleContent;
    public GameObject[] AttackContent;
    public GameObject[] HurtContent;

    [Header("Battle variables")]
    public bool onBattle;
    public enum BattlePhase
    {
        Menu, Attack, Block, Hurt
    }
    public int currentBattlePhase;
    private bool enteringBattle;
    [SerializeField] private Transform battleMenuTarget;

    [Header("Player Resources")]
    public int playerHP;
    public int playerMaxHP = 100;

    public int playerEnergy;
    public int playerMaxEnergy = 100;

    [SerializeField] private AudioClip healSound;
    [SerializeField] private AudioClip recoverSound;

    [SerializeField] private GameObject combatTextGO;

    [Header("Enemy Resources")]
    public int enemyHP;
    public int enemyMaxHP = 100;

    [Header("Hurt Player variables")]
    public float immuneTime = 1f;
    public float immuneTimer;
    private bool isBlocking;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip blockSound;

    [Header("Attack Phase variables")]
    [SerializeField] private TextMeshProUGUI attackTimerText;
    [SerializeField] private float attackPhaseTime = 4*60f;
    private float attackPhaseTimer;

    private bool attackingMainEnemy;
    [SerializeField] private int mainAttackEnergyCost = 20;
    [SerializeField] private float timeBetweenMainAttacks = 0.5f;
    private float mainAttackTimer;

    [Header("Hurt Phase variables")]
    [SerializeField] private Transform SpawnPosition;
    [SerializeField] private GameObject Platform2DEnemy;
    
    public List<Enemy2DBehavior> remainingEnemies;
    private float timeToSpawn = 0.6f;
    private float timeToEndHurtPhase = 1.5f;
    private float spawnTimer = 1f;

    [Header("Music")]

    [SerializeField] private AudioClip worldMusic;
    [SerializeField] private AudioClip battleMusic;

    [Header("Game Over")]
    public bool gameOver;
    [SerializeField] private GameObject GameOverUI;

    [Header("Platform level")]

    public PlatformLevel currentLevel;
    public EnemyBehavior currentWorldEnemy;

    public Dictionary<string, ItemInventory> itemsInInventory = new(){};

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
        playerEnergy = playerMaxEnergy;

        enemyHP = enemyMaxHP;
    }

    void Update()
    {
        if(currentBattlePhase == (int)BattlePhase.Attack)
        {
            if(!gameOver && attackingMainEnemy && attackPhaseTimer > 0 && mainAttackTimer <= 0)
            {
                if(playerEnergy >= mainAttackEnergyCost)
                {
                    playerEnergy -=mainAttackEnergyCost;
                    mainAttackTimer = timeBetweenMainAttacks;
                    player2D.MainAttack();
                    enemyHP -= 20;

                    if(enemyHP <= 0)
                    {
                        enemyHP = 0;
                        SetOnBattle(false);
                    }
                }
                else
                {
                    AddPlayerEnergy(5*(int)attackPhaseTimer);
                    attackingMainEnemy = false;
                    currentLevel.enemy.beingHit = false;
                    player2D.ReturnToStart();
                }
            }
        }

        if(currentBattlePhase == (int)BattlePhase.Hurt)
        {
            if(remainingEnemies.Count > 0)
            {
                if(spawnTimer <= 0)
                {
                    remainingEnemies[0].transform.position = SpawnPosition.position;
                    remainingEnemies[0].Deploy();
                    remainingEnemies.RemoveAt(0);
                    //Instantiate(Platform2DEnemy, SpawnPosition.position, Quaternion.identity);
                    spawnTimer = (remainingEnemies.Count > 0)?timeToSpawn:timeToEndHurtPhase;
                }
            }
            else
            {
                if (!gameOver && spawnTimer <= 0)
                {
                    SetCurrentBattlePhase(BattlePhase.Menu);
                }
            }
        }

        UpdateTimers();
    }

    void UpdateTimers()
    {
        if(!gameOver){
            if(!player2D.GetIsReturningToStart() && currentBattlePhase == (int)BattlePhase.Attack && attackPhaseTimer > 0){
                attackPhaseTimer -= Time.deltaTime;
                if(attackPhaseTimer < 0) attackPhaseTimer = 0;
                if(attackTimerText != null && attackTimerText.gameObject.activeSelf) attackTimerText.text = ((int)attackPhaseTimer/60).ToString("00")+":"+((int)attackPhaseTimer%60).ToString("00");
                if(attackPhaseTimer == 0)
                {
                    player2D.ReturnToStart();
                }
            }
            if(spawnTimer > 0) spawnTimer -= Time.deltaTime;
            if(immuneTimer > 0) immuneTimer -= Time.deltaTime;
            if(mainAttackTimer > 0) mainAttackTimer -= Time.deltaTime;
        }
    }

    public void SetCameraTarget(Transform target)
    {
        cinemachine.Target.TrackingTarget = target;
    }

    public void DealDamage(int amount)
    {
        if(!gameOver && immuneTimer <= 0 && !(currentBattlePhase == (int)BattlePhase.Attack && attackPhaseTimer <= 0))
        {
            if(isBlocking) amount /= 2;

            AddPlayerHP(-amount);
            if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(isBlocking?blockSound:hurtSound, transform.position);
            if(playerHP > 0)
            {
                immuneTimer = (currentBattlePhase == (int)BattlePhase.Hurt)?0.5f:immuneTime;
            }
            else
            {
                GameOver();
            }
        }
    }

    public bool GetHurtStun()
    {
        return (immuneTime-immuneTimer<0.5f) || (currentBattlePhase == (int)BattlePhase.Hurt && immuneTimer > 0);
    }

    public void EnterBattle()
    {
        if (!enteringBattle)
        {
            TransitionManager.Instance.StartTransitionToBattle();
            enteringBattle = true;
        }
    }

    /*public void SetLevel(PlatformLevel level)
    {
        currentLevel = level;
    }*/

    public void SetWorldEnemy(EnemyBehavior currentWorldEnemy)
    {
        this.currentWorldEnemy = currentWorldEnemy;
    }

    public void BuildLevel(PlatformLevel level)
    {
        Transform levelParent = BattleContent[0].transform;
        GameObject createdLevel = Instantiate(level.gameObject, levelParent.position, Quaternion.identity, levelParent);
        currentLevel = createdLevel.GetComponent<PlatformLevel>();
    }

    public void SetOnBattle(bool active)
    {
        onBattle = active;

        if (active)
        {
            foreach(GameObject overworldGO in OverworldContent)
            {
                overworldGO.SetActive(false);
            }
            foreach(GameObject battleGO in BattleContent)
            {
                battleGO.SetActive(true);
            }

            BuildLevel(currentWorldEnemy.GetLevel());
            currentLevel.SetMinionDisplayActive(true);

            SetCurrentBattlePhase(BattlePhase.Menu);
        }
        else
        {
            BattleMenu.Instance.CloseOptions();

            immuneTimer = 0;
            spawnTimer = 0;
            mainAttackTimer = 0;
            attackingMainEnemy = false;

            playerEnergy = playerMaxEnergy;

            Destroy(currentLevel.gameObject);
            currentLevel = null;
            Destroy(currentWorldEnemy.gameObject);
            currentWorldEnemy = null;

            foreach(GameObject overworldGO in OverworldContent)
            {
                overworldGO.SetActive(true);
            }
            foreach(GameObject battleGO in BattleContent)
            {
                battleGO.SetActive(false);
            }

            cinemachine.GetComponent<CinemachineConfiner2D>().BoundingShape2D = null;
            SetCameraTarget(player.transform);
            player.SetBattleZone(null);
        }

        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAudio(active?battleMusic:worldMusic, true);
        }

        enteringBattle = false;
    }

    public void GameOver()
    {
        gameOver = true;

        foreach(GameObject overworldGO in OverworldContent)
        {
            overworldGO.SetActive(false);
        }
        foreach(GameObject battleGO in BattleContent)
        {
            battleGO.SetActive(false);
        }

        GameOverUI.SetActive(true);
    }

    public void SetCurrentBattlePhase(BattlePhase phase)
    {
        Debug.Log($"-Entering {phase} phase-");

        if(phase == BattlePhase.Block)
        {
            isBlocking = true;
            AddPlayerEnergy(50);
            phase = BattlePhase.Hurt;
        }

        if(currentBattlePhase != (int)phase)
        {
            ClosePhase(currentBattlePhase);
            currentBattlePhase = (int)phase;
        }
        OpenPhase(currentBattlePhase);
    }

    void ClosePhase(int battlePhase)
    {
        switch (battlePhase)
        {
            case (int)BattlePhase.Menu: SetMenuPhaseActive(false); break;
            case (int)BattlePhase.Attack: SetAttackPhaseActive(false); break;
            case (int)BattlePhase.Block: break;
            case (int)BattlePhase.Hurt: SetHurtPhaseActive(false); break;
        }
        SetGameObjectsActive(false, battlePhase);
    }

    void OpenPhase(int battlePhase)
    {
        SetGameObjectsActive(true, battlePhase);
        switch (battlePhase)
        {
            case (int)BattlePhase.Menu: SetMenuPhaseActive(true); break;
            case (int)BattlePhase.Attack: SetAttackPhaseActive(true); break;
            case (int)BattlePhase.Block: break;
            case (int)BattlePhase.Hurt: SetHurtPhaseActive(true); break;
        }
    }

    void SetGameObjectsActive(bool active, int battlePhase)
    {
        List<GameObject> gameObjectsList = new List<GameObject>();

        switch (battlePhase)
        {
            case (int)BattlePhase.Menu: return;
            case (int)BattlePhase.Attack: gameObjectsList = AttackContent.ToList(); break;
            case (int)BattlePhase.Block: return;
            case (int)BattlePhase.Hurt: gameObjectsList = HurtContent.ToList(); break;
        }

        foreach(GameObject GO in gameObjectsList)
        {
            GO.SetActive(active);
        }
    }

    public void SetMenuPhaseActive(bool active)
    {
        if (active)
        {
            cinemachine.GetComponent<CinemachineConfiner2D>().BoundingShape2D = null;
            player2D.SetCanMove(false);
            BattleMenu.Instance.OpenOptions();
            SetCameraTarget(battleMenuTarget);
            TransitionManager.Instance.ShowBattleMenu();
            remainingEnemies = currentLevel.GenerateEnemies(3,5).ToList();
        }
        else
        {
            SetCameraTarget(null);
            BattleMenu.Instance.CloseOptions();
            TransitionManager.Instance.HideBattleMenu();
        }
    }

    public void SetAttackPhaseActive(bool active)
    {
        player2D.SetCanMove(active);
        if (!active)
        {
            //cinemachine.GetComponent<CinemachineConfiner2D>().BoundingShape2D = null;
        }
        else
        {
            attackPhaseTimer = attackPhaseTime;
            cinemachine.GetComponent<CinemachineConfiner2D>().BoundingShape2D = currentLevel.levelBounds;
            SetCameraTarget(player2D.transform);
        }
    }

    public void SetHurtPhaseActive(bool active)
    {
        player2D.SetCanMove(false);
        if (active)
        {
            SetCameraTarget(battleMenuTarget);
            spawnTimer = timeToSpawn;
        }
        else
        {
            isBlocking = false;
        }
    }

    public void StartDealDamageToMainEnemy()
    {
        attackingMainEnemy = true;
        player2D.SetCanMove(false);
    }

    public void AddItemToInventory(ItemInfo item, int amount)
    {
        if (itemsInInventory.Keys.ToList().Contains(item.itemName))
        {
            itemsInInventory[item.itemName].amount += amount;
        }
        else
        {
            itemsInInventory.Add(item.itemName, new ItemInventory(item, amount));
        }
    }

    public bool UseItem(string itemName)
    {
        bool itemUsed = false;

        if(itemName == "Comida para gatos")
        {
            if(playerHP < playerMaxHP)
            {
                AddPlayerHP(50);
                itemUsed = true;
            }
        }
        else if(itemName == "Churu")
        {
            if(playerEnergy < playerMaxEnergy)
            {
                AddPlayerEnergy(50);
                itemUsed = true;
            }
        }

        if (itemUsed)
        {
            itemsInInventory[itemName].amount--;
            if(itemsInInventory[itemName].amount <= 0) itemsInInventory.Remove(itemName);
        }

        return itemUsed;
    }

    public void AddPlayerHP(int amount)
    {
        playerHP = Math.Clamp(playerHP+amount, 0, playerMaxHP);

        if(amount > 0)
        {
            if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(healSound, transform.position);

            NewCombatText(""+amount, Color.green, player2D.transform.position+1f*new Vector3(0.5f,1,0), 6f*new Vector3(0.5f,1,0), 0.4f, 0.6f);
        }
        else
        {
            NewCombatText(""+amount, Color.red, player2D.transform.position+2f*new Vector3(0.5f,1,0), 2f*new Vector3(0.5f,1,0), 0.1f, 0.4f, true);
        }
    }

    public void AddPlayerEnergy(int amount)
    {
        playerEnergy = Math.Clamp(playerEnergy+amount, 0, playerMaxEnergy);

        if(amount > 0)
        {
            if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(recoverSound, transform.position);

            NewCombatText(""+amount, Color.cyan, player2D.transform.position+1f*new Vector3(0.5f,1,0), 6f*new Vector3(0.5f,1,0), 0.4f, 0.6f);
        }
    }

    public void NewCombatText(string text, Color color, Vector3 startPos, Vector2 velocity, float gravity = 1f, float lifeTime = 1f, bool showBG = false)
    {
        GameObject combatText = Instantiate(combatTextGO);
        combatText.GetComponent<CombatText>().SetInitialInfo(text, color, startPos, velocity, gravity, lifeTime, showBG);
    }
}
