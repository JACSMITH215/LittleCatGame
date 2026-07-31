using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Platform2DPlayer : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private Animator anim;

    private PlayerInput playerInput;

    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpSpeed = 8f;
    [SerializeField] private float gravity = 1f;
    [SerializeField] private float fallGravityMult = 3f;
    [SerializeField] private float maxFallSpeed = 30f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    [SerializeField] private AudioClip JumpSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        playerInput = GetComponent<PlayerInput>();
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
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void GeneralMovement()
    {
        Vector2 moveVector = rb.linearVelocity;   

        // Apply gravity

        float gravityAdjustment = -((moveVector.y < 0)?fallGravityMult:1f)*gravity*60f*Time.deltaTime;

        moveVector.y = Math.Clamp(rb.linearVelocity.y + gravityAdjustment, -maxFallSpeed, 1000);

        rb.linearVelocity = moveVector;
    }

    public void Jump(InputAction.CallbackContext callbackContext)
    {
        if (GameManager.Instance.onBattle)
        {
            if (callbackContext.performed)
            {
                if (isGrounded)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
                    if(AudioManager.Instance != null) AudioManager.Instance.PlaySoundFXClip(JumpSound, transform.position);
                    Debug.Log("Jump");
                }
            }
            if (callbackContext.canceled)
            {
                // Stop the jump when the button is released

                if(rb.linearVelocity.y > 0 && !isGrounded) rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y*0.25f);
            }
        }
    }

    void Visuals()
        {
            if(rb.linearVelocity.x > 0)
            {
                transform.rotation = Quaternion.Euler(0,0,0);
            }
            else if(rb.linearVelocity.x < 0)
            {
                transform.rotation = Quaternion.Euler(0,180,0);
            }

            // Set animator values

            if(!isGrounded) anim.Play("Battle_Jump");
            else anim.Play("Battle_Walk");
        }
}