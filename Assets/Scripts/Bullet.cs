using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject boulder = collision.gameObject;

        // TODO: try to get bullet to actually destroy (collision event does not want to run)
        if (boulder.layer == lObstacles)
        {
            if (boulder.TryGetComponent<Boulder>(out Boulder b)) b.Split(collision.GetContact(0).point, transform.up);
            Destroy(this.gameObject);
        }
    }
}
