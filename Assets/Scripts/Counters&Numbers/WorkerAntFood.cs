using TMPro;
using UnityEngine;

public class WorkerAntFood : MonoBehaviour
{
    [SerializeField] private AntStoreAndCount workerAnt;
    static private float baseProduction = 1f;
    [SerializeField] private float interval = 1f;
    [SerializeField] private TextMeshProUGUI foodText;
    [SerializeField] private float multiplier = 1f; //for future upgrades :)

    private float food;
    private float timer = 0f;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            //food = amount of ants * baseProduction * multiplier * per second
            food += workerAnt.WorkerAmount() * baseProduction * multiplier * interval;
        }

    }
}
