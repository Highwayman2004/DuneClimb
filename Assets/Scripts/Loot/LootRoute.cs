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


    /*struct Axis
    {
        readonly float g0, growth, gapCap, bCap;
        readonly int nCap;

        public Axis(LootData d, int chunkSize)
        {
            g0 = d.cellSizeInChunks * chunkSize;
            growth = g0 * Mathf.Max(0f, d.cellGrowth);
            float maxCell = Mathf.Max(d.maxCellSizeInChunks, d.cellSizeInChunks) * chunkSize;
            nCap = growth > 0f ? Mathf.Max(0, Mathf.FloorToInt((maxCell - g0) / growth)) : 0;
            gapCap = g0 + growth * nCap;
            bCap = g0 * nCap + growth * nCap * (nCap - 1) * 0.5f;
        }

        float B(int n) => n <= nCap
            ? g0 * n + growth * n * (n - 1) * 0.5f
            : bCap + (n - nCap) * gapCap;

        public void Cell(int i, out float lo, out float hi)
        {
            if (i >= 0) { lo = B(i); hi = B(i + 1); }
            else { lo = -B(-i); hi = -B(-i - 1); }
        }

        int IndexPositive(float v)
        {
            if (v >= bCap) return nCap + Mathf.FloorToInt((v - bCap) / gapCap);
            float k = g0 - growth * 0.5f;
            return Mathf.FloorToInt((-k + Mathf.Sqrt(k * k + 2f * growth * v)) / growth);
        }

        public int Index(float v) => v >= 0f ? IndexPositive(v) : -1 - IndexPositive(-v);
    }*/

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
    //public static int NodeId(int seed, int cx, int cy) => NonZero(System.HashCode.Combine(seed, cx, cy, 999));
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

    /*static Vector2 NodePos(int seed, int cx, int cy, Axis axis)
    {
        var rng = new System.Random(System.HashCode.Combine(seed, cx, cy, 1234));
        axis.Cell(cx, out float xl, out float xh);
        axis.Cell(cy, out float yl, out float yh);
        return new Vector2(Mathf.Lerp(xl, xh, 0.15f + 0.7f * (float)rng.NextDouble()),
                           Mathf.Lerp(yl, yh, 0.15f + 0.7f * (float)rng.NextDouble()));
    }


    public static bool NodeHasFuel(int seed, int cx, int cy, float chance)
    {
        var rng = new System.Random(System.HashCode.Combine(seed, cx, cy, 777));
        return rng.NextDouble() < chance;
    }

    static bool EdgeExists(int seed, int cx, int cy, int dir, float chance)
    {
        var rng = new System.Random(System.HashCode.Combine(seed, cx, cy, dir, 555));
        return rng.NextDouble() < chance;
    }


    static bool Inside(Vector2 p, Vector2 min, Vector2 max) =>
        p.x >= min.x && p.x < max.x && p.y >= min.y && p.y < max.y;*/


    /*public static IEnumerable<RoutePoint> PointsInChunk(Vector2 coord, int chunkSize, int seed, LootData data, Vector2 startPos, float startMinDist)
    {
        Axis axis = new Axis(data, chunkSize);
        Vector2 centre = coord * chunkSize;
        Vector2 min = centre - Vector2.one * (chunkSize * 0.5f);
        Vector2 max = centre + Vector2.one * (chunkSize * 0.5f);

        foreach (RoutePoint sp in StarterPoints(startPos, startMinDist, seed, data, axis, min, max))
            yield return sp;

        int x0 = axis.Index(min.x) - 1, x1 = axis.Index(max.x) + 1;
        int y0 = axis.Index(min.y) - 1, y1 = axis.Index(max.y) + 1;

        for (int cy = y0; cy <= y1; cy++)
            for (int cx = x0; cx <= x1; cx++)
            {
                Vector2 a = NodePos(seed, cx, cy, axis);

                if (Inside(a, min, max) && NodeHasFuel(seed, cx, cy, data.nodeFuelChance))
                {
                    var nrng = new System.Random(System.HashCode.Combine(seed, cx, cy, 4242));
                    yield return new RoutePoint
                    {
                        worldPos = a,
                        isFuel = true,
                        id = NodeId(seed, cx, cy),
                        yaw = (float)nrng.NextDouble() * 360f,
                        variant = nrng.Next()
                    };
                }

                for (int dir = 0; dir < 2; dir++)
                {
                    if (!EdgeExists(seed, cx, cy, dir, data.edgeChance)) continue;

                    Vector2 b = NodePos(seed, cx + (dir == 0 ? 1 : 0), cy + (dir == 1 ? 1 : 0), axis);
                    Vector2 along = (b - a).normalized;
                    Vector2 perp = new Vector2(-along.y, along.x);

                    var rng = new System.Random(System.HashCode.Combine(seed, cx, cy, dir, 31337));
                    Vector2 ctrl = (a + b) * 0.5f + perp * ((float)rng.NextDouble() * 2f - 1f) * data.pathWobble * 2f;

                    int count = Mathf.Max(2, Mathf.CeilToInt((b - a).magnitude * 1.1f / data.spacing));
                    for (int k = 1; k < count; k++)
                    {
                        float side = (float)rng.NextDouble() * 2f - 1f;
                        float jitter = (float)rng.NextDouble() * 2f - 1f;
                        float yaw = (float)rng.NextDouble() * 360f;
                        int variant = rng.Next();

                        float t = (k + jitter * data.alongJitter) / count;
                        float u = 1f - t;
                        Vector2 p = u * u * a + 2f * u * t * ctrl + t * t * b + perp * side * data.sideJitter;

                        if (!Inside(p, min, max)) continue;
                        yield return new RoutePoint
                        {
                            worldPos = p,
                            isFuel = false,
                            yaw = yaw,
                            variant = variant,
                            id = NonZero(System.HashCode.Combine(seed, cx, cy, dir, k))
                        };
                    }
                }
            }
    }*/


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


    /*public static bool TryGetNearestFuelNode(Vector2 worldXZ, int seed, LootData data, int chunkSize,
        float uniformScale, out Vector2 resultWorldXZ)
    {
        resultWorldXZ = default;
        if (data == null) return false;

        Axis axis = new Axis(data, chunkSize);
        Vector2 p = worldXZ / uniformScale;
        int cx0 = axis.Index(p.x), cy0 = axis.Index(p.y);

        float best = float.MaxValue;
        bool found = false;
        for (int cy = cy0 - 3; cy <= cy0 + 3; cy++)
            for (int cx = cx0 - 3; cx <= cx0 + 3; cx++)
            {
                if (!NodeHasFuel(seed, cx, cy, data.nodeFuelChance)) continue;
                if (LootManager.Instance != null && LootManager.Instance.IsCollected(NodeId(seed, cx, cy))) continue;

                Vector2 n = NodePos(seed, cx, cy, axis);
                float d = (n - p).sqrMagnitude;
                if (d < best) { best = d; resultWorldXZ = n * uniformScale; found = true; }
            }
        return found;
    }*/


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


    //static IEnumerable<RoutePoint> StarterPoints(Vector2 start, float minDist, int seed, LootData data,
    //Axis axis, Vector2 min, Vector2 max)
    //{
    //    if (data.starterScrapCount <= 0) yield break;

    //    /*int cx0 = axis.Index(start.x), cy0 = axis.Index(start.y);
    //    float best = float.MaxValue;
    //    Vector2 target = default;
    //    bool found = false;

    //    for (int cy = cy0 - 3; cy <= cy0 + 3; cy++)
    //        for (int cx = cx0 - 3; cx <= cx0 + 3; cx++)
    //        {
    //            if (!NodeHasFuel(seed, cx, cy, data.nodeFuelChance)) continue;
    //            Vector2 n = NodePos(seed, cx, cy, axis);
    //            float d = (n - start).sqrMagnitude;
    //            if (d < best) { best = d; target = n; found = true; }
    //        }
    //    if (!found) yield break;

    //    Vector2 dir = (target - start).normalized;
    //    float distToNode = Mathf.Sqrt(best);*/

    //    if (!TryNearestNode(start, seed, data, axis, out Vector2 target)) yield break;

    //    Vector2 dir = (target - start).normalized;
    //    float distToNode = (target - start).magnitude;

    //    for (int k = 0; k < data.starterScrapCount; k++)
    //    {
    //        float d = minDist + k * data.spacing;
    //        if (d > distToNode - data.spacing) break;

    //        Vector2 p = start + dir * d;
    //        if (!Inside(p, min, max)) continue;

    //        var rng = new System.Random(System.HashCode.Combine(seed, k, 8123));
    //        yield return new RoutePoint
    //        {
    //            worldPos = p,
    //            isFuel = false,
    //            id = NonZero(System.HashCode.Combine(seed, k, 8123, 1)),
    //            yaw = (float)rng.NextDouble() * 360f,
    //            variant = rng.Next()
    //        };
    //    }
    //}


    /*static bool TryNearestNode(Vector2 p, int seed, LootData data, Axis axis, out Vector2 nearest)
    {
        nearest = default;
        int cx0 = axis.Index(p.x), cy0 = axis.Index(p.y);
        float best = float.MaxValue;
        bool found = false;

        for (int cy = cy0 - 3; cy <= cy0 + 3; cy++)
            for (int cx = cx0 - 3; cx <= cx0 + 3; cx++)
            {
                if (!NodeHasFuel(seed, cx, cy, data.nodeFuelChance)) continue;
                Vector2 n = NodePos(seed, cx, cy, axis);
                float d = (n - p).sqrMagnitude;
                if (d < best) { best = d; nearest = n; found = true; }
            }
        return found;
    }*/


    /*public static bool TryGetStarterDirection(Vector2 startChunkUnits, int seed, LootData data,
    int chunkSize, out Vector2 direction)
    {
        direction = default;
        if (data == null) return false;

        Axis axis = new Axis(data, chunkSize);
        if (!TryNearestNode(startChunkUnits, seed, data, axis, out Vector2 node)) return false;

        direction = (node - startChunkUnits).normalized;
        return true;
    }*/
}
