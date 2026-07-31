using UnityEngine;

public class Enemy2DBehavior : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.5f;

    void Update()
    {
        Movement();
        if(transform.position.x < -8 || (GameManager.Instance != null && GameManager.Instance.gameOver)) Destroy(gameObject);
    }

    void Movement()
    {
        transform.position += new Vector3(-moveSpeed*60f*Time.deltaTime,0,0); 
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.DealDamage(20);
        }
    }
}