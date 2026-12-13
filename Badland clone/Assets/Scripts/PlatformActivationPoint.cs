using UnityEngine;

public class PlatformActivationPoint : MonoBehaviour
{
    CrushingPlatform pf;

    private void Start() {

        pf = FindAnyObjectByType<CrushingPlatform>();

    }

    void OnTriggerEnter2D(Collider2D collision) {

        if (collision.CompareTag("Player")) {
            pf.PlatformActivated();
        }
    }
}
