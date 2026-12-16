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
        float currentmultipier = ComboSystem.ComboMultiplier;
        MultiplierText.text = ComboSystem.ComboMultiplier.ToString();

        if (currentmultipier == 1)
        {
            MultiplierText.color = Color.white;
        }
        else if (currentmultipier == 2)
        {
            MultiplierText.color = Color.green;
        }
        else if (currentmultipier == 3)
        {
            MultiplierText.color = Color.red;
        }
        else if (currentmultipier >= 4)
        {
            MultiplierText.color = Color.purple;
        }
    }
}
