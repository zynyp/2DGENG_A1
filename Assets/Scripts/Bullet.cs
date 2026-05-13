using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject boulder = collision.gameObject;

        if (((1 << boulder.layer) & lObstacles) != 0)
        {
            Destroy(this.gameObject);
            if (boulder.TryGetComponent<Boulder>(out Boulder b)) b.Split(collision.GetContact(0).point, body.linearVelocity.normalized);
        }
    }
}
