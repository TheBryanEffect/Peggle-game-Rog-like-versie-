using UnityEngine;

public class Text : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float money = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("MoneyBall"))
        {
            money += 1;
            Destroy(collision.gameObject);
        }
    }
}
