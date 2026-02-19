using UnityEngine;
using System;

public enum reqType
{
     //types
     Ants,
     Worker,
     Drones,
     Warrior,
     Aphid
}


[System.Serializable]
public class Upgrade
{

    public string id;

    public string name;
    public string description;
    public Sprite icon;
    public reqType requirementType;
    public int reqNum;
    public float multiplier = 1f;
    public int cost;
    public bool purchased;
    









}
