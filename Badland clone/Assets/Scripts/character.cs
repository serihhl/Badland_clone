using NUnit.Framework;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;
[SelectionBase]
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
    Rigidbody2D rb;
    Multiply mlp;
    GameManager gm;
    CameraController camera;
    Teleport tp;
    Bomb bomb;
    Vector3 originalScale;
    Vector3 originalGravity;
    Vector3 originalSpeed;
    public Animator animator;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mlp = FindAnyObjectByType<Multiply>();
        camera = FindAnyObjectByType<CameraController>();
        tp = FindAnyObjectByType<Teleport>();
        bomb = FindAnyObjectByType<Bomb>();
        animator = GetComponentInChildren<Animator>();

    }

    private void Awake() {

        originalScale = transform.localScale;
        originalGravity = Physics2D.gravity;
        gm = GameManager.instance;

    }

    void Update()
    {
        if (Keyboard.current.altKey.wasPressedThisFrame)
        {
            print("anim");
            animator.Play("lasered character");
        }
    }

    public void flyingForward()
    {
        //rb.AddForce(direction.normalized * speed);          <- to fix bomb direction?
        rb.linearVelocity = direction.normalized * speed;
    }

    public void SizeSpeedValuesChanged() {

        transform.localScale = originalScale * (1 + gm.characterSize * 0.1f);
        Physics2D.gravity = originalGravity * (1 + gm.characterSize * 0.15f);
        direction = direction.normalized * (1 + gm.characterSpeed * 0.2f);

    }

    void FixedUpdate()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            flyingForward();
            AudioFW.Play("moving sound");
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

    }
    void OnCollisionEnter2D(Collision2D collision) {
        spinTimer = 0;
        AudioFW.Play("Object hit");
        if (collision.gameObject.CompareTag("Laser"))
        {
            animator.Play("lasered character");
            AudioFW.Play("lazer");
            Invoke("Death", DeathTimer);
        }
        if (collision.gameObject.CompareTag("Damaging")) {
            animator.Play("exploding character");
            AudioFW.Play("Stab death");
            Invoke("Death", DeathTimer);

        } else if (collision.gameObject.CompareTag("Spikeball")) {

            rb.bodyType = RigidbodyType2D.Kinematic;
            gameObject.transform.SetParent(collision.gameObject.transform);
            animator.Play("exploding character");
            AudioFW.Play("spikeball death");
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
}
