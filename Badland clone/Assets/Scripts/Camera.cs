using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class Camera : MonoBehaviour
{
    public float speed = 1f;
    public Vector3 direction = Vector3.right;
    public Transform character;
    public float chapos;

    private void Update() {

        var edge = character.position.x + chapos;
        if (transform.position.x < edge) {

            transform.position = new Vector3(edge, 0, -25.9f);

        } else {

            var p = transform.position;
            p.x = speed * Time.deltaTime;
            transform.position += direction * p.x;

        }

    }
}
