using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RPG2DPlayer : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private Animator anim;
    private SpriteRenderer sr;

    private PlayerInput playerInput;
    private Vector2 input;

    [SerializeField] private float moveSpeed = 2.5f;
    private Vector2 moveDirection;
    int direction;
    enum PlayerDirection
    {
        Front, Back, Right, Left
    }

    // Battle Zone
    public BattleZone currentBattleZone;
    public bool activeBattle;

    private int playerState;
    enum PlayerStates
    {
        Standby, Attack, Defend
    }

    private float immuneTimer;
    private float immuneTime = 1f;

    private bool canMove;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = anim.gameObject.GetComponent<SpriteRenderer>();

        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        if (!GameManager.Instance.onBattle)
        {
            ManageInputs();
            ManageAnimations();
            Movement();
            ManageImmune();
            UpdateTimers();
        }
    }

    void UpdateTimers()
    {
        if(immuneTimer > 0) immuneTimer -= Time.deltaTime;
    }

    void ManageImmune()
    {
        if(immuneTimer > 0)
        {
            Color spriteColor = sr.color;
            spriteColor.a = (float)Math.Abs(Math.Sin(30f*immuneTimer));
            sr.color = spriteColor;
        }
        else
        {
            Color spriteColor = sr.color;
            spriteColor.a = 1f;
            sr.color = spriteColor;
        }
    }

    void ManageInputs()
    {
        if(canMove && !DialogueSystem.Instance.MsgCurrentlyShowing()) input = playerInput.actions["Move"].ReadValue<Vector2>();
        else input = Vector2.zero;
    }

    void Movement()
    {
        if (currentBattleZone == null)
        {
            moveDirection = input.normalized;
        }
        else
        {
            moveDirection = Vector2.zero;
        }

        rb.linearVelocity = moveSpeed*moveDirection;

        if(moveDirection.magnitude > 0)
        {
            if(moveDirection.y < 0) direction = 0;
            else if(moveDirection.y > 0) direction = 1;
            if(moveDirection.x > 0) direction = 2;
            else if(moveDirection.x < 0) direction = 3;
        }
    }
    
    void ManageAnimations()
    {
        anim.Play($"{(moveDirection.magnitude > 0?"Walk":"Idle")}_{(PlayerDirection)direction}");
    }

    public void SetBattleZone(BattleZone battleZone)
    {
        currentBattleZone = battleZone;
        if(battleZone == null) BattleMenu.Instance.CloseOptions();
    }

    public void SetImmune()
    {
        immuneTimer = immuneTime;
    }

    public bool IsImmune()
    {
        return immuneTimer > 0;
    }

    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }
}