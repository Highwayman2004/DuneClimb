using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class UpgradeOption : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] GameObject selectMarker;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text costText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] GameObject clickMarker;
    [SerializeField] float clickCooldown;

    UpgradeSO upgrade;
    Coroutine clickCoroutine = null;

    float lastClick = 0;

    public void SetUpgrade(UpgradeSO upgrade)
    {
        this.upgrade = upgrade;
        icon.sprite = upgrade.Icon;
        nameText.text = upgrade.UpgradeName;
        UpdateVisuals();
    }

    public void OnPointerClick(PointerEventData data)
    {

    }

    public void OnPointerEnter(PointerEventData data)
    {
        selectMarker.SetActive(true);

        if (Time.time - lastClick < clickCooldown)
            return;

        if (upgrade.FullyUpgraded)
            return;

        if (!ResourceManager.Instance.HasEnoughResources(upgrade.CurrentCost))
            return;

        ResourceManager.Instance.RemoveResources(upgrade.CurrentCost);
        UpgradeManager.Instance.Upgrade(upgrade.Key);
        UpdateVisuals();

        lastClick = Time.time;

        if (clickCoroutine != null)
            StopCoroutine(clickCoroutine);

        clickCoroutine = StartCoroutine(ClickAnimation());
    }

    IEnumerator ClickAnimation()
    {
        clickMarker.SetActive(true);
        yield return new WaitForSeconds(0.35f);
        clickMarker.SetActive(false);
    }

    public void OnPointerExit(PointerEventData data)
    {
        selectMarker.SetActive(false);
    }

    void UpdateVisuals()
    {
        descriptionText.text = upgrade.GetDescription();
        costText.text = upgrade.FullyUpgraded ? "MAX " : $"{upgrade.CurrentCost} <sprite name=\"scrap\", tint>";
        levelText.text = $"LVL {upgrade.CurrentLevel}/{upgrade.MaxLevel}";
    }
}
