using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingController : MonoBehaviour
{
    [SerializeField] private GameObject oBullet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool isShooting = InputSystem.actions["Shoot"].WasPressedThisFrame();
        if (isShooting) Instantiate(oBullet, transform.position, transform.rotation);
    }
}
