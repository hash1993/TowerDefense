using UnityEngine;
using System.Collections.Generic;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    public TurretBlueprint[] blueprints; // ?? Make sure all your turret blueprints are assigned in inspector

    void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("More than one BuildManager in scene!");
            return;
        }
        instance = this;
    }

    public GameObject buildEffect;
    public GameObject sellEffect;

    private TurretBlueprint turretToBuild;
    private Node selectedNode;

    public NodeUI nodeUI;

    public bool CanBuild { get { return turretToBuild != null; } }
    public bool HasMoney { get { return PlayerStats.Money >= turretToBuild.cost; } }

    public void SelectNode(Node node)
    {
        if (selectedNode == node)
        {
            DeselectNode();
            return;
        }

        selectedNode = node;
        turretToBuild = null;

        nodeUI.SetTarget(node);
    }

    public void DeselectNode()
    {
        selectedNode = null;
        nodeUI.Hide();
    }

    public void SelectTurretToBuild(TurretBlueprint turret)
    {
        if (IsTurretUnlocked(turret))
        {
            turretToBuild = turret;
            DeselectNode();
        }
        else
        {
            Debug.Log("Turret is not unlocked.");
        }
    }

    public TurretBlueprint GetTurretToBuild()
    {
        return turretToBuild;
    }
    public TurretBlueprint GetBlueprintByIndex(int index)
    {
        foreach (var bp in blueprints)
        {
            if (bp.index == index)
                return bp;
        }
        return null;
    }
    public bool IsTurretUnlocked(TurretBlueprint turret)
    {
        // Load the unlocked turrets indexes from PlayerPrefs
        string unlockedIndexesString = PlayerPrefs.GetString("UnlockedTurrets", "");
        if (!string.IsNullOrEmpty(unlockedIndexesString))
        {
            // Split the string to get individual indexes
            string[] indexes = unlockedIndexesString.Split(',');

            // Convert each index to int and check if it matches the turret's index
            foreach (var indexStr in indexes)
            {
                if (int.TryParse(indexStr, out int index) && index == turret.index)
                {
                    return true; // Turret is unlocked
                }
            }
        }
        return false; // Turret is locked
    }

}
