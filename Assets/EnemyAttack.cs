using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Enemy đánh Player!");

            PlayerHealth playerHP = other.GetComponent<PlayerHealth>();

            if (playerHP != null)
            {
                playerHP.TakeDamage(damage);
            }

            Destroy(gameObject); // Enemy tự hủy sau khi tấn công
        }
    }
}
