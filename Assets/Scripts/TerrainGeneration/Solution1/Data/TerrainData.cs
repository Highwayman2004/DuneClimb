using UnityEngine;

[CreateAssetMenu]
public class TerrainData : UpdatableData
{
    public float uniformScale = 2.5f;
    public float meshHeighMultiplier;
    public AnimationCurve meshHeightCurve;


    [Header("Player start area (chunk units; world = x uniformScale)")]
    public Vector2 startPosition = Vector2.zero;
    public float startFlatRadius = 30f;
    public float startBlendWidth = 40f;
    public float startClearRadius = 55f;


    [Header("Goal (end condition)")]
    public float goalDistance = 3000f;
    public bool randomGoalDirection = true;
    public float goalAngle = 0f;
    public float goalFlatRadius = 20f;
    public float goalBlendWidth = 30f;
    public float goalClearRadius = 30f;


    public Vector2 GetGoalPosition(int seed)
    {
        float angle = goalAngle;
        if (randomGoalDirection)
            angle = (float)new System.Random(System.HashCode.Combine(seed, 424242)).NextDouble() * 360f;

        float rad = angle * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
        return startPosition + dir * (goalDistance / uniformScale);
    }
}
