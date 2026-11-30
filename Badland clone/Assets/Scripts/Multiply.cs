using UnityEngine;

public class Multiply : MonoBehaviour
{
    [SerializeField] GameObject characterPrefab;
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
