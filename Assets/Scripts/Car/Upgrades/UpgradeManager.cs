using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : Singleton<UpgradeManager>
{
    [SerializeField] UpgradeSO[] upgradeList;

    Dictionary<string, UpgradeSO> upgrades = new();


    void Start()
    {
        foreach(var upgrade in upgradeList)
        {
            if(!DataManager.Instance.Data.upgradeLevels.ContainsKey(upgrade.Key))
                DataManager.Instance.Data.upgradeLevels.Add(upgrade.Key, upgrade.StartingLevel);

            upgrades.Add(upgrade.Key, upgrade);
        }
    }

    public int GetUpgradeLevel(string key)
    {
        return DataManager.Instance.Data.upgradeLevels[key];
    }

    public void Upgrade(string key)
    {
        DataManager.Instance.Data.upgradeLevels[key] += 1;

        AudioManager.PlaySound("upgrade");
    }

    public List<UpgradeSO> GetUpgradeList()
    {
        return new(upgradeList);
    }
}
