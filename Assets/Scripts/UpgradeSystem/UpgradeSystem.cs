using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class UpgradeSystem : MonoBehaviour
{
    [SerializeField] private LarvaeCount larvae; 
    [SerializeField] private WorkerAntFood food; 
    [SerializeField] private UniversalAntCounter ants;
    [SerializeField] private TooltipUI tip;

    public List<Upgrade> upgrades;


    public Transform gridParent;
    public GameObject upgradeButtonPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        GenerateButtons();
    }

    void GenerateButtons()
    {
        foreach (Upgrade up in upgrades) 
        {
            if (up.purchased) continue;

            GameObject buttonObj = Instantiate(upgradeButtonPrefab, gridParent);

            UpgradeButtonUI ui = buttonObj.GetComponent<UpgradeButtonUI>();
            ui.Setup(up, this, tip);
        }
    }

    public void BuyUpgrade(Upgrade up, GameObject buttonObj)
    {
        if (up.purchased)
        {
            return;
        }

        if (!MeetsRequirement(up))
        {
            Debug.Log("Requirement not met");
            return;
        }

        if (food.ReturnFood() < up.cost)
        {
            Debug.Log("Not enough food");
            return ;
        }

        food.SpendFood(up.cost);


        if(up.requirementType == reqType.Ants)
        {
            food.UpgradeClicker(up.multiplier);
        }
        else if(up.requirementType == reqType.Worker)
        {
            food.UpgradeMult(up.multiplier);
        }
        else if(up.requirementType == reqType.Drones)
        {
            larvae.UpgradeMult(up.multiplier);  
        }

        up.purchased = true;
        Destroy(buttonObj);
    }

    private bool MeetsRequirement(Upgrade up)
    {
        if (up.requirementType == reqType.Ants)
        {
            return ants.TotalAnt() >= up.reqNum;
        }
        else if (up.requirementType == reqType.Worker)
        {
            return ants.TotalWorkers() >= up.reqNum;
        }
        else if (up.requirementType == reqType.Drones)
        {
            return ants.TotalDrones() >= up.reqNum;
        }

        return false;
    }


}
