using System.Collections;
using UnityEngine;

public class FuelController : Singleton<FuelController>
{
    [SerializeField] float maxFuel;
    [SerializeField] float minFuelUse;
    [SerializeField] float maxFuelUse;
    [SerializeField] float maxUseSpeed;
    [SerializeField] Transform Needle;
    [SerializeField] UpgradeSO maxFuelUpgrade;

    [SerializeField] float fullFuelAngle = -45f;
    [SerializeField] float emptyFuelAngle = -135f;

    [Header("Low Fuel Warning")]
    [SerializeField] float lowFuelThreshold = 0.15f;
    [SerializeField] float fuelWarningInterval = 5f;

    private float nextFuelWarningTime;

    float fuel;
    Quaternion initialNeedleRotation;

    bool stopped = false;

    public bool HasFuel => fuel > 0;

    void Start()
    {
        maxFuel *= (1 + maxFuelUpgrade.Value);

        fuel = maxFuel;
        initialNeedleRotation = Needle.localRotation;
        UpdateVisuals();
    }

    public void UseFuel(float speed)
    {
        if (stopped)
            return;

        fuel -= Mathf.Lerp(
            minFuelUse,
            maxFuelUse,
            Mathf.InverseLerp(0, maxUseSpeed, speed)
        ) * Time.deltaTime;

        UpdateVisuals();

        if(fuel <= 0)
        {
            stopped = true;
            StartCoroutine(FinishRun());
        }

        UpdateFuelWarning();
    }

    IEnumerator FinishRun()
    {
        AudioManager.PlaySound("fuel_empty");

        yield return new WaitForSeconds(2f);
        SceneLoader.Instance.LoadScene();
    }

    public void Refill(float amount)
    {
        fuel = Mathf.Min(fuel + amount, maxFuel);
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        float fuelPercent = maxFuel > 0
            ? Mathf.Clamp01(fuel / maxFuel)
            : 0f;

        float angle = Mathf.Lerp(
            emptyFuelAngle,
            fullFuelAngle,
            fuelPercent
        );

        Needle.localRotation = Quaternion.Euler(0, 0, angle);
    }

    void UpdateFuelWarning()
    {
        if (fuel <= 0 || maxFuel <= 0)
            return;

        float fuelPercent = fuel / maxFuel;

        if (fuelPercent > lowFuelThreshold)
        {
            nextFuelWarningTime = 0f;
            return;
        }

        if (Time.time >= nextFuelWarningTime)
        {
            AudioManager.PlaySound("fuel_warning");

            nextFuelWarningTime =
                Time.time + fuelWarningInterval;
        }
    }
}