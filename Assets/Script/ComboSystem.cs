using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ComboSystem : MonoBehaviour
{
    private static List<string> bumperTags = new List<string>();
    public static int ComboMultiplier = 1;

    private void OnDisable()
    {
        BumperHit.onBumperHit -= CheckForcombo;
    }

    private void Start()
    {
        BumperHit.onBumperHit += CheckForcombo;
        ComboMultiplier = 1;
        MoneyBalls.Totalmoney = 0;
    }

    public static void ResetCombo()
    {
        bumperTags.Clear();
        ComboMultiplier = 1;
        Debug.Log("Combo gereset voor nieuwe bal!");
    }


    // Update is called once per frame

    private void CheckForcombo(string tag, int bumperValue)
    {
        bumperTags.Add(tag);
        if (bumperTags.Count > 1)
        {
            if (bumperTags[bumperTags.Count - 2] == bumperTags[bumperTags.Count - 1])
            {
                ComboMultiplier++;
                Debug.Log($"Combo Multiplier is nu" + ComboMultiplier + "X");

            }
            else
            {
                bumperTags.Clear();
                bumperTags.Add(tag);
                ComboMultiplier = 1;
                Debug.Log("Multiplier is verbroken");
            }
        }

        int EarnedMoney = bumperValue * ComboMultiplier;
        MoneyBalls.Totalmoney += EarnedMoney;
        Debug.Log($"verdiend:" +  EarnedMoney + "| totaal Geld" + MoneyBalls.Totalmoney);
    }



}
