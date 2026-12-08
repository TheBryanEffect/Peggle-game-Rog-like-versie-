using UnityEngine;
using TMPro;
public class BulletsText : MonoBehaviour

{
    public TextMeshProUGUI BulletsCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        BulletsCount.text = Shoot.bullets.ToString();
    }
}
