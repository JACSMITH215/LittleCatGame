using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RPG2DPlayer : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private Animator anim;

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

    // Player UI
    [SerializeField] private BattleMenu battleMenu;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        if (!GameManager.Instance.onBattle)
        {
            ManageInputs();
            ManageAnimations();
            Movement();
        }
    }

    void ManageInputs()
    {
        input = playerInput.actions["Move"].ReadValue<Vector2>();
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
        if(battleZone == null) battleMenu.CloseOptions();
    }
}