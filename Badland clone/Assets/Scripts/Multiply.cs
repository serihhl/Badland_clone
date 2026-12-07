using System;
using System.Collections.Generic;
using UnityEngine;

public class Multiply : MonoBehaviour
{
    public GameObject characterPrefab;
    public float multiplyAmount;
    public GameManager gm;
    private void Start()
    {
        gm.characters = GetComponent<GameManager>().characters;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        for (int i = 0; i < multiplyAmount; i++)
        {
            var cha = Instantiate(characterPrefab, transform.localPosition, transform.localRotation);
            gm.characters.Add(cha.GetComponent<Character>());
            cha.layer = LayerMask.NameToLayer("player");
            cha.tag = "Player";

        }
        Destroy(gameObject);
    }
}
