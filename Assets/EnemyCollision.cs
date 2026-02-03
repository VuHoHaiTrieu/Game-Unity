using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    private EnemyHealth enemyHealth;

    private void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu bị đạn bắn trúng
        if (collision.CompareTag("Bullet"))
        {
            Debug.Log("Enemy hit!");

            // Bullet sẽ tự xử lý damage
            // Enemy chỉ nhận damage ở đây
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(1);
            }

            // Destroy viên đạn
            Destroy(collision.gameObject);

            // ❌ KHÔNG destroy enemy ở đây nữa
        }
    }
}
