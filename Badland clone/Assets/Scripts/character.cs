using NUnit.Framework;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;
[SelectionBase]
public class Character : MonoBehaviour
{
    [SerializeField] bool stunned = false;
    public float stunTimer = 3f;
    public float accelerationFactor = 5f;
    public float newMass = 0.4f;
    public float newGrav = 0.2f;
    public float freeSpinTime = 2f;
    public float acceleration = 5f;
    public float maxSpeed = 10f;
    public float maxSpeedForReal = 20f;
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
    public float originalMass;
    public float originalGrav;
    public Animator animator;


    void Start()
    {
        mlp = FindAnyObjectByType<Multiply>();
        camera = FindAnyObjectByType<CameraController>();
        tp = FindAnyObjectByType<Teleport>();
        bomb = FindAnyObjectByType<Bomb>();
        animator = GetComponentInChildren<Animator>();

    }

    private void Awake() {

        gm = GameManager.instance;
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
        originalMass = rb.mass;
        originalGrav = rb.gravityScale;

    }

    void Update()
    {
        if (Keyboard.current.altKey.wasPressedThisFrame)
        {
            print("anim");
            animator.Play("lasered character");
        }
    }

    public void SizeSpeedValuesChanged() {

        transform.localScale = originalScale * (1 + gm.characterSize * 0.1f);
        rb.mass = originalMass * (1 + gm.characterSize * newMass);
        rb.gravityScale = originalGrav * (1 + gm.characterSize * newGrav);

    }

    void FixedUpdate()
    {
        var newVelocity = rb.linearVelocity;
        var finalAcceleration = acceleration * (1 + gm.characterSpeed * accelerationFactor);

        if (Keyboard.current.spaceKey.isPressed)
        {
            //flyingForward();
            newVelocity += finalAcceleration * Time.deltaTime * direction.normalized;
            // TODO: clamp!
            AudioFW.Play("moving sound");
            if (newVelocity.magnitude > maxSpeed)
                newVelocity = newVelocity.normalized * maxSpeed;
        } else {
            if (newVelocity.magnitude > maxSpeedForReal)
                newVelocity = newVelocity.normalized * maxSpeedForReal;
        }

        if (rb.bodyType == RigidbodyType2D.Kinematic) {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;
        } else {
            rb.linearVelocity = newVelocity;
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
        
        if (stunned != true) {
            if (collision.gameObject.CompareTag("Laser")) {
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
    }

    public void Death()
    {
        Destroy(gameObject);
        Debug.Log("died");
        gm.CharacterDied(this);
    }

    public void Stunned() {
        stunned = true;
        Invoke("unStunned", stunTimer);
    }

    public void unStunned() {
        stunned = false;
    }

    //public void Teleported() {

    //    print("teleported out");
    //    var endRb = tp.GetComponent<Rigidbody2D>();
    //    var endPos = endRb.position;
    //    transform.position = new Vector3(endPos.x + 2, endPos.y, 0);
    //}
}
