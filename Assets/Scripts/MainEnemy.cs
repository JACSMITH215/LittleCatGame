using UnityEngine;

public class MainEnemy : MonoBehaviour
{
    public bool beingHit;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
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