using UnityEngine;

public enum RewAndGoal
{
    //Regarding all ants
    Ants,
    //Regarding Workers only
    Workers,
    //Regarding Drones only
    Drones,
    //Regarding Warriors only
    Warriors,
    //Regarding food supplies
    Food,
    //Regarding Larvaes
    Larvae,
    //Regarding food multiplirt
    FoodMultiplier,
    //Regarding larvae multiplier
    LarvaeMultiplier
}

[System.Serializable]
public class Quests
{
    //this is my Quest system class hehe
    public string questName;
    public string questDescription;

    public RewAndGoal goalType;
    public int goalAmount;
    private bool goalMet;

    public RewAndGoal rewardType;
    public float rewardAmount;

    
    public int reqAntAmount;



}
