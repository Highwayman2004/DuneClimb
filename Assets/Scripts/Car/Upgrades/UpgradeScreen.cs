using TMPro;
using UnityEngine;

public class UpgradeScreen : MonoBehaviour
{
    [SerializeField] UpgradeOption[] options;
    [SerializeField] TMP_Text resourceText;

    void Start()
    {
        SetUpgrades();

        ResourceManager.Instance.OnResourceChange += UpdateVisuals;
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        resourceText.text = ResourceManager.Instance.Resources.ToString();
    }

    void SetUpgrades()
    {
        var upgrades = UpgradeManager.Instance.GetUpgradeList();

        for (int i = 0; i < options.Length; i++)
            options[i].SetUpgrade(upgrades[i]);
    }

    void OnDestroy()
    {
        if (ResourceManager.Instance != null)
            ResourceManager.Instance.OnResourceChange -= UpdateVisuals;
    }
}
