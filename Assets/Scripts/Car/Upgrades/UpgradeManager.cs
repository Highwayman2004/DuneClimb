using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : Singleton<UpgradeManager>
{
    [SerializeField] UpgradeSO[] upgradeList;

    Dictionary<string, int> upgradeAmount = new();
    Dictionary<string, UpgradeSO> upgrades = new();


    void Awake()
    {
        foreach(var upgrade in upgradeList)
        {
            upgradeAmount.Add(upgrade.Key, upgrade.StartingLevel);
            upgrades.Add(upgrade.Key, upgrade);
        }
    }

    public int GetUpgradeLevel(string key)
    {
        return upgradeAmount[key];
    }

    public void Upgrade(string key)
    {
        upgradeAmount[key]++;
    }

    public List<UpgradeSO> GetUpgradeList()
    {
        return new(upgradeList);
    }
}
