using UnityEngine;
using UnityEngine.Audio;

public class Damagable : MonoBehaviour
{
    [SerializeField] private AudioClip soundExplosion;
    [SerializeField] private GameObject particleExplosion;

    [SerializeField] private AudioMixer mixer;

    public void TakeDamage()
    {
        GameObject player = GameObject.Find("PlayerSFX");

        if (player != null && player.TryGetComponent(out AudioSource source))
        {
            source.PlayOneShot(soundExplosion);
            mixer.SetFloat("volBGM", 20.0f);
        }

        Instantiate(particleExplosion, transform.position, transform.rotation);

        Destroy(this.gameObject);
    }
}
