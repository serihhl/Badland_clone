using NUnit.Framework;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    public float freeSpinTime = 2f;
    public float speed = 5f;
    public Vector2 direction = Vector2.up;
    public float angularVelocity = 1f;
    public float angularDampingFactor = 1f;
    float spinTimer = 0f;
    public float autoSteerFactor;
    public float DeathTimer = 0f;
    [SerializeField] float pullForce = 15f;
    float ogGravityScale;
    Rigidbody2D rb;
    Multiply mlp;
    GameManager gm;
    CameraController camera;
    Teleport tp;
    Bomb bomb;
    PickUpItems pui;
    Vector3 originalScale;
    Vector3 originalGravity;
    Vector3 originalSpeed;
    public Animator animator;


    void Start()
    {
        originalScale = transform.localScale;
        originalGravity = Physics2D.gravity;
        rb = GetComponent<Rigidbody2D>();
        gm = GameManager.instance;
        mlp = FindAnyObjectByType<Multiply>();
        camera = FindAnyObjectByType<CameraController>();
        tp = FindAnyObjectByType<Teleport>();
        bomb = FindAnyObjectByType<Bomb>();
        animator = GetComponent<Animator>();
        pui = FindAnyObjectByType<PickUpItems>();

    }
    public void flyingForward()
    {
        //rb.AddForce(direction.normalized * speed);          <- to fix bomb direction?
        rb.linearVelocity = direction * speed;
    }

    public void SizeSpeedValuesChanged() {

        transform.localScale = originalScale * (1 + gm.characterSize * 0.1f);
        Physics2D.gravity = originalGravity * (1 + gm.characterSize * 0.15f);
        direction = direction * (1 + gm.characterSpeed * 0.2f);

    }

    void FixedUpdate()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            flyingForward();
        }
        if (rb.bodyType == RigidbodyType2D.Kinematic) {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;
        }
        spinTimer += Time.deltaTime;
        rb.angularDamping = spinTimer * angularDampingFactor;
        float t = Mathf.Min(spinTimer - freeSpinTime);
        var rot = Quaternion.RotateTowards(transform.rotation, Quaternion.identity, t * autoSteerFactor * Time.deltaTime);
        if (rb.bodyType != RigidbodyType2D.Kinematic)
            rb.SetRotation(rot);

        if (rb == null) return;
        Vector2 direction = ((Vector2)transform.position - rb.position).normalized;
        rb.AddForce(direction * pullForce, ForceMode2D.Force);

    }
    void OnCollisionEnter2D(Collision2D collision) {
        spinTimer = 0;
        if (collision.gameObject.CompareTag("Damaging")) {
            animator.Play("lasered character");
            Death();

        } else if (collision.gameObject.CompareTag("Spikeball")) {

            rb.bodyType = RigidbodyType2D.Kinematic;
            gameObject.transform.SetParent(collision.gameObject.transform);

            Invoke("Death", DeathTimer);
        }
    }

    public void Death()
    {
        Destroy(gameObject);
        Debug.Log("died");
        gm.CharacterDied(this);
    }

    public void Teleported() {

        print("teleported out");
        var endRb = tp.GetComponent<Rigidbody2D>();
        var endPos = endRb.position;
        transform.position = new Vector3(endPos.x + 2, endPos.y, 0);
    }

    private void OnTriggerEnter2D(Collider2D other) {

        if (!other.CompareTag("PickupItem")) return;
        rb = other.attachedRigidbody;
        if (rb == null) return;

        ogGravityScale = rb.gravityScale;
        rb.gravityScale = 0;

    }
}
