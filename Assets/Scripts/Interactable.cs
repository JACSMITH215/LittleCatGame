using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [Multiline]
    public string Msg;

    public virtual bool Interact()
    {
        return false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(other.TryGetComponent(out PlayerInteract player)){
                player.SetInteractable(this);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(other.TryGetComponent(out PlayerInteract player)){
                player.SetInteractable(null);
            }
        }
    }
}
