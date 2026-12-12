using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private Rigidbody2D rb;
    private CapsuleCollider2D cc;
    private Animator anim;

    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float followMoveSpeed = 2.5f;
    [SerializeField] private float distanceToFollow = 5f;
    [SerializeField] private float distanceFromCenterToRetreat = 10f;
    [SerializeField] private float minAutoMoveTime = 2f;
    [SerializeField] private float maxAutoMoveTime = 4f;
    private Vector2 moveDirection;
    private float moveTimer;

    // Battle Zone
    [SerializeField] private BattleZone battleZone;

    private bool targetInRange;
    private bool inZone = true;

    [SerializeField] private PlatformLevel level;

    public int enemyState;
    enum EnemyStates
    {
        Patrol, Follow, Retreat
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cc = GetComponent<CapsuleCollider2D>();
        
        if(transform.parent != null){
            if(transform.parent.TryGetComponent(out BattleZone zone)){
                battleZone = zone;
                zone.enemies.Add(this);
            }
        }
    }

    void Update()
    {
        //ManageAnimations();
        Movement();
    }

    void Movement()
    {
        targetInRange = (GameManager.Instance.player.transform.position-transform.position).magnitude < distanceToFollow;

        if(enemyState == (int)EnemyStates.Patrol)
        {
            if(targetInRange) enemyState = (int)EnemyStates.Follow;
            if(moveTimer <= 0)
            {
                ChangeFreeMoveDirection();
            }
            if(moveTimer > 0) moveTimer -= Time.deltaTime;
        }
        else if (enemyState == (int)EnemyStates.Follow)
        {
            moveDirection = GameManager.Instance.player.transform.position-transform.position;
            if(!targetInRange || (transform.position-battleZone.transform.position).magnitude >= distanceFromCenterToRetreat)
            {
                if(inZone) enemyState = (int)EnemyStates.Patrol;
                else enemyState = (int)EnemyStates.Retreat;
            }
            moveDirection = moveDirection.normalized;
            moveTimer = 0f;
        }
        else if(enemyState == (int)EnemyStates.Retreat)
        {
            moveDirection = battleZone.transform.position-transform.position;
            moveDirection = moveDirection.normalized;
            moveTimer = 0f;
        }

        rb.linearVelocity = (enemyState == (int)EnemyStates.Follow?followMoveSpeed:moveSpeed)*moveDirection;
    }

    void ChangeFreeMoveDirection()
    {
        moveDirection = Quaternion.Euler(0f,0f,Random.Range(0f,360f)) * new Vector2(1,0);
        moveTimer = Random.Range(minAutoMoveTime,maxAutoMoveTime);
    }
    
    void ManageAnimations()
    {
        anim.SetFloat("moveSpeed", moveDirection.magnitude);
    }

    public void SetBattle(bool active)
    {
        cc.isTrigger = active;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == battleZone.gameObject)
        {
            inZone = true;
            if(enemyState == (int)EnemyStates.Retreat) enemyState = (int)EnemyStates.Patrol;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject == battleZone.gameObject)
        {
            inZone = false;
            if (enemyState != (int)EnemyStates.Follow)
            {
                enemyState = (int)EnemyStates.Retreat;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out RPG2DPlayer player))
        {
            if (!GameManager.Instance.onBattle && !player.IsImmune())
            {
                if(player.currentBattleZone == null)
                {
                    player.SetBattleZone(battleZone);
                }
                GameManager.Instance.SetWorldEnemy(this);
                GameManager.Instance.EnterBattle();
            }
        }
    }

    public PlatformLevel GetLevel()
    {
        return level;
    }

    void OnDrawGizmos()
    {
        if(!Application.isPlaying) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceToFollow);
    }
}