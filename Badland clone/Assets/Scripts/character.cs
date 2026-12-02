using NUnit.Framework;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class character : MonoBehaviour
{
    public float freeSpinTime = 2f;
    public float speed = 5f;
    public Vector2 direction = Vector2.up;
    public float angularVelocity = 1f;
    public float angularDampingFactor = 1f;
    float spinTimer = 0f;
    public float autoSteerFactor;
    public float DeathTimer = 0f;
    float multiplyAmount = 9f;
    float duplicateAmount = 1f;
    public GameObject characterPrefab;
    Rigidbody2D rb;
    Vector2 scale;
    Multiply mlp;
    GameManager gm;
   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gm = FindAnyObjectByType<GameManager>();
    }

    public void flyingForward()
    {
        rb.linearVelocity = direction * speed;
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
        
    }
    void OnCollisionEnter2D(Collision2D collision) {
        spinTimer = 0;
        if (collision.gameObject.CompareTag("Damaging")) {
            Destroy(gameObject);

        } else if (collision.gameObject.CompareTag("Spikeball")) {

            rb.bodyType = RigidbodyType2D.Kinematic;
            gameObject.transform.SetParent(collision.gameObject.transform);

            Invoke("death", DeathTimer);
            
        }
    }

    void death() {

        Destroy(gameObject);

    }

    public void PickUpActivated(PickUpItemType pickup) {

        if (pickup == PickUpItemType.BiggerChar) {
            transform.localScale = new Vector2(transform.localScale.x * 1.25f, transform.localScale.y * 1.20f);
            Physics2D.gravity = new Vector2(Physics2D.gravity.x * 1.25f, Physics2D.gravity.y * 1.25f);
        }
        else if (pickup == PickUpItemType.SmallerChar) {
            transform.localScale = new Vector2(transform.localScale.x * 0.75f, transform.localScale.y * 0.80f);
            Physics2D.gravity = new Vector2(Physics2D.gravity.x * 0.85f, Physics2D.gravity.y * 0.85f);
        }
        else if (pickup == PickUpItemType.MultiplyChar)
        {
            for (int i = 0; i < multiplyAmount; i++)
            {
                GameObject clone = Instantiate(characterPrefab, transform.localPosition, transform.localRotation);
            }
        }
        else if (pickup == PickUpItemType.MultiplyChar)
        {
            for (int i = 0; i < duplicateAmount; i++)
            {
                GameObject clone = Instantiate(characterPrefab, transform.localPosition, transform.localRotation);
            }
        }
    }
   
}
