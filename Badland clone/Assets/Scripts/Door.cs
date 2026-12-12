using UnityEngine;
using UnityEngine.Rendering;

[SelectionBase]
public class Door : MonoBehaviour {
    [SerializeField] bool isOpening = false;
    [SerializeField] float openingTime = 5f;
    [SerializeField] float openAngle = 90f;
    [SerializeField][Range(0, 1)] float howOpen = 0f;
    Quaternion originalRotation;

    void Start() {

        originalRotation = transform.rotation;

    }

    public void Open() {

        print("door open");
        isOpening = true;

    }

    public void Close() {

        print("door closed");
        isOpening = false;

    }

    void Update() {

        var closedRotation = originalRotation;
        var openRotation = Quaternion.Euler(0, 0, openAngle) * originalRotation;
        float speed = 1 / openingTime;
        howOpen += speed * Time.deltaTime * (isOpening ? 1f : -1f);
        howOpen = Mathf.Clamp01(howOpen);
        float t = Mathf.SmoothStep(0, 1, howOpen);
        var newRot = Quaternion.Slerp(closedRotation, openRotation, howOpen);
        transform.rotation = newRot;

    }
}

