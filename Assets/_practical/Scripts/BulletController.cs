using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20.0f;

    void Update()
    {
        transform.position += transform.up * moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Collided with: " + collision.gameObject.name);

        Damagable damagable;
        if (collision.TryGetComponent<Damagable>(out damagable))
        {
            damagable.TakeDamage();

            Destroy(collision.gameObject);
            Destroy(this.gameObject);
        }
    }
}
