using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    private bool isFacingRight = true; //Referar till åt vilket håll playern står mot.
    private Rigidbody2D rb; // Ref till v�r rigidbody2D

    [SerializeField] float speed = 6f; //Refererar till vår players gångshastighet.

    //Referenser till alla kontroller som krävs för att röra på oss.
    KeyCode left = KeyCode.A;
    KeyCode right = KeyCode.D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //Refererar till Rigidbody 2D komponenten som finns på vår player.
    }

    private void Update()
    {
        float moveDirection = Input.GetAxis("Horizontal");  // Kolla om vi r�r oss horisontellt
        Move(moveDirection); // Flytta spelaren
        if (moveDirection > 0 && !isFacingRight) // Flippa spelaren s� den tittar i den riktningen som den r�r sig i
        {
            Flip();
        }
        else if (moveDirection < 0 && isFacingRight) // Flippa spelaren s� den tittar i den riktningen som den r�r sig i
        {
            Flip();
        }


        if (Input.GetKey(left)) //Låter spelaren gå åt vänster
        {
            transform.position += new Vector3(-1, 0, 0) * speed * Time.deltaTime;
        }
        if (Input.GetKey(right)) //Låter spelaren gå åt höger
        {
            transform.position += new Vector3(1, 0, 0) * speed * Time.deltaTime;
        }
    }

    private void Move(float direction)
    {
        Vector2 movement = new Vector2(direction * speed, rb.linearVelocity.y); // r�kna ut hur vi r�r oss i relation till spelarens velocity
        rb.linearVelocity = movement;
        float absoluteSpeed = Mathf.Abs(direction * speed);
    }

    private void Flip() // Flippa player spriten horisontellt
    {
        isFacingRight = !isFacingRight;
        transform.Rotate(0f, 180f, 0f);
    }

}
