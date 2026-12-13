using UnityEngine;
using UnityEngine.TextCore.Text;

public class CrushingPlatform : MonoBehaviour
{

    [SerializeField] bool isActivated = false;
    [SerializeField] float movingTime = 2f;
    public Vector2 direction = Vector2.down;
    public Vector3 originalPosition;

    void Start() {

        originalPosition = transform.localPosition.y * direction;

    }

    public void PlatformActivated() {

        print("Platform activated");
        isActivated = true;

    }

    private void Update() {

        transform.position = Vector3.MoveTowards(
                transform.position, originalPosition, movingTime);
        //var newPos = originalPosition.y * direction;
        //if (isActivated == true) {
        //    transform.position = newPos;
        //}
    }
}
