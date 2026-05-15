using UnityEngine;
using UnityEngine.InputSystem;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float shootRadiusStart = 0.7f;
    [SerializeField] private float shootMag = 7.0f;

    [SerializeField] private GameObject oBullet;
    [SerializeField] private Transform gBullet;

    [SerializeField] private LayerMask lTargets;

    private void Awake()
    {
        InvokeRepeating(nameof(ShootBullet), 1.0f, 1.0f);
    }

    private void ShootBullet()
    {
        GameObject bullet = Instantiate(oBullet, gBullet);

        Vector3 direction = transform.up;

        Vector2 position = transform.position + direction * shootRadiusStart;
        bullet.transform.position = position;

        Vector2 velocity = shootMag * direction;
        if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D body)) body.linearVelocity = velocity;

        if (bullet.TryGetComponent<Bullet>(out Bullet b)) b.lTargets = lTargets;

        bullet.SetActive(true);
    }
}
