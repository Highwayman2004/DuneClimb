using TMPro;
using UnityEngine;

public class ResourceManager : Singleton<ResourceManager>
{
    [SerializeField] int resources;
    [SerializeField] TMP_Text resourceText;

    void Start()
    {
        UpdateVisuals();
    }

    public void AddResources(int amount)
    {
        resources += amount;
        UpdateVisuals();
    }

    public void RemoveResources(int amount)
    {
        resources -= amount;
        UpdateVisuals();
    }

    public bool HasEnoughResources(int amount)
    {
        return resources >= amount;
    }

    void UpdateVisuals()
    {
        resourceText.text = resources.ToString();
    }
}
