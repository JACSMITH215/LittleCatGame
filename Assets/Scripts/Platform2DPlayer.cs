using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Platform2DPlayer : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private Animator anim;
    [SerializeField] private Vector2 initialPosition;

    private Vector2 input;

    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float moveAcc = 24f;
    [SerializeField] private float jumpSpeed = 8f;
    [SerializeField] private float gravity = 1f;
    [SerializeField] private float fallGravityMult = 3f;
    [SerializeField] private float maxFallSpeed = 30f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask startGroundLayer;
    private bool isGrounded;

    [SerializeField] private AudioClip JumpSound;

    [SerializeField] private bool canMove;
    private bool isMainAttacking;
    private bool isReturningToStart;
    private bool isFleeing;

    [SerializeField] GameObject catAttackGO;
    [SerializeField] private AudioClip attackSound;
    private float attackTimer;
    private float attackTime = 0.33f;
    [SerializeField] GameObject mainAttackGO;
    private bool mainAttackFlip;
    private Vector3 attackPosition;
    private float moveToAttackRate = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (GameManager.Instance.onBattle)
        {
            CheckPlayerLocation();
            if(!isMainAttacking) GeneralMovement();
            else
            {
                Vector3 ToAttackPosition = attackPosition-transform.position;
                ToAttackPosition.z = 0;
                if(ToAttackPosition.magnitude > 0) transform.position += Math.Clamp(moveToAttackRate*60f*Time.deltaTime, 0, ToAttackPosition.magnitude)*ToAttackPosition.normalized;
            }

            Visuals();
            UpdateTimers();
        }
    }

    public void ResetPlayer()
    {
        isReturningToStart = false;
        Flee(false);
        isMainAttacking = false;
        input = new Vector2(0,0);
        transform.rotation = Quaternion.Euler(0,0,0);
        transform.position = new Vector3(initialPosition.x, initialPosition.y, transform.position.z);
        canMove = false;
    }

    void UpdateTimers()
    {
        if(attackTimer > 0) attackTimer -= Time.deltaTime;
    }

    void CheckPlayerLocation()
    {
        LayerMask groundLayerMask = startGroundLayer;
        if(!isReturningToStart && !isFleeing) groundLayerMask = groundLayer+startGroundLayer;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
    }

    void GeneralMovement()
    {
        if(!isReturningToStart && !isFleeing && canMove && !GameManager.Instance.GetHurtStun() && !DialogueSystem.Instance.MsgCurrentlyShowing()) ManageInputs();
        else input = new Vector2(0,0);

        Vector2 moveVector = rb.linearVelocity;  

        // Apply horizontal movement

        if(!isReturningToStart && !isFleeing){
            moveVector.x = Math.Clamp(moveVector.x+Math.Sign(input.x)*moveAcc*Time.deltaTime, -moveSpeed, moveSpeed);

            if(input.x == 0)
            {
                if(moveVector.x > 0) moveVector.x = Math.Clamp(moveVector.x-moveAcc*Time.deltaTime, 0, moveSpeed);
                else if(moveVector.x < 0) moveVector.x = Math.Clamp(moveVector.x+moveAcc*Time.deltaTime, -moveSpeed, 0);
            }
        }
        else if(isReturningToStart)
        {
            if (isGrounded && rb.linearVelocity.y <= 0)
            {
                moveVector.x = 0;
                float distanceToInitialPosition = initialPosition.x-transform.position.x;

                if(distanceToInitialPosition != 0){
                    transform.position = new Vector3(
                        transform.position.x+Math.Clamp(moveSpeed*Time.deltaTime*Math.Sign(distanceToInitialPosition),-Math.Abs(distanceToInitialPosition),Math.Abs(distanceToInitialPosition)),
                        transform.position.y,
                        transform.position.z
                    );
                }
                else
                {
                    moveVector.x = 0;
                    isReturningToStart = false;
                    canMove = false;
                    GameManager.Instance.SetCurrentBattlePhase(GameManager.BattlePhase.Hurt);
                    rb.excludeLayers = 0;
                }
            }
        }

        // Apply gravity

        float gravityAdjustment = -((moveVector.y < 0)?fallGravityMult:1f)*gravity*60f*Time.deltaTime;

        moveVector.y = Math.Clamp(rb.linearVelocity.y + gravityAdjustment, -maxFallSpeed, 1000);

        rb.linearVelocity = moveVector;
    }

    void ManageInputs()
    {
        input = UserInput.Instance.MoveInput;

        if(rb != null)
        {
            ManageJump();
            ManageAttack();
        }
    }

    public void ManageJump()
    {
        if (UserInput.Instance.JumpJustPressed)
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
                if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(JumpSound, transform.position);
                Debug.Log("Jump");
            }
        }
        if (UserInput.Instance.JumpReleased)
        {
            if(rb.linearVelocity.y>0.01f){
                rb.linearVelocity = new Vector2(rb.linearVelocity.x,rb.linearVelocity.y*0.5f);
            }
        }
    }

    void ManageAttack()
    {
        if (UserInput.Instance.AttackInput)
        {
            if(attackTimer <= 0)
            {
                if (GameManager.Instance.SpendEnergy(5))
                {
                    attackTimer = attackTime;
                    Invoke(nameof(Attack), 0.15f);
                    Debug.Log("Attack");
                }
            }
        }
    }

    public void Attack()
    {
        if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(attackSound, transform.position);
        bool flip = transform.rotation.eulerAngles.y != 0;
        GameObject catAttack = Instantiate(catAttackGO, transform.localPosition+new Vector3(1.5f*(flip?-1f:1f),0.5f,0), Quaternion.identity, transform);
        catAttack.GetComponent<CatAttack>().SetInitialInfo(10, flip);
        Destroy(catAttack, 0.333f);
    }

    public void MainAttack(Vector3 attackPosition)
    {
        isMainAttacking = true;
        rb.linearVelocity = new Vector2(0,0);
        this.attackPosition = attackPosition;

        GameObject mainAttack = Instantiate(mainAttackGO, transform.localPosition+new Vector3(0,1f,0), Quaternion.identity, transform.parent);
        mainAttack.GetComponent<MainAttack>().SetInitialInfo(10, mainAttackFlip);
        Destroy(mainAttack, 0.35f);

        mainAttackFlip = !mainAttackFlip;
    }

    void Visuals()
    {
        if(isGrounded){
            if(rb.linearVelocity.x > 0)
            {
                transform.rotation = Quaternion.Euler(0,0,0);
            }
            else if(rb.linearVelocity.x < 0)
            {
                transform.rotation = Quaternion.Euler(0,180,0);
            }
        }
        else
        {
            if(input.x > 0)
            {
                transform.rotation = Quaternion.Euler(0,0,0);
            }
            else if(input.x < 0)
            {
                transform.rotation = Quaternion.Euler(0,180,0);
            }
        }

        if(isReturningToStart) transform.rotation = Quaternion.Euler(0,0,0);

        // Set animator values
        if (isMainAttacking)
        {
            anim.Play("Battle_MainAttack");
        }
        else if (GameManager.Instance.GetHurtStun())
        {
            anim.Play("Battle_Hurt");
        }else if (attackTimer > 0)
        {
            anim.Play("Battle_Attack");
        }
        else if (!isGrounded)
        {
            if(rb.linearVelocity.y > 0) anim.Play("Battle_Jump");
            else anim.Play("Battle_Fall");
        }
        else {
            if(rb.linearVelocity.x != 0)
            {
                if(Math.Sign(input.x) != Math.Sign(rb.linearVelocity.x) && !isFleeing)anim.Play("Battle_Slide");
                else anim.Play("Battle_Run");
            }
            else anim.Play("Battle_Idle");
        }
    }

    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }

    public void ReturnToStart()
    {
        if(isReturningToStart) return;

        isMainAttacking = false;

        isReturningToStart = true;
        canMove = false;

        float initialHeight = 3;

        float upTime = (float)Math.Sqrt(2*initialHeight/(gravity*60f));
        float downTime = (((transform.position.y-initialPosition.y)+initialHeight)/maxFallSpeed)+(maxFallSpeed/(2f*gravity*60f*fallGravityMult));
        Vector2 returnVelocity = new Vector2(0,0);

        returnVelocity.y = gravity*60f*upTime;
        returnVelocity.x = (initialPosition.x-transform.position.x)/(upTime+downTime);

        rb.linearVelocity = returnVelocity;

        rb.excludeLayers = groundLayer;
    }

    public bool GetIsReturningToStart()
    {
        return isReturningToStart;
    }

    public void Flee(bool active)
    {
        if (active)
        {
            if(isFleeing) return;

            isFleeing = true;
            canMove = false;

            rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);

            rb.excludeLayers = groundLayer;
        }
        else
        {
            isFleeing = false;

            if(rb != null)
            {
                rb.linearVelocity = new Vector2(0,0);
                rb.excludeLayers = 0;
            }
        }
    }

    void OnDrawGizmos()
    {
        if(!Application.isPlaying) return;

        Gizmos.color = isGrounded?Color.green:Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}