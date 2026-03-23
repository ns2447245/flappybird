using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody2D rb;
    public bool isAlive = true;
    public AudioClip jumpSound;
    public AudioClip hitSound;
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!isAlive) return;

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        float angle = Mathf.Clamp(rb.velocity.y * 10f, -90f, 30f);
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Jump()
    {
        rb.velocity = Vector2.up * jumpForce;
        if (jumpSound != null)
        audioSource.PlayOneShot(jumpSound);
    }

    public void Die()
    {
        isAlive = false;
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0f;
        rb.isKinematic = true;
        if(hitSound != null)
         audioSource.PlayOneShot(hitSound);
        GameManager.instance.GameOver();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
        Debug.Log("Game Over!");
    }
}