using TMPro;
using UnityEngine;

public class LarvaeCount : MonoBehaviour
{
    public TextMeshProUGUI countText;
    private int larvaeCount;

    public void LarvaeIncrease()
    {
        larvaeCount++;
        UpdateText();
        //print(larvaeCount);
    }

    public bool EnoughLarvae(int cost)
    {
        return larvaeCount >= cost;
       
    }

    public void SpendLarvae(int spent)
    {
        larvaeCount -= spent;
        
        UpdateText();
    }

    public void UpdateText()
    {
        countText.text = "Larvae: " + larvaeCount;
    }
}
