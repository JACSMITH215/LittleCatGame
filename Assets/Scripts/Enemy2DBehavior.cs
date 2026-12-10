using UnityEngine;

public class Enemy2DBehavior : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private int damage = 20;
    private bool deployed;
    private bool didHit;
    [SerializeField] private SpriteRenderer sr;

    void Update()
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
        
    }

    void HurtPhaseMovement()
    {
        if(deployed) transform.position += new Vector3(-0.3f*60f*Time.deltaTime,0,0); 
    }

    public void Deploy()
    {
        deployed = true;
        transform.rotation = Quaternion.identity;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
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