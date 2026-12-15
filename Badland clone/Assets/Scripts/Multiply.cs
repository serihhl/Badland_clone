using System;
using System.Collections.Generic;
using UnityEngine;

public class Multiply : MonoBehaviour
{
    public GameObject characterPrefab;
    public float multiplyAmount;
    GameManager gm;
    private void Start()
    {
        gm = GameManager.instance;
        //var gms = FindObjectsByType<GameManager>();
        //if (gms.Length != 1)
        //    Debug.LogError("WTF " + gms.Length);
        //gm = gms[0];
    }
        public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gm.MultiplierFound(transform);

            for (int i = 0; i < multiplyAmount; i++)
            {
                AudioFW.Play("10x multiply");
                print("multiplied");
                gm.MultiplyItem();
            }
            Destroy(gameObject);
            // is this already used?
        }
    }
}
