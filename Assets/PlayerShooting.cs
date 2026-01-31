using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float shootingInterval = 0.3f;

    private float lastShootTime = 0f;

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

        // Tạo bullet đúng vị trí FirePoint
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
