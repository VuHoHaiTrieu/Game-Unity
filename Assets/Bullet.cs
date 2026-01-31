using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float flySpeed = 10f;

    public GameObject explosionPrefab; // hiệu ứng nổ

    void Update()
    {
        transform.Translate(Vector3.up * flySpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 1. Spawn Explosion tại vị trí enemy
            Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);

            // 2. Destroy enemy
            Destroy(other.gameObject);

            // 3. Destroy bullet
            Destroy(gameObject);
        }
    }
}
