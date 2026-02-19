using System.Collections;
using TMPro;
using UnityEngine;

public class LarvaeCount : MonoBehaviour
{
    [SerializeField] private AntStoreAndCount typeOfAnt;
    public TextMeshProUGUI larvaeCountText;
    private float larvaeCount;
    //private int droneCount;
    static private float baseProduction = 1f;
    [SerializeField] private float interval = 1f;
    [SerializeField] private float clickMult = 1f;
    [SerializeField] private float multiplier = 1f; //for future upgrades :)
    [SerializeField] private float tempMultiplier = 1f;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            //food = amount of ants * baseProduction * multiplier * per second
            larvaeCount += typeOfAnt.AntAmount() * baseProduction * multiplier * tempMultiplier * interval ;
            UpdateText();

            timer = 0f;
        }
    }


    public void UpgradeMult(float mult)
    {
        multiplier *= mult;
    }
    public void LarvaeIncrease()
    {
        larvaeCount = Mathf.FloorToInt(larvaeCount + 1 * clickMult);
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
        larvaeCountText.text = "Larvae: " + Mathf.FloorToInt(larvaeCount);
    }

    public int ReturnLarvae()
    {
        return Mathf.FloorToInt(larvaeCount);
    }

    public void AddLarvae(int amount)
    {
        larvaeCount += amount;
        UpdateText();
    }

    public void AddTemporaryMultiplier(float mult, float duration)
    {
        StartCoroutine(TemporaryMultiplier(mult, duration));
    }

    private IEnumerator TemporaryMultiplier(float mult, float duration)
    {
        tempMultiplier *= mult;
        yield return new WaitForSeconds(duration);
        tempMultiplier /= mult;
    }



}
