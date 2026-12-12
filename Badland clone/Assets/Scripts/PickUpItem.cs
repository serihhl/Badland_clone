using UnityEngine;

public enum PickUpItemType { None, BiggerChar, SmallerChar, FasterChar, SlowerChar, FasterCam, SlowerCam }

public class PickUpItems : MonoBehaviour
{
    public PickUpItemType WhichItem;

    private void OnTriggerEnter2D(Collider2D collision) {

        if (collision.CompareTag("Player")) {
            FindAnyObjectByType<GameManager>().PickUpActivated(WhichItem);
            if (collision.CompareTag("Player")) {
                Destroy(gameObject);
            }
        }
    }
}
