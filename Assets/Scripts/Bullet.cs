using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;
    [SerializeField] private GameObject particles;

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

            Vector2 point = collision.GetContact(0).point;
            Vector3 direction = body.linearVelocity.normalized;

            if (boulder.TryGetComponent<Boulder>(out Boulder b)) b.Split(point, direction);

            GameObject obj = Instantiate(particles);
            obj.transform.position = point;
            obj.transform.up = -direction;

            obj.SetActive(true);
        }
    }
}
