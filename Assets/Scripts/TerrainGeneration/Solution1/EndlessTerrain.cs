using System.Collections.Generic;
using UnityEngine;

public class EndlessTerrain : MonoBehaviour
{
    const float viewerMoveThreshold = 25f;
    const float sqrViewerMoveThreshold = viewerMoveThreshold * viewerMoveThreshold;
    const float colliderGenerationDistanceThreshold = 5;

    public int colliderLODIndex;
    public LODInfo[] detailLevels;
    public static float maxViewDist;
    public Transform viewer;
    public Material material;

    public SpawningData spawningData;
    public int spawningLODIndex = 1;

    public static Vector2 viewerPosition;
    Vector2 oldViewerPosition;
    static MapGenerator mapGenerator;
    int chunkSize;
    int chunksVisibleInViewDistance;

    [Header("Loot")]
    public float lootSpawnDistance = 150f;
    public float lootDespawnDistance = 200f;
    static float lootSpawnDist, lootDespawnDist, sqrLootSpawnDist;


    Dictionary<Vector2, TerrainChunk> terrainChunkDictionary = 
        new Dictionary<Vector2, TerrainChunk>();

    static List<TerrainChunk> visibleTerrainChunks = new List<TerrainChunk>();

    private void Start()
    {
        visibleTerrainChunks.Clear();
        mapGenerator = FindAnyObjectByType<MapGenerator>();
        maxViewDist = detailLevels[detailLevels.Length - 1].visibleDistanceThreshold;
        float s = mapGenerator.terrainData.uniformScale;
        lootSpawnDist = Mathf.Min(lootSpawnDistance / s, maxViewDist);
        //lootDespawnDist = Mathf.Min(lootDespawnDistance, lootDespawnDistance + 10f);
        lootDespawnDist = Mathf.Min(Mathf.Max(lootDespawnDistance, lootSpawnDistance + 10f) / s, maxViewDist);
        //sqrLootSpawnDist = lootSpawnDist * lootDespawnDist;
        sqrLootSpawnDist = Mathf.Pow(lootSpawnDist, 2);
        //sqrLootSpawnDist = Mathf.Pow(lootSpawnDist, lootSpawnDist);
        chunkSize = MapGenerator.mapChunkSize - 1;
        chunksVisibleInViewDistance = Mathf.RoundToInt(maxViewDist / chunkSize);

        UpdateVisibleChunks();
    }

    private void Update()
    {
        viewerPosition = new Vector2(viewer.position.x, viewer.position.z) / mapGenerator.terrainData.uniformScale;

        if(viewerPosition != oldViewerPosition || Time.timeSinceLevelLoad < 20f)
        {
            foreach(TerrainChunk chunk in visibleTerrainChunks)
            {
                chunk.UpdateCollisionMesh();
                chunk.UpdateLoot(true);
            }
        }

        if((oldViewerPosition - viewerPosition).sqrMagnitude > sqrViewerMoveThreshold)
        {
            oldViewerPosition = viewerPosition;
            UpdateVisibleChunks();
        }
    }


    void MapDataReceived(MapData mapData)
    {

    }


    void UpdateVisibleChunks()
    {
        HashSet<Vector2> alreadyUpdatedChunkCoords = new HashSet<Vector2>();
        for (int i = visibleTerrainChunks.Count-1; i >= 0; i--)
        {
            alreadyUpdatedChunkCoords.Add(visibleTerrainChunks[i].coord);
            visibleTerrainChunks[i].UpdateTerrainChunk();
        }
        //visibleTerrainChunks.Clear();

        int currentChunkCoordX = Mathf.RoundToInt(viewerPosition.x / chunkSize);
        int currentChunkCoordY = Mathf.RoundToInt(viewerPosition.y / chunkSize);

        for (int yOffset = -chunksVisibleInViewDistance;
            yOffset <= chunksVisibleInViewDistance; yOffset++)
        {
            for (int xOffset = -chunksVisibleInViewDistance;
            xOffset <= chunksVisibleInViewDistance; xOffset++)
            {
                Vector2 viewedChunkCoord = new Vector2(currentChunkCoordX + xOffset, currentChunkCoordY + yOffset);

                /*if(!alreadyUpdatedChunkCoords.Contains(viewedChunkCoord))
                {
                    if (terrainChunkDictionary.ContainsKey(viewedChunkCoord))
                    {
                        terrainChunkDictionary[viewedChunkCoord].UpdateTerrainChunk();
                        if (terrainChunkDictionary[viewedChunkCoord].IsVisible())
                        {
                            visibleTerrainChunks.Add(terrainChunkDictionary[viewedChunkCoord]);
                        }
                    }
                    else
                    {
                        terrainChunkDictionary.Add(viewedChunkCoord, new TerrainChunk(viewedChunkCoord, chunkSize, detailLevels, colliderLODIndex, transform, material));
                    }
                }*/
                if (alreadyUpdatedChunkCoords.Contains(viewedChunkCoord)) continue;

                if (terrainChunkDictionary.TryGetValue(viewedChunkCoord, out TerrainChunk chunk))
                    chunk.UpdateTerrainChunk();
                else
                    terrainChunkDictionary.Add(viewedChunkCoord, new TerrainChunk(viewedChunkCoord, chunkSize, detailLevels, colliderLODIndex, transform, material, spawningData, spawningLODIndex));
            }
        }
    }

    public class TerrainChunk
    {
        public Vector2 coord;
        GameObject meshObject;
        Vector2 position;
        Bounds bounds;

        MeshFilter meshFilter;
        MeshRenderer meshRenderer;
        MeshCollider meshCollider;

        LODInfo[] detailLevels;
        LODMesh[] lodMeshes;
        int colliderLODIndex;

        MapData mapData;
        bool mapDataReceived;
        int prevLODIndex = -1;
        bool hasSetCollider;

        SpawningData spawningData;
        int spawningLODIndex;
        List<SpawningPlacer.Placement> placements;
        List<GameObject>[] spawned = { new List<GameObject>(), new List<GameObject>(), new List<GameObject>() };
        bool[] isSpawned = new bool[3];
        List<int> lootPlacementIndices;
        GameObject[] lootObjs;
        int lootSpawnedCount;

        public TerrainChunk(Vector2 coord, int size, LODInfo[] detailLevels, int colliderLODIndex,
            Transform parent, Material material, SpawningData spawningData, int spawningLODIndex)
        {
            this.coord = coord;
            this.detailLevels = detailLevels;
            this.colliderLODIndex = colliderLODIndex;
            this.spawningData = spawningData;
            this.spawningLODIndex = spawningLODIndex;
            position = coord * size;
            bounds = new Bounds(position, Vector2.one * size);
            Vector3 positionV3 = new Vector3(position.x, 0, position.y);

            meshObject = new GameObject("Terrain Chunk");
            meshObject.layer = 9;
            meshFilter = meshObject.AddComponent<MeshFilter>();
            meshRenderer = meshObject.AddComponent<MeshRenderer>();
            meshCollider = meshObject.AddComponent<MeshCollider>();
            meshRenderer.material = material;

            meshObject.transform.position = positionV3 * mapGenerator.terrainData.uniformScale;
            meshObject.transform.parent = parent;
            meshObject.transform.localScale = Vector3.one * mapGenerator.terrainData.uniformScale;
            SetVisible(false);

            lodMeshes = new LODMesh[detailLevels.Length];
            for(int i = 0; i < detailLevels.Length; i++)
            {
                lodMeshes[i] = new LODMesh(detailLevels[i].lod);
                lodMeshes[i].updateCallback += UpdateTerrainChunk;
                if(i == colliderLODIndex)
                {
                    lodMeshes[i].updateCallback += UpdateCollisionMesh;
                }
            }

            mapGenerator.RequestMapData(position, OnMapDataReceived);
        }

        void OnMapDataReceived(MapData mapData)
        {
            this.mapData = mapData;
            mapDataReceived = true;

            placements = SpawningPlacer.Generate(mapData, coord, mapGenerator.noiseData.seed, spawningData, mapGenerator.terrainData, MapGenerator.mapChunkSize - 1);
            lootPlacementIndices = new List<int> ();
            for(int i = 0; i < placements.Count; i++)
            {
                if (placements[i].category == SpawnCategory.Loot) lootPlacementIndices.Add(i);
            }
            lootObjs = new GameObject[lootPlacementIndices.Count];

            UpdateTerrainChunk();
        }


        void OnMeshDataReceived(MeshData meshData)
        {
            meshFilter.mesh = meshData.Createmesh();
        }


        public void UpdateTerrainChunk()
        {
            if(mapDataReceived)
            {
                float viewerDistanceFromNearestEdge = Mathf.Sqrt(bounds.SqrDistance(viewerPosition));
                bool wasVisible = IsVisible();
                bool visible = viewerDistanceFromNearestEdge <= maxViewDist;

                if (visible)
                {
                    int lodIndex = 0;
                    for (int i = 0; i < detailLevels.Length - 1; i++)
                    {
                        if (viewerDistanceFromNearestEdge > detailLevels[i].visibleDistanceThreshold)
                        {
                            lodIndex = i + 1;
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (lodIndex != prevLODIndex)
                    {
                        LODMesh lodMesh = lodMeshes[lodIndex];
                        if (lodMesh.hasMesh)
                        {
                            prevLODIndex = lodIndex;
                            meshFilter.mesh = lodMesh.mesh;
                        }
                        else if (!lodMesh.hasRequestedMesh)
                        {
                            lodMesh.RequestMesh(mapData);
                        }
                    }
                    SetSpawned(true, lodIndex <= spawningLODIndex);
                }
                else SetSpawned(false, false);

                if (wasVisible != visible)
                {
                    if(visible)
                    {
                        visibleTerrainChunks.Add(this);
                    }
                    else
                    {
                        visibleTerrainChunks.Remove(this);
                    }
                }

                SetVisible(visible);
            }
        }

        public void UpdateCollisionMesh()
        {
            if(!hasSetCollider)
            {
                float sqrDistFromViewerToEdge = bounds.SqrDistance(viewerPosition);

                if (sqrDistFromViewerToEdge < detailLevels[colliderLODIndex].sqrVisibleDistThreshold)
                {
                    if (!lodMeshes[colliderLODIndex].hasRequestedMesh)
                    {
                        lodMeshes[colliderLODIndex].RequestMesh(mapData);
                    }
                }

                if (sqrDistFromViewerToEdge < colliderGenerationDistanceThreshold * colliderGenerationDistanceThreshold)
                {
                    if (lodMeshes[colliderLODIndex].hasMesh)
                    {
                        meshCollider.sharedMesh = lodMeshes[colliderLODIndex].mesh;
                        hasSetCollider = true;
                    }
                }
            }
        }


        /*void Sync(List<GameObject> list, bool want, bool ignoreLOD)
        {
            if (want && list.Count == 0)
            {
                foreach (var p in placements)
                {
                    if (p.ignoreLOD != ignoreLOD) continue;
                    GameObject go = Object.Instantiate(p.prefab, meshObject.transform);
                    go.transform.localPosition = p.localPosition;
                    go.transform.localRotation = p.localRotation;
                    go.transform.localScale = Vector3.one * p.scale;
                    list.Add(go);
                }
            }
            else if (!want && list.Count > 0)
            {
                foreach (var go in list) Object.Destroy(go);
                list.Clear();
            }
        }*/

        void Sync(SpawnCategory category, bool want)
        {
            int i = (int)category;
            if (want == isSpawned[i]) return;
            isSpawned[i] = want;

            if (want)
            {
                foreach (var p in placements)
                {
                    if (p.category != category) continue;
                    /*if (category == SpawnCategory.Loot && LootManager.Instance != null
                        && LootManager.Instance.IsCollected(p.lootId)) continue;*/

                    GameObject go = Object.Instantiate(p.prefab, meshObject.transform);
                    go.transform.localPosition = p.localPosition;
                    go.transform.localRotation = p.localRotation;
                    go.transform.localScale = Vector3.one * p.scale;
                    //if (category == SpawnCategory.Loot && go.TryGetComponent(out Loot l)) l.spawnId = p.lootId;
                    spawned[i].Add(go);
                }
            }
            else
            {
                foreach (var go in spawned[i]) Object.Destroy(go);
                spawned[i].Clear();
            }
        }

        /*void SetSpawned(bool wantLandmarks, bool wantScatter)
        {
            if (placements == null) return;
            Sync(landmarkObjs, wantLandmarks, true);
            Sync(scatterObjs, wantScatter, false);
        }*/

        void SetSpawned(bool visible, bool wantScatter)
        {
            if (placements == null) return;
            Sync(SpawnCategory.Landmark, visible);
            //Sync(SpawnCategory.Loot, wantLandmarksAndLoot);
            Sync(SpawnCategory.Scatter, wantScatter);
            UpdateLoot(visible);
        }

        public void UpdateLoot(bool visible)
        {
            /*if (lootObjs == null || lootObjs.Length == 0) return;

            if (visible && lootSpawnedCount == 0 && bounds.SqrDistance(viewerPosition) > sqrLootSpawnDist)
                return;*/

            if (lootObjs == null || lootObjs.Length == 0) return;

            bool canHaveLoot = visible && prevLODIndex >= 0 && detailLevels[prevLODIndex].lod == 0;

            if (lootSpawnedCount == 0 && (!canHaveLoot || bounds.SqrDistance(viewerPosition) > sqrLootSpawnDist))
                return;

            for (int n = 0; n < lootObjs.Length; n++)
            {
                var p = placements[lootPlacementIndices[n]];
                bool isUp = lootObjs[n] != null;

                bool want = false;
                /*if (visible)
                {
                    Vector2 worldPos = position + new Vector2(p.localPosition.x, p.localPosition.z);
                    float d = Vector2.Distance(viewerPosition, worldPos);
                    want = d <= (isUp ? lootDespawnDist : lootSpawnDist);
                }*/

                if (canHaveLoot)
                {
                    Vector2 worldPos = position + new Vector2(p.localPosition.x, p.localPosition.z);
                    float d = Vector2.Distance(viewerPosition, worldPos);
                    want = d <= (isUp ? lootDespawnDist : lootSpawnDist);
                }

                if (want && !isUp)
                {
                    if (LootManager.Instance != null && LootManager.Instance.IsCollected(p.lootId)) continue;

                    GameObject go = Object.Instantiate(p.prefab, meshObject.transform);
                    go.transform.localPosition = p.localPosition;
                    go.transform.localRotation = p.localRotation;
                    go.transform.localScale = Vector3.one * p.scale;
                    if (go.TryGetComponent(out Loot loot)) loot.spawnId = p.lootId;
                    lootObjs[n] = go;
                    lootSpawnedCount++;
                }
                else if (!want && isUp)
                {
                    Object.Destroy(lootObjs[n]);
                    lootObjs[n] = null;
                    lootSpawnedCount--;
                }
            }
        }

        public void SetVisible(bool visible)
        {
            meshObject.SetActive(visible);
        }

        public bool IsVisible()
        {
            return meshObject.activeSelf;
        }
    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        visibleTerrainChunks.Clear();
        viewerPosition = Vector2.zero;
        maxViewDist = 0;
        mapGenerator = null;
    }


    class LODMesh
    {
        public Mesh mesh;
        public bool hasRequestedMesh;
        public bool hasMesh;
        int lod;
        public event System.Action updateCallback;

        public LODMesh(int lod)
        {
            this.lod = lod;
            //this.updateCallback = updateCallback;
        }

        void OnMeshDataReceived(MeshData meshData)
        {
            mesh = meshData.Createmesh();
            hasMesh = true;

            updateCallback();
        }

        public void RequestMesh(MapData mapData)
        {
            hasRequestedMesh = true;
            mapGenerator.RequestMeshData(mapData, lod, OnMeshDataReceived);
        }
    }


    [System.Serializable]
    public struct LODInfo
    {
        [Range(0, MeshGenerator.numSupportedLODs - 1)] public int lod;
        public float visibleDistanceThreshold;
        public bool useForCollider;

        public float sqrVisibleDistThreshold
        {
            get {  return visibleDistanceThreshold * visibleDistanceThreshold; }
        }
    }
}
