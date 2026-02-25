using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootingInterval = 0.3f;

    [Header("Sound Settings")]
    public AudioClip shootSound;          // 🔊 Sound bắn
    private AudioSource audioSource;      // 🎵 AudioSource

    private float lastShootTime = 0f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
    }

    void Update()
    {
        // Giữ chuột trái để bắn liên tục
        if (Input.GetMouseButton(0))
        {
            if (Time.time >= lastShootTime + shootingInterval)
            {
                Shoot();
                lastShootTime = Time.time;
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogError("⚠️ Bullet Prefab hoặc FirePoint chưa được gán!");
            return;
        }

        // Tạo bullet
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 🔊 Phát âm thanh bắn
        if (shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
    }
}
