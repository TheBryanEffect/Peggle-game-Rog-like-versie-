using Unity.Mathematics;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public float Maxangle = 90f;
    public float rotationSpeed = 160f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        float Newangle = rb.rotation - (Horizontal * rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(Newangle);
    }
}
