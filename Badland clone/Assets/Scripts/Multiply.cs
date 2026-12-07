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
    private void OnCollisionEnter2D(Collision2D collision)
    {
        for (int i = 0; i < multiplyAmount; i++)
        {
            gm.MultiplyItem();
        }
        Destroy(gameObject);
    }
}
