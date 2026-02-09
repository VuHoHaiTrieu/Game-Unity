using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // Va chạm vật lý (Collider bình thường)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Va chạm với: " + collision.gameObject.name);
    }

    // Va chạm Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger với: " + other.gameObject.name);
    }
}
