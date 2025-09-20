using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    public TurretBlueprint[] turrets;
    public Button[] buttons;

    BuildManager buildManager;

    void Start()
    {
        buildManager = BuildManager.instance;

        for (int i = 0; i < turrets.Length; i++)
        {
            DisableButtonIfLocked(turrets[i], buttons[i]);
        }
    }

    void DisableButtonIfLocked(TurretBlueprint turret, Button button)
    {
        if (!buildManager.IsTurretUnlocked(turret))
        {
            button.interactable = false;
        }
    }

    public void SelectTurret(int index)
    {
        if (index < 0 || index >= turrets.Length)
        {
            Debug.LogWarning("Invalid turret index");
            return;
        }
        Debug.Log($"{turrets[index].name} Selected");
        buildManager.SelectTurretToBuild(turrets[index]);
    }
}
