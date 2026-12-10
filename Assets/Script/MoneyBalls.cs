using UnityEngine;

public class MoneyBalls : MonoBehaviour
{
    public float money;
    public static float Totalmoney = 0;
    public float moneyValue = 10f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Totalmoney = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Totalmoney += moneyValue;
            Debug.Log("Huidig geld: " + Totalmoney);
            Destroy(gameObject);
        }
    }

}
