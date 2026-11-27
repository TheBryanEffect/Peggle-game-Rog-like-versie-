using Unity.VisualScripting;
using UnityEngine;

public class Walking : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D rb;
    public float speed = 10.0f;
    public bool onground = false;
    public float jumpheight = 10;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        walking();
        Jump();

    }

    void walking()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        Vector2 direction = new Vector2(Horizontal, 0);
        rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);
    }
    void Jump()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && onground == true)
        {
            rb.linearVelocity = new Vector2(Horizontal, jumpheight);
            onground = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onground = true;
            Debug.Log("Opdegrond");
        }
        else
        {
            onground = false;
        }
    }
    
}
