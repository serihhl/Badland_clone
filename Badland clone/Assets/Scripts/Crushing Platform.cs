using UnityEngine;

public class CrushingPlatform : MonoBehaviour
{

    [SerializeField] bool isActivated = false;
    [SerializeField] float movingTime = 2f;
    [SerializeField] Vector2 dierction = Vector2.down;
    public Vector3 originalPosition;

    void Start() {

        originalPosition = transform.position;

    }

    public void PlatformActivated() {

        print("Platform activated");
        isActivated = true;
        originalPosition.y += Time.deltaTime * movingTime;

    }
}
