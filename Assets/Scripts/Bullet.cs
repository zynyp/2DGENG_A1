using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask lObstacles;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject boulder = collision.gameObject;

        if (((1 << boulder.layer) & lObstacles) != 0)
        {
            if (boulder.TryGetComponent<Boulder>(out Boulder b)) b.Split(boulder.transform.InverseTransformPoint(collision.GetContact(0).point), transform.up);
            Destroy(this.gameObject);
        }
    }
}
