using System;
using UnityEngine;

public class Enemy2DBehavior : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private int damage = 20;
    private float HP;
    [SerializeField] private float maxHP = 5;
    private bool deployed;
    private bool didHit;
    private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sr;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private BoxCollider2D collider;

    private bool movingRight;

    void Start()
    {
        HP = maxHP;
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Movement();
        if(transform.position.x < -12 || (GameManager.Instance != null && GameManager.Instance.gameOver)) Destroy(gameObject);
    }

    void Movement()
    {
        switch (GameManager.Instance.currentBattlePhase)
        {
            case (int)GameManager.BattlePhase.Attack: BattleMovement(); break;
            case (int)GameManager.BattlePhase.Hurt: HurtPhaseMovement(); break;
            default: break;
        }
    }

    public virtual void BattleMovement()
    {
        rb.linearVelocity = new Vector2((movingRight?1:-1)*moveSpeed, rb.linearVelocity.y);

        RaycastHit2D groundInfo = Physics2D.Raycast(groundCheck.position, Vector2.down, 1f, groundLayer);
        bool isInFrontOfWall = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if(groundInfo.collider == false || isInFrontOfWall) movingRight = !movingRight;

        Visuals();
    }

    void HurtPhaseMovement()
    {
        if(deployed) transform.position += new Vector3(-0.3f*60f*Time.deltaTime,0,0);
        rb.linearVelocity = Vector2.zero;
    }

    public void Deploy()
    {
        deployed = true;
        collider.isTrigger = true;
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
    }

    void Visuals()
    {
        if(movingRight)
        {
            transform.rotation = Quaternion.Euler(0,180,0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0,0,0);
        }
    }

    public void DealDamage(int amount)
    {
        if(HP > 0)
        {
            HP = Math.Clamp(HP-amount, 0, maxHP);
            if(HP <= 0) Defeat();
        }
    }

    void Defeat()
    {
        GameManager.Instance.RemoveMinionFromList(this);
        Destroy(this.gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") && collision.gameObject.TryGetComponent(out Platform2DPlayer player))
        {
            if(!deployed) GameManager.Instance.DealDamage(damage);
            else if (!didHit)
            {
                GameManager.Instance.DealDamage(damage);
                didHit = true;
            }
        }
    }

    public Sprite GetSprite()
    {
        if(sr == null) return null;
        return sr.sprite;
    }
}