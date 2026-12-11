using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] Transform car;
    [SerializeField] Rigidbody carBody;
    [SerializeField] MapGenerator mapGenerator;
    [SerializeField] SpawningData spawningData;
    [SerializeField] float fallbackYaw;
    [SerializeField] float yawOffset;
    [SerializeField] float dropHeight = 0.5f;
    [SerializeField] float timeout = 15f;
    [SerializeField] float lootWait = 3f;


    Vector3 startPoint;
    Vector3 groundPoint;
    float timer;
    float lootTimer;
    bool groundFound;
    bool warned;
    bool placed;


    void Start()
    {
        if (mapGenerator == null) mapGenerator = FindAnyObjectByType<MapGenerator>();
        startPoint = mapGenerator.GetStartPoint();

        carBody.isKinematic = true;
        car.SetPositionAndRotation(startPoint + Vector3.up * 5f, Quaternion.Euler(0, fallbackYaw, 0));
    }


    void FixedUpdate()
    {
        if (placed) return;
        timer += Time.fixedDeltaTime;

        if (!groundFound)
        {
            /*RaycastHit[] hits = Physics.RaycastAll(startPoint + Vector3.up * 500f, Vector3.down,
                1000f, ~0, QueryTriggerInteraction.Ignore);*/
            RaycastHit[] hits = Physics.RaycastAll(startPoint + Vector3.up * 500f, Vector3.down,
            1000f, ~0, QueryTriggerInteraction.Ignore);

            foreach (RaycastHit h in hits)
            {
                if (h.collider.name != "Terrain Chunk") continue;

                Vector3 p = h.point;
                if (Mathf.Abs(p.x - startPoint.x) > 2f || Mathf.Abs(p.z - startPoint.z) > 2f) continue;
                if (Mathf.Abs(p.y - startPoint.y) > 2f) continue;

                groundPoint = h.point;
                groundFound = true;
                break;
            }

            if (!groundFound && timer > timeout && !warned)
            {
                warned = true;
                Debug.LogWarning("Start collider still not ready; holding the car.");
            }
            return;
        }

        lootTimer += Time.fixedDeltaTime;
        if (HasScrap() || lootTimer >= lootWait)
            Release();
    }

    bool HasScrap() =>
    LootManager.Instance != null && LootManager.Instance.GetLoot(l => l is Scrap).Count > 0;


    Quaternion ChooseRotation()
    {
        Loot nearest = null;
        float best = float.MaxValue;
        if (LootManager.Instance != null)
        {
            foreach (Loot l in LootManager.Instance.GetLoot(l => l is Scrap))
            {
                Vector3 d = l.transform.position - groundPoint;
                d.y = 0f;
                float m = d.sqrMagnitude;
                if (m < best) { best = m; nearest = l; }
            }
        }
        if (nearest != null)
            return FaceTowards(nearest.transform.position - groundPoint);

        LootData lootData = spawningData != null ? spawningData.lootData : null;
        if (lootData != null)
        {
            TerrainData td = mapGenerator.terrainData;
            int seed = mapGenerator.noiseData.seed;
            float firstDist = Mathf.Max(lootData.starterDistance, lootData.startClearRadius + 3f) / td.uniformScale;

            if (LootRoute.TryGetRouteDirection(td.startPosition, td.GetGoalPosition(seed), seed, lootData,
                    firstDist, out Vector2 dir))
                return FaceTowards(new Vector3(dir.x, 0f, dir.y));
        }

        return Quaternion.Euler(0f, fallbackYaw, 0f);
    }


    Quaternion FaceTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return Quaternion.Euler(0f, fallbackYaw, 0f);
        return Quaternion.LookRotation(direction.normalized) * Quaternion.Euler(0f, yawOffset, 0f);
    }

    void Release()
    {
        if(!groundFound) return;
        car.SetPositionAndRotation(groundPoint + Vector3.up * dropHeight, ChooseRotation());
        carBody.linearVelocity = Vector3.zero;
        carBody.angularVelocity = Vector3.zero;
        carBody.isKinematic = false;
        placed = true;
        enabled = false;
    }
}
