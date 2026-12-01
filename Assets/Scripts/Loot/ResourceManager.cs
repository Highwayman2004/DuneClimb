using System;
using TMPro;
using UnityEngine;

public class ResourceManager : Singleton<ResourceManager>
{
    [SerializeField] int startingResources;

    public int Resources => DataManager.Instance.Data.scrap;

    public event Action OnResourceChange;

    void Start()
    {
        if (DataManager.Instance.Data.scrap <= 0)
            DataManager.Instance.Data.scrap = startingResources;
    }

    public void AddResources(int amount)
    {
        DataManager.Instance.Data.scrap += amount;
        OnResourceChange?.Invoke();
    }

    public void RemoveResources(int amount)
    {
        DataManager.Instance.Data.scrap -= amount;
        OnResourceChange?.Invoke();
    }

    public bool HasEnoughResources(int amount)
    {
        return DataManager.Instance.Data.scrap >= amount;
    }
}
