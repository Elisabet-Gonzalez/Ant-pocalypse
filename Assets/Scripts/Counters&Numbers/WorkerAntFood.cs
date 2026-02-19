using System.Collections;
using TMPro;
using UnityEngine;

public class WorkerAntFood : MonoBehaviour
{
    [SerializeField] private AntStoreAndCount workerAnt;
    static private float baseProduction = 1f;
    [SerializeField] private float interval = 1f;
    [SerializeField] private TextMeshProUGUI foodText;
    [SerializeField] private float multiplier = 1f; //for future upgrades :)
    [SerializeField] private float tempMultiplier = 1f;

    private float food;
    private float timer = 0f;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            //food = amount of ants * baseProduction * multiplier * per second
            food += Mathf.FloorToInt(workerAnt.WorkerAmount() * baseProduction * multiplier * tempMultiplier * interval);
            UpdateText();

            timer = 0f;
        }

    }
    

    public void UpgradeMult(float mult)
    {
        multiplier *= mult;
    }
    public void UpgradeClicker(float mult)
    {
        multiplier *= mult;
    }

    public int ReturnFood()
    {
        return Mathf.FloorToInt(food);
    }

    public void AddFood(int amount)
    {
        food += amount;
        UpdateText();
    }

    public void SpendFood(int amount)
    {
        food -= amount;
        UpdateText();
    }

    public void UpdateText()
    {
        foodText.text = "Food: " + Mathf.FloorToInt(food);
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
