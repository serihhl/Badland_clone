using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class Camera : MonoBehaviour
{
    public float speed = 1f;
    public Vector3 direction = Vector3.right;
    public Transform character;
    public float chapos;
    public float deathpos;
    Character cha;
    GameManager gm;
    private void Start() {

        cha = FindAnyObjectByType<Character>();
        gm = FindAnyObjectByType<GameManager>();

    }

    private void Update() {

        var edge = character.position.x + chapos;
        var deathEdge = character.position.x + deathpos;
        if (transform.position.x < edge) {

            transform.position = new Vector3(edge, 0, -25.9f);

        } else if (transform.position.x > deathEdge){

            cha.death();

        } else {

            var p = transform.position;
            p.x = speed * Time.deltaTime;
            transform.position += direction * p.x;

        }

    }
}
