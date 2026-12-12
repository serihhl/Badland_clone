using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

public class CameraController : MonoBehaviour
{
    public float speed = 5f;
    public Vector3 direction = Vector3.right;
    public Transform character;
    public float plusDx = 2f;
    public float deathEdge = -10f;
    public Vector3 cameraMovePos;
    //public float chapos;
    //public float deathpos;
     public bool stopping = false;
    Character cha;
    GameManager gm;
    Vector3 originalSpeed;

    private void Start() {

        cha = FindAnyObjectByType<Character>();
        gm = GameManager.instance; //FindAnyObjectByType<GameManager>();
        cameraMovePos = transform.position;
        originalSpeed = Vector3.right;
    }

    private void Update()
    {
        if (stopping == true)
        {
            speed -= Time.deltaTime * 0.4f;
            speed = Mathf.Max(speed, 0);
        }

        cameraMovePos.x += Time.deltaTime * speed;
        var newPos = cameraMovePos;
        Vector3? rightmost = gm.GetrightmostCha();

        if (rightmost == null)
        {
        }
        else
        {
            var r = rightmost.Value;
            if (r.x - newPos.x > plusDx)
            {
                newPos.x = r.x - plusDx;
            }
        }
        if (newPos.x > transform.position.x)
            transform.position = newPos;

        Vector3? chaPos = gm.CharacterOverEdge();

        if (chaPos == null) { }
        else {
            var c = chaPos.Value;
            if (c.x - newPos.x < deathEdge) {
                print("character over edge");
                cha = FindAnyObjectByType<Character>();
                cha.Death();   
            }
        }

        //Vector3 pos = rightmost.Value;
        //var edge = pos.x + chapos;
        //var deathEdge = pos.x + deathpos;
        //if (pos.x < edge)
        //{
        //    transform.position = new Vector3(edge, 0, transform.position.z);
        //}
        //else if (pos.x < deathEdge)
        //{
        //    print("camera killed character");
        //    cha.Death();
        //}
        //else
        //{
        //    var p = transform.position;
        //    p.x = speed * Time.deltaTime;
        //    transform.position += direction * p.x;
        //}
    }

    public void CameraSpeedChanged() {

        print("camera item activated");
        originalSpeed = originalSpeed * (1 + gm.cameraSpeed * 5f); // ei toimi :(

    }
    public void Stop()
    {
        stopping = true;
    }

    //private void OnDrawGizmos() {

    //    //piirr� mis death ja cha pos menee
    //    var chaposVector = new Vector3(chapos, 0, 0);
    //    var deathposVector = new Vector3(deathpos, 0, 0);
    //    Gizmos.DrawLine(chaposVector, deathposVector);
    //}

}
