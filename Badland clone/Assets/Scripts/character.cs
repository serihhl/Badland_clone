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
    [SerializeField] int characterSize = 0;
    [SerializeField] int characterSpeed = 0;
    Rigidbody2D rb;
    Multiply mlp;
    GameManager gm;
    Camera camera;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gm = FindAnyObjectByType<GameManager>();
        mlp = FindAnyObjectByType<Multiply>();
        camera = FindAnyObjectByType<Camera>();
    }

    //transform.localScale = new Vector2(transform.localScale.x * 1.25f, transform.localScale.y * 1.20f);
    //Physics2D.gravity = new Vector2(Physics2D.gravity.x * 1.25f, Physics2D.gravity.y * 1.25f);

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
            death();

        } else if (collision.gameObject.CompareTag("Spikeball")) {

            rb.bodyType = RigidbodyType2D.Kinematic;
            gameObject.transform.SetParent(collision.gameObject.transform);

            Invoke("death", DeathTimer);
            
        }
    }

    public void death() {

        Destroy(gameObject);
        gm.characters.Remove(this);
        Debug.Log("died");
    }

    public void PickUpActivated(PickUpItemType pickup) {

        if (pickup == PickUpItemType.BiggerChar) {
            print("Bigger");
            //ChangeSize(+1);
            characterSize++;
        }
        else if (pickup == PickUpItemType.SmallerChar) {
            print("Smaller");
            //ChangeSize(-1);
            characterSize--;
        }
        else if (pickup == PickUpItemType.FasterChar) {
            print("Faster");
            //ChangeSpeed(+1);
            characterSpeed++;
        }
        else if (pickup == PickUpItemType.SlowerChar) {
            print("Slower");
            //ChangeSpeed(-1);
            characterSpeed--;
        }
    }

    //public void ChangeSize(int delta) {

    //    characterSize += delta;
    //    print(delta);

    //}

    //public void ChangeSpeed(int delta) {

    //    characterSpeed += delta;
    //    print(delta);

    //}
}
