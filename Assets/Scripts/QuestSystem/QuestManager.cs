using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class QuestManager : MonoBehaviour
{
    public List<Quests> quests;
    private Quests currentQuest;
    private int currentQuestIndex = 0;

    [SerializeField] private TextMeshProUGUI questText;
    [SerializeField] private TextMeshProUGUI rewardText;

    [SerializeField] private LarvaeCount larvae; // holds larvae num and multipliers
    [SerializeField] private WorkerAntFood food; // holds food num and multipliers
    [SerializeField] private UniversalAntCounter ants; // has counts for all types of ants

    void Start()
    {
        LoadQuest();  
    }

    // Update is called once per frame
    void Update()
    {
        if(currentQuest == null)
        {
            LoadQuest();
            return;
        }

        if (ReqMet(currentQuest))
        {
            GiveReward(currentQuest);
            currentQuestIndex++;
            currentQuest = null;   
        }
    }

    private void LoadQuest()
    {
        if (currentQuestIndex >= quests.Count)
        {
            currentQuest = null;
            questText.text = "No available quests...";
            rewardText.text = "";
            return;
        }

        Quests nextQuest = quests[currentQuestIndex];

        if(ants.TotalAnt() < nextQuest.reqAntAmount)
        {
            currentQuest = null;
            questText.text = "No available quests...";
            rewardText.text = "";
            return;
        }

        currentQuest = nextQuest;

       
        questText.text = currentQuest.questName + ": \n" + currentQuest.questDescription;

        rewardText.text = "Reward: " + currentQuest.rewardAmount.ToString() + " " + currentQuest.rewardType.ToString();


    }

    private bool ReqMet(Quests quest)
    {
        int currentVal = GetValue(quest.goalType);
        return currentVal >= quest.goalAmount;
    }
   

    private int GetValue(RewAndGoal type)
    {
        if(type == RewAndGoal.Ants)
        {
            return ants.TotalAnt();
        }
        else if(type == RewAndGoal.Workers)
        {
            return ants.TotalWorkers();

        }
        else if(type == RewAndGoal.Drones)
        {
            return ants.TotalDrones();
        }
        else if(type == RewAndGoal.Warriors)
        {
            return ants.TotalWarrior();
        }
        else if(type == RewAndGoal.Food)
        {
            return food.ReturnFood();
        }
        else if(type == RewAndGoal.Larvae)
        {
            return larvae.ReturnLarvae();
        }
        else
        {
            return 0;
        }
    }


    private void GiveReward(Quests quest)
    {
        if (quest.rewardType == RewAndGoal.Food)
        {
            food.AddFood((int)quest.rewardAmount);
        }
        else if (quest.rewardType == RewAndGoal.Larvae)
        {
            larvae.AddLarvae((int)quest.rewardAmount);
        }
        else if (quest.rewardType == RewAndGoal.LarvaeMultiplier)
        {
            larvae.AddTemporaryMultiplier(quest.rewardAmount, 30f);
        }
        else if (quest.rewardType == RewAndGoal.FoodMultiplier)
        {
            food.AddTemporaryMultiplier(quest.rewardAmount, 30f);
        }
    }

}
