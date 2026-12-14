using UnityEngine;

public class PullForce : MonoBehaviour {

    [SerializeField] float pullForce = 15f;
    float ogGravityScale;
    Rigidbody2D itemRB;

    private void OnTriggerEnter2D(Collider2D other) {

        if (!other.CompareTag("PickupItem")) return;
        itemRB = other.attachedRigidbody;
        if (itemRB == null) return;

        ogGravityScale = itemRB.gravityScale;
        itemRB.gravityScale = 0;

    }

    private void FixedUpdate() {

        if (itemRB == null) return;
        Vector2 direction = ((Vector2)transform.position - itemRB.position).normalized;
        itemRB.AddForce(direction * pullForce, ForceMode2D.Force);
        itemRB.bodyType = RigidbodyType2D.Dynamic;

    }
}
