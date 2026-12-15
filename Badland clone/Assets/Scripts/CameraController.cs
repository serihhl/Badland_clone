using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float speed = 5f;
    public Vector3 direction = Vector3.right;
    public Transform character;
    public float plusDx = 2f;
    public float deathEdge = -10f;
    public float acceleration = 5f;
    public float accelerationFactor = 5f;
    public Vector3 cameraMovePos;
    //public float chapos;
    //public float deathpos;
     public bool stopping = false;
    Character cha;
    GameManager gm;
    Rigidbody2D rb;

    private void Start() {

        cha = FindAnyObjectByType<Character>();
        gm = GameManager.instance; //FindAnyObjectByType<GameManager>();
        cameraMovePos = transform.position;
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
    }

    //public void CameraSpeedChanged() {
    //    print("camera item activated");
    //    var newVelocity = rb.linearVelocity;
    //    var finalAcceleration = acceleration * (1 + gm.characterSpeed * accelerationFactor);
    //    newVelocity += finalAcceleration * Time.deltaTime * direction.normalized;
    //}

    public void Stop()
    {
        stopping = true;
    }
}
