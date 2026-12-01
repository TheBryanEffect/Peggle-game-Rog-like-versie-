using UnityEngine;

public class Bullets : MonoBehaviour
{
    Rigidbody2D rb;
 
    public float ForceY = 200;
    public float ForceX = 300;
    public float Force = 100;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezePosition;

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 Direction = new Vector2(ForceX, ForceY);
        
        if (Input.GetKeyUp(KeyCode.Space))
        {
            rb.AddForce(Direction * Force);
            rb.constraints = RigidbodyConstraints2D.None;
            
        }

    }
    
}
 