using UnityEngine;

public class SimpleMove : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float move = Input.GetAxis("Vertical");
        rb.MovePosition(transform.position + Vector3.forward * move * speed * Time.deltaTime);
    }
}
