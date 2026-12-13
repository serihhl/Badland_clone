using UnityEngine;

public class CrushingPlatform : MonoBehaviour
{

    [SerializeField] bool isActivated = false;
    [SerializeField] float movingTime = 2f;
    [SerializeField] Vector2 dierction = Vector2.down;
    Quaternion originalLocation;

    void Start() {

        originalLocation = transform.location;

    }

    public void PlatformActivated() {

        isActivated = true;


    }
}
