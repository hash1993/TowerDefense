using UnityEngine;

[System.Serializable]
public class TurretBlueprint
{
    public string name;
    public GameObject prefab;           // Base turret prefab
    public GameObject upgradedPrefab;   // Upgraded turret prefab
    public int cost;
    public int upgradeCost;
    public int index;                   // Unique index for PlayerPrefs
    public bool isUnlocked;

    public int GetSellAmount()
    {
        return cost / 2;
    }
}
