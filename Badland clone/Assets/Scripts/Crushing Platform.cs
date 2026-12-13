using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Windows;

public class CrushingPlatform : MonoBehaviour
{

    [SerializeField] bool isActivated = false;
    [SerializeField] float movingTime = 2f;
    public Vector2 direction = Vector2.down;
    public Vector3 originalPosition;

    void Start() {

        originalPosition = transform.localPosition * direction;

    }

    public void PlatformActivated() {

        print("Platform activated");
        isActivated = true;
        //transform.position += originalPosition * movingTime * Time.deltaTime;

    }

    private void Update() {

        if (isActivated == true) {
            transform.position += originalPosition * movingTime * Time.deltaTime;
        }
    }
}
