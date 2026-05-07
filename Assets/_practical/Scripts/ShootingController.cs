using UnityEngine;

public class ShootingController : MonoBehaviour
{
    [SerializeField] private GameObject oBullet;
    private InputMap mapInput;

    private void Awake()
    {
        mapInput = new InputMap();
    }

    private void OnEnable()
    {
        mapInput.Enable();
    }

    private void OnDisable()
    {
        mapInput.Disable();
    }

    private void Update()
    {
        bool isShooting = mapInput.Player.ClickLeft.WasPressedThisFrame();
        if (isShooting) Instantiate(oBullet, transform.position, transform.rotation);
    }
}
