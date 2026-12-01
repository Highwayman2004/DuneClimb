using UnityEngine;

[CreateAssetMenu()]
public class UpgradeSO : ScriptableObject
{
    [SerializeField] string key;
    [SerializeField] string upgradeName;
    [SerializeField] Sprite icon;
    [SerializeField] int startingLevel;
    [SerializeField] int[] upgradeCost;
    [SerializeField] float[] upgradeValues;
    [Space]
    [SerializeField] bool useFlatValues;
    [TextArea(2, 5)]
    [SerializeField] string description;

    public string Key => key;
    public string UpgradeName => upgradeName;
    public Sprite Icon => icon;
    public int StartingLevel => startingLevel;
    public int MaxLevel => upgradeCost.Length;
    public bool FullyUpgraded => UpgradeManager.Instance.GetUpgradeLevel(key) >= MaxLevel;
    public int CurrentLevel => UpgradeManager.Instance.GetUpgradeLevel(key);
    public int CurrentCost => FullyUpgraded ? 0 : upgradeCost[CurrentLevel];
    public float Value => CurrentLevel > 0 ? upgradeValues[CurrentLevel - 1] : 0;

    public string GetDescription()
    {
        return string.Format(description, useFlatValues ? Value : Value * 100);
    }
}
