using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class InteractableItem : MonoBehaviour
{
    public AudioClip interactSound;
    public bool shouldDestroy = true;

    public virtual void OnPlayerContact(Collider2D player){}

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.CompareTag("Player")){
            OnPlayerContact(other);
            if(shouldDestroy) Destroy(this.gameObject);
        }
    }
}
