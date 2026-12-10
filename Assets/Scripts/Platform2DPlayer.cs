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
    private bool isReturningToStart;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (GameManager.Instance.onBattle)
        {
            CheckPlayerLocation();
            GeneralMovement();

            Visuals();
        }
    }

    void CheckPlayerLocation()
    {
        LayerMask groundLayerMask = startGroundLayer;
        if(!isReturningToStart) groundLayerMask = groundLayer+startGroundLayer;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
    }

    void GeneralMovement()
    {
        if(!isReturningToStart && canMove && !GameManager.Instance.GetHurtStun()) ManageInputs();
        else input = new Vector2(0,0);

        Vector2 moveVector = rb.linearVelocity;  

        // Apply horizontal movement

        if(!isReturningToStart){
            moveVector.x = Math.Clamp(moveVector.x+Math.Sign(input.x)*moveAcc*Time.deltaTime, -moveSpeed, moveSpeed);

            if(input.x == 0)
            {
                if(moveVector.x > 0) moveVector.x = Math.Clamp(moveVector.x-moveAcc*Time.deltaTime, 0, moveSpeed);
                else if(moveVector.x < 0) moveVector.x = Math.Clamp(moveVector.x+moveAcc*Time.deltaTime, -moveSpeed, 0);
            }
        }
        else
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

    public void MainAttack()
    {
        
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

        if (GameManager.Instance.GetHurtStun())
        {
            anim.Play("Battle_Hurt");
        }
        else if (!isGrounded)
        {
            if(rb.linearVelocity.y > 0) anim.Play("Battle_Jump");
            else anim.Play("Battle_Fall");
        }
        else {
            if(rb.linearVelocity.x != 0)
            {
                if(Math.Sign(input.x) != Math.Sign(rb.linearVelocity.x))anim.Play("Battle_Slide");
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

    void OnDrawGizmos()
    {
        if(!Application.isPlaying) return;

        Gizmos.color = isGrounded?Color.green:Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}