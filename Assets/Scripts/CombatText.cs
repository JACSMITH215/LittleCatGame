using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CombatText : MonoBehaviour
{
    [SerializeField] private TextMeshPro combatText;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private float xAcc = 6;
    private float gravity = 1f;

    public void SetInitialInfo(string text, Color color, Vector3 startPos, Vector2 velocity, float gravity = 1f, float lifeTime = 1f, bool showBG = false)
    {
        combatText.text = text;
        combatText.color = color;

        transform.position = startPos;
        rb.linearVelocity = velocity;

        this.gravity = gravity;

        sr.gameObject.SetActive(showBG);

        Destroy(this.gameObject, lifeTime);
    }

    void Update()
    {
        Vector2 moveVector = rb.linearVelocity;  

        if(gravity != 0) moveVector.y = Math.Clamp(rb.linearVelocity.y - gravity*60f*Time.deltaTime, -3, 100);

        if(moveVector.x > 0) moveVector.x = Math.Clamp(moveVector.x-xAcc*Time.deltaTime, 0, 1000);
        else if(moveVector.x < 0) moveVector.x = Math.Clamp(moveVector.x+xAcc*Time.deltaTime, -1000, 0);

        rb.linearVelocity = moveVector;
    }
}