using System.Collections.Generic;
using UnityEngine;

public class Multiply : MonoBehaviour
{
    public GameObject characterPrefab;
    public List<GameObject> characters = new List<GameObject>();
    public float multiplyAmount;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        for (int i = 0; i < multiplyAmount; i++)
        {
            GameObject clone = Instantiate(characterPrefab, transform.localPosition, transform.localRotation);
            clone.layer = LayerMask.NameToLayer("player");
            clone.tag = "Player";

        }
        Destroy(gameObject);
    }
}
