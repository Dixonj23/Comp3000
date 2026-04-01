using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

public class RoomFirstDungeonGenerator : SimpleRandomWalkDungeonGenerator
{
    [Header("Room Size")]
    [SerializeField] private int minRoomWidth = 4;
    [SerializeField] private int minRoomHeight = 4;

    [Header("Dungeon Size")]
    [SerializeField] private int dungeonWidth = 50;
    [SerializeField] private int dungeonHeight = 50;

    [SerializeField]
    [Range(0, 10)]
    private int offset = 1;

    [SerializeField] private bool randomWalkRooms = false;

    private List<DungeonRoom> debugRooms;

    [Header("Room Prefabs")]
    [SerializeField] private RoomPrefabSet[] roomPrefabs;

    [Header("Room Spawning")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private GameObject[] fillerPrefabs;

    [SerializeField] private int minEnemiesPerRoom = 1;
    [SerializeField] private int maxEnemiesPerRoom = 3;

    [SerializeField] private int minFillerPerRoom = 2;
    [SerializeField] private int maxFillerPerRoom = 5;

    [Header("Spawn Container")]
    [SerializeField] private Transform spawnedRoomObjectsParent;

    protected override void RunProceduralGeneration()
    {
        ClearSpawnedRoomObjects();
        CreateRooms();
    }

    private void CreateRooms()
    {
        if (spawnedRoomObjectsParent == null)
        {
            GameObject parent = new GameObject("GeneratedRoomObjects");
            spawnedRoomObjectsParent = parent.transform;
        }

        var bspRooms = ProceduralGenerationAlgorithms.BinarySpacePartitioning(
            new BoundsInt((Vector3Int)startPosition,
            new Vector3Int(dungeonWidth, dungeonHeight, 0)),
            minRoomWidth,
            minRoomHeight);

        List<DungeonRoom> dungeonRooms = new List<DungeonRoom>();

        debugRooms = dungeonRooms;

        foreach (var room in bspRooms)
        {
            dungeonRooms.Add(new DungeonRoom(room));
        }

        HashSet<Vector2Int> floor = new HashSet<Vector2Int>();

        if (randomWalkRooms)
            floor = CreateRoomsRandomly(dungeonRooms);
        else
            floor = CreateSimpleRooms(dungeonRooms);

        HashSet<Vector2Int> corridors = ConnectRooms(dungeonRooms);
        floor.UnionWith(corridors);

        tilemapVisualiser.PaintFloorTiles(floor);
        WallGenerator.CreateWalls(floor, tilemapVisualiser);

        AssignRoomTypes(dungeonRooms);
        SpawnRoomPrefabs(dungeonRooms);
        SpawnRoomContents(dungeonRooms);
    }

    private HashSet<Vector2Int> CreateSimpleRooms(List<DungeonRoom> rooms)
    {
        HashSet<Vector2Int> floor = new HashSet<Vector2Int>();

        foreach (var room in rooms)
        {
            for (int col = offset; col < room.bounds.size.x - offset; col++)
            {
                for (int row = offset; row < room.bounds.size.y - offset; row++)
                {
                    Vector2Int position =
                        (Vector2Int)room.bounds.min + new Vector2Int(col, row);

                    floor.Add(position);
                    room.floorTiles.Add(position);
                }
            }
        }

        return floor;
    }

    private HashSet<Vector2Int> CreateRoomsRandomly(List<DungeonRoom> rooms)
    {
        HashSet<Vector2Int> floor = new HashSet<Vector2Int>();

        foreach (var room in rooms)
        {
            var roomCenter = room.center;
            var roomFloor = RunRandomWalk(randomWalkParameters, roomCenter);

            foreach (var position in roomFloor)
            {
                if (position.x >= room.bounds.xMin + offset &&
                    position.x <= room.bounds.xMax - offset &&
                    position.y >= room.bounds.yMin + offset &&
                    position.y <= room.bounds.yMax - offset)
                {
                    floor.Add(position);
                    room.floorTiles.Add(position);
                }
            }
        }

        return floor;
    }

    private HashSet<Vector2Int> ConnectRooms(List<DungeonRoom> rooms)
    {
        HashSet<Vector2Int> corridors = new HashSet<Vector2Int>();

        DungeonRoom currentRoom = rooms[Random.Range(0, rooms.Count)];
        List<DungeonRoom> remainingRooms = new List<DungeonRoom>(rooms);
        remainingRooms.Remove(currentRoom);

        while (remainingRooms.Count > 0)
        {
            DungeonRoom closest = FindClosestRoom(currentRoom, remainingRooms);

            remainingRooms.Remove(closest);

            HashSet<Vector2Int> newCorridor =
                CreateCorridor(currentRoom.center, closest.center);

            corridors.UnionWith(newCorridor);

            // track connections
            currentRoom.connections.Add(closest);
            closest.connections.Add(currentRoom);

            currentRoom = closest;
        }

        return corridors;
    }

    private DungeonRoom FindClosestRoom(DungeonRoom current, List<DungeonRoom> rooms)
    {
        DungeonRoom closest = null;
        float distance = float.MaxValue;

        foreach (var room in rooms)
        {
            float d = Vector2.Distance(room.center, current.center);

            if (d < distance)
            {
                distance = d;
                closest = room;
            }
        }

        return closest;
    }

    private HashSet<Vector2Int> CreateCorridor(Vector2Int currentRoomCenter, Vector2Int destination)
    {
        HashSet<Vector2Int> corridor = new HashSet<Vector2Int>();

        var position = currentRoomCenter;
        corridor.Add(position);
        while (position.y != destination.y)
        {
            if (destination.y > position.y)
            {
                position += Vector2Int.up;
            }
            else if (destination.y < position.y)
            {
                position += Vector2Int.down;
            }
            corridor.Add(position);
        }
        while (position.x != destination.x)
        {
            if (destination.x > position.x)
            {
                position += Vector2Int.right;
            }
            else if (destination.x < position.x)
            {
                position += Vector2Int.left;
            }
            corridor.Add(position);
        }
        return corridor;
    }

    private Vector2Int FindClosestPointTo(Vector2Int current, List<Vector2Int> roomCenters)
    {
        Vector2Int closest = Vector2Int.zero;
        float distance = float.MaxValue;

        foreach (var pos in roomCenters)
        {
            float currentDistance = Vector2.Distance(pos, current);

            if (currentDistance < distance)
            {
                distance = currentDistance;
                closest = pos;
            }
        }

        return closest;
    }

    private void AssignRoomTypes(List<DungeonRoom> rooms)
    {
        if (rooms.Count == 0)
            return;

        // Start room
        DungeonRoom startRoom = rooms[0];
        startRoom.type = RoomType.Start;

        // Find leaf rooms (dead ends)
        List<DungeonRoom> leafRooms = new List<DungeonRoom>();

        foreach (var room in rooms)
        {
            if (room.connections.Count == 1 && room != startRoom)
            {
                leafRooms.Add(room);
            }
        }

        // Pick boss room from leaf rooms
        DungeonRoom bossRoom;

        if (leafRooms.Count > 0)
            bossRoom = leafRooms[Random.Range(0, leafRooms.Count)];
        else
            bossRoom = rooms[rooms.Count - 1];

        bossRoom.type = RoomType.Boss;

        // Assign remaining room types
        foreach (var room in rooms)
        {
            if (room == startRoom || room == bossRoom)
                continue;

            float roll = Random.value;

            if (roll < 0.7f)
                room.type = RoomType.Combat;
            else if (roll < 0.9f)
                room.type = RoomType.Treasure;
            else
                room.type = RoomType.Shop;
        }
    }

    private void SpawnRoomPrefabs(List<DungeonRoom> rooms)
    {
        foreach (var room in rooms)
        {
            RoomPrefabSet prefabSet =
                System.Array.Find(roomPrefabs, x => x.type == room.type);

            if (prefabSet == null || prefabSet.prefabs.Length == 0)
                continue;

            GameObject prefab =
                prefabSet.prefabs[Random.Range(0, prefabSet.prefabs.Length)];

            Instantiate(prefab,
                new Vector3(room.center.x + 0.5f, room.center.y + 0.5f, 0),
                Quaternion.identity,
                spawnedRoomObjectsParent);
        }
    }

    private void SpawnRoomContents(List<DungeonRoom> rooms)
    {
        foreach (var room in rooms)
        {
            if (room.type == RoomType.Start)
                continue;

            List<Vector2Int> tiles = new List<Vector2Int>(room.floorTiles);
            HashSet<Vector2Int> usedTiles = new HashSet<Vector2Int>();

            if (room.type == RoomType.Combat)
            {
                int enemyCount = Random.Range(minEnemiesPerRoom, maxEnemiesPerRoom + 1);

                for (int i = 0; i < enemyCount; i++)
                {
                    Vector2Int tile = GetRandomFreeTile(tiles, usedTiles);
                    if (tile == Vector2Int.zero) break;

                    SpawnObject(enemyPrefabs, tile);
                    usedTiles.Add(tile);
                }
            }

            int fillerCount = Random.Range(minFillerPerRoom, maxFillerPerRoom + 1);

            for (int i = 0; i < fillerCount; i++)
            {
                Vector2Int tile = GetRandomFreeTile(tiles, usedTiles);
                if (tile == Vector2Int.zero) break;

                SpawnObject(fillerPrefabs, tile);
                usedTiles.Add(tile);
            }
        }
    }

    private Vector2Int GetRandomFreeTile(List<Vector2Int> tiles, HashSet<Vector2Int> used)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();

        foreach (var tile in tiles)
        {
            if (!used.Contains(tile))
                candidates.Add(tile);
        }

        if (candidates.Count == 0)
            return Vector2Int.zero;

        return candidates[Random.Range(0, candidates.Count)];
    }

    private void SpawnObject(GameObject[] prefabs, Vector2Int tile)
    {
        if (prefabs.Length == 0) return;

        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];

        Vector3 pos = new Vector3(tile.x + 0.5f, tile.y + 0.5f, 0);

        Instantiate(prefab, pos, Quaternion.identity, spawnedRoomObjectsParent);
    }

    private void ClearSpawnedRoomObjects()
    {
        if (spawnedRoomObjectsParent == null) return;

        for (int i = spawnedRoomObjectsParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(spawnedRoomObjectsParent.GetChild(i).gameObject);
        }
    }

    void OnDrawGizmos()
    {
    #if UNITY_EDITOR
            if (debugRooms == null) return;

            foreach (var room in debugRooms)
            {
                Vector3 pos = new Vector3(room.center.x + 0.5f, room.center.y + 0.5f, 0);

                Handles.color = Color.white;
                Handles.Label(pos + Vector3.up * 0.5f, room.type.ToString());
            }
    #endif
    }
}