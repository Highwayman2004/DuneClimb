using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class UpgradeOption : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] GameObject selectMarker;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text costText;
    [SerializeField] TMP_Text levelText;

    UpgradeSO upgrade;

    public void SetUpgrade(UpgradeSO upgrade)
    {
        this.upgrade = upgrade;
        icon.sprite = upgrade.Icon;
        nameText.text = upgrade.UpgradeName;
        UpdateVisuals();
    }

    public void OnPointerClick(PointerEventData data)
    {
        if (upgrade.FullyUpgraded)
            return;

        if (!ResourceManager.Instance.HasEnoughResources(upgrade.CurrentCost))
            return;

        ResourceManager.Instance.RemoveResources(upgrade.CurrentCost);
        UpgradeManager.Instance.Upgrade(upgrade.Key);
        UpdateVisuals();
    }

    public void OnPointerEnter(PointerEventData data)
    {
        selectMarker.SetActive(true);
    }

    public void OnPointerExit(PointerEventData data)
    {
        selectMarker.SetActive(false);
    }

    void UpdateVisuals()
    {
        descriptionText.text = upgrade.GetDescription();
        costText.text = upgrade.FullyUpgraded ? "MAX" : upgrade.CurrentCost.ToString();
        levelText.text = $"LVL {upgrade.CurrentLevel}/{upgrade.MaxLevel}";
    }
}
