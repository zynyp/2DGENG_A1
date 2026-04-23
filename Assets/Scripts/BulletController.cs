using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20.0f;

    void Update()
    {
        transform.position += transform.up * moveSpeed * Time.deltaTime;
    }
}
