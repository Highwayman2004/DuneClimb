using UnityEngine;

public class UpgradeScreen : MonoBehaviour
{
    [SerializeField] UpgradeOption[] options;

    void Start()
    {
        SetUpgrades();
    }

    void SetUpgrades()
    {
        var upgrades = UpgradeManager.Instance.GetUpgradeList();

        for (int i = 0; i < options.Length; i++)
            options[i].SetUpgrade(upgrades[i]);
    }
}
