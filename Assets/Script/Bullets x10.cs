using Unity.Hierarchy;
using UnityEngine;


public class Bulletsx10 : MonoBehaviour
   
{

    [SerializeField]  private float Plusbullets;
    [SerializeField]  private float NeededMoney;
   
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
        
        if (MoneyBalls.Totalmoney >= NeededMoney)
        {
            Shoot.bullets += Plusbullets;
            
            MoneyBalls.Totalmoney -= NeededMoney;
        }
        else
        {
            Debug.Log("Niet genoeg Geld!");
        }
    }
}
