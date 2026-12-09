using UnityEngine;

[CreateAssetMenu]
public class LootData : ScriptableObject
{
    [Header("Prefabs")]
    public GameObject[] scrapPrefabs;
    public GameObject[] fuelPrefabs;
    public GameObject goalPrefab;


    [Header("Route layout")]
    public float routeAmplitude = 60f;
    public float routeWavelength = 200f;
    public float routeRamp = 120f;


    [Header("Scrap along route")]
    public float spacing = 14f;
    public float sideJitter = 4f;
    [Range(0, 1)] public float alongJitter = 0.3f;



    [Header("Fuel placement")]
    public float firstFuelDistance = 40f;
    public float fuelGapStart = 80f;
    public float fuelGapGrowth = 10f;
    public float fuelGapMax = 200f;


    [Header("Placement")]
    public float lootRadius = 1.5f;
    public float maxSlope = 35f;
    public float heightOffset = 0.5f;
    public float scrapHeightOffset = 0.1f;
    public float fuelHeightOffset = 0.3f;


    [Header("Around the player start (world units)")]
    public float startClearRadius = 15f;
    public float starterDistance = 25f;
}
