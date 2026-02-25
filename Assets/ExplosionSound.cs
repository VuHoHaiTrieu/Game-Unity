using UnityEngine;

public class ExplosionSound : MonoBehaviour
{
    public AudioClip explosionClip;

    void Start()
    {
        AudioSource audio = GetComponent<AudioSource>();
        audio.PlayOneShot(explosionClip);
        Destroy(gameObject, explosionClip.length);
    }
}
