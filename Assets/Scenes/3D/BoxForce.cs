using UnityEngine;
using UnityEngine.InputSystem;   

public class BoxForce : MonoBehaviour
{
    public float forceAmount = 500f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.AddForce(Vector3.forward * forceAmount);
        }
    }
}
