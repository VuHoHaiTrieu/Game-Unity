using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu bị đạn bắn trúng
        if (collision.CompareTag("Bullet"))
        {
            Debug.Log("Enemy hit!");

            // Hủy viên đạn
            Destroy(collision.gameObject);

            // Hủy enemy
            Destroy(gameObject);
        }
    }
}
