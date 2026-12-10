using UnityEngine;

public class Bulletsx10 : MonoBehaviour
{
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
    {
        
        if (MoneyBalls.Totalmoney >= 10)
        {
            Shoot.bullets += 10;
            
            MoneyBalls.Totalmoney -= 10;
        }
        else
        {
            Debug.Log("Niet genoeg Geld!");
        }
    }
}
