using TMPro;
using UnityEngine;

public class UniversalAntCounter : MonoBehaviour
{

    [SerializeField] private AntStoreAndCount workerScript;
    [SerializeField] private AntStoreAndCount droneScript;
    [SerializeField] private AntStoreAndCount warriorScript;
    private int totalAntCount;
    public TextMeshProUGUI antCountText;

    private void Update()
    {
        totalAntCount = workerScript.AntAmount() + droneScript.AntAmount() + warriorScript.AntAmount();
        antCountText.text = "Ants: " + totalAntCount.ToString();
    }

    public int TotalAnt()
    {
        return totalAntCount;
    }

    public int TotalWorkers()
    {
        return workerScript.AntAmount();
    }

    public int TotalDrones()
    {
        return droneScript.AntAmount();
    }

    public int TotalWarrior()
    {
        return warriorScript.AntAmount();
    }


}
