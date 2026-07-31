using UnityEngine;


public class FollowPlayerTarget : MonoBehaviour
{
    [SerializeField] private Transform target;

    void FixedUpdate()
    {
        transform.position = target.position;
    }
}