using UnityEngine;
using TMPro;

public class Multipliertext : MonoBehaviour
{
    public TextMeshProUGUI MultiplierText
        ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MultiplierText.text = ComboSystem.ComboMultiplier.ToString();
    }
}
