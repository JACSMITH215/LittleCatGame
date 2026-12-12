using UnityEngine;

public class MainEnemy : MonoBehaviour
{
    public bool beingHit;
    public int maxHP = 100;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        Visuals();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player") && collision.gameObject.TryGetComponent(out Platform2DPlayer player))
        {
            if(!beingHit)
            {
                beingHit = true;
                GameManager.Instance.StartDealDamageToMainEnemy();
            }
        }
    }

    void Visuals()
    {
        // Set animator values
        if (beingHit)
        {
            anim.Play("Battle_Hurt");
        }
        else{
            anim.Play("Battle_Idle");
        }
    }
}