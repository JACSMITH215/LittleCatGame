using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private Rigidbody2D rb;
    private CapsuleCollider2D cc;
    private Animator anim;

    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float distanceToFollow = 5f;
    public Vector2 moveDirection;
    private float moveTimer;

    // Battle Zone
    public BattleZone battleZone;
    public Vector2 battlePosition;

    public bool onBattle;

    public int enemyState;
    enum EnemyStates
    {
        Patrol, Follow, Retreat
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cc = GetComponent<CapsuleCollider2D>();
        //anim = transform.GetChild(0).GetComponent<Animator>();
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
        if (!onBattle)
        {
            if(enemyState == (int)EnemyStates.Patrol)
            {
                if((GameManager.Instance.player.transform.position-transform.position).magnitude < distanceToFollow) enemyState = (int)EnemyStates.Follow;
                if(moveTimer <= 0)
                {
                    moveDirection = Quaternion.Euler(0f,0f,Random.Range(0f,360f)) * new Vector2(1,0);
                    moveTimer = Random.Range(1f,3f);
                }
                if(moveTimer > 0) moveTimer -= Time.deltaTime;
            }
            else if (enemyState == (int)EnemyStates.Follow)
            {
                moveDirection = GameManager.Instance.player.transform.position-transform.position;
                if(moveDirection.magnitude > distanceToFollow) enemyState = (int)EnemyStates.Patrol;
                moveDirection = moveDirection.normalized;
                moveTimer = 0f;
            }
            else if(enemyState == (int)EnemyStates.Retreat)
            {
                moveDirection = battleZone.transform.position-transform.position;
                moveDirection = moveDirection.normalized;
                moveTimer = 1f;
            }
        }
        else
        {
            moveDirection = battlePosition - (Vector2)transform.position;

            if(moveDirection.magnitude < 2f*moveSpeed*Time.deltaTime){
                moveDirection = new Vector2(0,0);
                transform.position = new Vector3(
                    battlePosition.x,
                    battlePosition.y,
                    transform.position.z
                );
                //anim.GetComponent<SpriteRenderer>().flipX = true;
            }
            else moveDirection = moveDirection.normalized;

            moveDirection *= 2;
        }

        rb.linearVelocity = moveSpeed*moveDirection;

        //if(moveDirection.x > 0) anim.GetComponent<SpriteRenderer>().flipX = false;
        //if(moveDirection.x < 0) anim.GetComponent<SpriteRenderer>().flipX = true;
    }
    
    void ManageAnimations()
    {
        anim.SetFloat("moveSpeed", moveDirection.magnitude);
    }

    public void SetBattle(bool active, Vector2 newBattlePosition)
    {
        cc.isTrigger = active;
        onBattle = active;
        if(active) battlePosition = newBattlePosition;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == battleZone.gameObject)
        {
            if(enemyState == (int)EnemyStates.Retreat) enemyState = (int)EnemyStates.Patrol;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject == battleZone.gameObject)
        {
            if(enemyState != (int)EnemyStates.Retreat) enemyState = (int)EnemyStates.Retreat;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out RPG2DPlayer player))
        {
            if (!GameManager.Instance.onBattle)
            {
                if(player.currentBattleZone == null)
                {
                    player.SetBattleZone(battleZone);
                }
                GameManager.Instance.SetOnBattle(true);
            }
        }
    }

    void OnDrawGizmos()
    {
        if(!Application.isPlaying) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceToFollow);
    }
}