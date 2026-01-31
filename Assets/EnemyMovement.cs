using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        // Enemy bay xuống dưới
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // Ra khỏi màn hình thì tự hủy
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }
}
