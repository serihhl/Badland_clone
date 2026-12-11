using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

public class CameraController : MonoBehaviour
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
        gm = GameManager.instance; //FindAnyObjectByType<GameManager>();

    }

    private void Update()
    {
        Vector3? rightmost = gm.GetrightmostCha();

        // if null?
        if (rightmost == null)
        {
            print("cxxxxx");
            return;
        }
        Vector3 pos = rightmost.Value;
        var edge = pos.x + chapos;
        var deathEdge = pos.x + deathpos;
        if (pos.x < edge)
        {

            transform.position = new Vector3(edge, 0, transform.position.z);
            //-25.9f on kameran etäisyys hahmosta. pitää muttaa järkevämmäks

        }
        else if (pos.x > deathEdge)
        {
            print("camera killed character");
            cha.Death();
        }
        else
        {

            var p = transform.position;
            p.x = speed * Time.deltaTime;
            transform.position += direction * p.x;

        }
    }

    private void OnDrawGizmos() {

        //piirrä mis death ja cha pos menee

    }

}
