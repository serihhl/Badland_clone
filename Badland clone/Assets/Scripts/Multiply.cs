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
        gm = FindAnyObjectByType<GameManager>();
    }
        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gm.MultiplierFound(transform);

            for (int i = 0; i < multiplyAmount; i++)
            {
                gm.MultiplyItem();
            }
            Destroy(gameObject);
        }
    }
}
