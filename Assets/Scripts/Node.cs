using UnityEngine;

public class Node : MonoBehaviour
{
    public Color hoverColor;
    public Vector3 positionOffset;

    [HideInInspector] public GameObject turret;
    [HideInInspector] public TurretBlueprint turretBlueprint;
    [HideInInspector] public bool isUpgraded = false;

    private Renderer rend;
    private Color startColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        startColor = rend.material.color;
    }

    public Vector3 GetBuildPosition()
    {
        return transform.position + positionOffset;
    }

    void OnMouseDown()
    {
        if (turret != null)
        {
            BuildManager.instance.SelectNode(this);
            return;
        }

        if (!BuildManager.instance.CanBuild)
            return;

        BuildTurret(BuildManager.instance.GetTurretToBuild());
    }

    public void BuildTurret(TurretBlueprint blueprint)
    {
        if (blueprint == null)
        {
            Debug.LogError("No blueprint passed to BuildTurret!");
            return;
        }

        int currentLevel = PlayerPrefs.GetInt($"TurretLevel_{blueprint.index}", 1);

        GameObject prefabToBuild = blueprint.prefab;

        // Agar upgrade ho gaya hai aur upgradedPrefab assign hai to use karo
        if (currentLevel > 1 && blueprint.upgradedPrefab != null)
        {
            prefabToBuild = blueprint.upgradedPrefab;
        }

        if (prefabToBuild == null)
        {
            Debug.LogError("No prefab assigned for turret build!");
            return;
        }

        GameObject _turret = (GameObject)Instantiate(prefabToBuild, GetBuildPosition(), Quaternion.identity);
        turret = _turret;

        Turret t = turret.GetComponent<Turret>();
        if (t != null)
        {
            t.turretIndex = blueprint.index;
        }

        isUpgraded = currentLevel > 1;
    }


    public void UpgradeTurret()
    {
        if (isUpgraded)
        {
            Debug.Log("Turret already upgraded!");
            return;
        }

        if (turret != null && turretBlueprint.upgradedPrefab != null)
        {
            Vector3 pos = turret.transform.position;
            Quaternion rot = turret.transform.rotation;

            Destroy(turret);

            GameObject newTurret = Instantiate(turretBlueprint.upgradedPrefab, pos, rot);
            turret = newTurret;

            Turret t = turret.GetComponent<Turret>();
            if (t != null)
            {
                t.turretIndex = turretBlueprint.index;
            }

            isUpgraded = true;
        }
    }


    public void SellTurret()
    {
        PlayerStats.Money += turretBlueprint.GetSellAmount();

        Destroy(turret);
        turretBlueprint = null;
    }

    void OnMouseEnter()
    {
        if (!BuildManager.instance.CanBuild)
            return;

        rend.material.color = hoverColor;
    }

    void OnMouseExit()
    {
        rend.material.color = startColor;
    }
}
