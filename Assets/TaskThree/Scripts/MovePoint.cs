using Unity.VisualScripting;
using UnityEngine;
using System;

public class MovePoint : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] private float speed = 5f;
    private float moveX = 1f;
    private float posY = 9.66f;

    void Update()
    {
        float currentPosY = posY;
        rb.linearVelocity = new Vector2(moveX * speed, currentPosY);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Finish"))
        {
            moveX = -moveX;
        }
    }
}
