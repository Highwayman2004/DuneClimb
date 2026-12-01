using UnityEngine;

public class LootCollector : MonoBehaviour
{
    [SerializeField] float collectRadius;
    [SerializeField] UpgradeSO collectUpgrade;

    void Update()
    {
        LootManager.Instance.CollectNearby(transform.position, collectRadius * (1 + collectUpgrade.Value));
    }
}
