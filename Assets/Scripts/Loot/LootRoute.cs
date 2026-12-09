using System.Collections.Generic;
using UnityEngine;

public static class LootRoute
{
    public struct RoutePoint
    {
        public Vector2 worldPos;
        public bool isFuel;
        public int id;
        public float yaw;
        public int variant;
    }


    struct Path
    {
        public readonly Vector2 start, dir, perp;
        public readonly float length;
        readonly float amplitude, wavelength, ramp, seedOffset;

        public Path(Vector2 start, Vector2 goal, int seed, LootData data)
        {
            this.start = start;
            Vector2 d = goal - start;
            length = d.magnitude;
            dir = length > 0.0001f ? d / length : Vector2.up;
            perp = new Vector2(-dir.y, dir.x);
            amplitude = data.routeAmplitude;
            wavelength = Mathf.Max(1f, data.routeWavelength);
            ramp = Mathf.Max(1f, data.routeRamp);
            seedOffset = 1000f + (seed & 1023) * 7.31f;
        }

        public Vector2 PointAt(float a)
        {
            float env = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(a / ramp))
                      * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((length - a) / ramp));
            float n = Mathf.PerlinNoise(a / wavelength + seedOffset, seedOffset * 0.37f) * 2f - 1f;
            return start + dir * a + perp * (n * amplitude * env);
        }
    }


    static int NonZero(int v) => v == 0 ? 1 : v;
    static int FuelId(int seed, int k) => NonZero(System.HashCode.Combine(seed, k, 31001));
    static int ScrapId(int seed, int k) => NonZero(System.HashCode.Combine(seed, k, 31002));


    static bool Inside(Vector2 p, Vector2 min, Vector2 max) =>
        p.x >= min.x && p.x < max.x && p.y >= min.y && p.y < max.y;


    static IEnumerable<(int k, float a)> FuelStations(Path path, LootData data, float endBuffer)
    {
        float a = Mathf.Max(0f, data.firstFuelDistance);
        float gap = Mathf.Max(1f, data.fuelGapStart);
        float gapMax = Mathf.Max(gap, data.fuelGapMax);
        int k = 0;

        while (a < path.length - endBuffer)
        {
            yield return (k, a);
            a += gap;
            gap = Mathf.Min(gap + Mathf.Max(0f, data.fuelGapGrowth), gapMax);
            k++;
        }
    }

    public static IEnumerable<RoutePoint> PointsInChunk(Vector2 coord, int chunkSize, int seed, LootData data,
        Vector2 startPos, Vector2 goalPos, float firstScrapDist, float goalClear)
    {
        Path path = new Path(startPos, goalPos, seed, data);
        if (path.length < 1f) yield break;

        float h = chunkSize * 0.5f;
        Vector2 centre = coord * chunkSize;
        Vector2 min = centre - Vector2.one * h;
        Vector2 max = centre + Vector2.one * h;


        float reach = h * 1.4143f + data.routeAmplitude + data.sideJitter + 1f;
        float lateral = Vector2.Dot(centre - path.start, path.perp);
        if (Mathf.Abs(lateral) > reach) yield break;
        float aCentre = Vector2.Dot(centre - path.start, path.dir);


        float aLo = Mathf.Max(aCentre - reach, firstScrapDist);
        float aHi = Mathf.Min(aCentre + reach, path.length);
        int k0 = Mathf.Max(0, Mathf.CeilToInt((aLo - firstScrapDist) / data.spacing) - 1);
        int k1 = Mathf.FloorToInt((aHi - firstScrapDist) / data.spacing) + 1;

        for (int k = k0; k <= k1; k++)
        {
            var rng = new System.Random(System.HashCode.Combine(seed, k, 31002));
            float side = (float)rng.NextDouble() * 2f - 1f;
            float jitter = (float)rng.NextDouble() * 2f - 1f;
            float yaw = (float)rng.NextDouble() * 360f;
            int variant = rng.Next();

            float a = Mathf.Max(firstScrapDist, firstScrapDist + (k + jitter * data.alongJitter) * data.spacing);
            if (a > path.length) continue;

            Vector2 p = path.PointAt(a) + path.perp * (side * data.sideJitter);
            if (!Inside(p, min, max)) continue;

            yield return new RoutePoint
            {
                worldPos = p,
                isFuel = false,
                id = ScrapId(seed, k),
                yaw = yaw,
                variant = variant
            };
        }


        foreach (var (k, a) in FuelStations(path, data, goalClear + data.spacing * 2f))
        {
            if (a < aCentre - reach || a > aCentre + reach) continue;

            Vector2 p = path.PointAt(a);
            if (!Inside(p, min, max)) continue;

            var rng = new System.Random(System.HashCode.Combine(seed, k, 31001));
            yield return new RoutePoint
            {
                worldPos = p,
                isFuel = true,
                id = FuelId(seed, k),
                yaw = (float)rng.NextDouble() * 360f,
                variant = rng.Next()
            };
        }
    }


    public static bool TryGetRouteDirection(Vector2 startPos, Vector2 goalPos, int seed, LootData data,
        float firstScrapDist, out Vector2 direction)
    {
        direction = default;
        if (data == null) return false;

        Path path = new Path(startPos, goalPos, seed, data);
        if (path.length < 1f) return false;

        Vector2 d = path.PointAt(Mathf.Min(firstScrapDist, path.length)) - startPos;
        if (d.sqrMagnitude < 0.0001f) return false;

        direction = d.normalized;
        return true;
    }

    public static bool TryGetNearestFuelNode(Vector2 worldXZ, int seed, LootData data, Vector2 startPos,
        Vector2 goalPos, float goalClear, float uniformScale, out Vector2 resultWorldXZ)
    {
        resultWorldXZ = default;
        if (data == null) return false;

        Path path = new Path(startPos, goalPos, seed, data);
        if (path.length < 1f) return false;

        Vector2 p = worldXZ / uniformScale;
        float best = float.MaxValue;
        bool found = false;

        foreach (var (k, a) in FuelStations(path, data, goalClear + data.spacing * 2f))
        {
            if (LootManager.Instance != null && LootManager.Instance.IsCollected(FuelId(seed, k))) continue;

            Vector2 n = path.PointAt(a);
            float d = (n - p).sqrMagnitude;
            if (d < best) { best = d; resultWorldXZ = n * uniformScale; found = true; }
        }
        return found;
    }
}
