using System.Collections.Generic;
using UnityEngine;

namespace PitchRush
{
    public class EndlessLevelGenerator : MonoBehaviour
    {
        [Header("References")]
        public Transform player;
        public GameObject[] tilePrefabs; // Array of different road segment prefabs

        [Header("Generation Settings")]
        public float tileLength = 30f;   // The Z length of a single road prefab
        public int initialTiles = 5;     // How many tiles to spawn at start
        public float spawnDistance = 60f; // How far ahead of player to spawn tiles

        private float spawnZ = 0f;
        private List<GameObject> activeTiles;

        void Start()
        {
            activeTiles = new List<GameObject>();

            // Spawn initial tiles
            for (int i = 0; i < initialTiles; i++)
            {
                // First tile is always the basic one (index 0), others can be random
                SpawnTile(i == 0 ? 0 : Random.Range(0, tilePrefabs.Length));
            }
        }

        void Update()
        {
            if (player == null) return;

            // Check if we need to spawn a new tile ahead
            if (player.position.z + spawnDistance > spawnZ - (initialTiles * tileLength))
            {
                SpawnTile(Random.Range(0, tilePrefabs.Length));
                DeleteOldestTile();
            }
        }

        private void SpawnTile(int prefabIndex)
        {
            if (tilePrefabs.Length == 0) return;

            GameObject tile = Instantiate(tilePrefabs[prefabIndex], Vector3.forward * spawnZ, Quaternion.identity);
            tile.transform.SetParent(transform);
            activeTiles.Add(tile);

            spawnZ += tileLength;
        }

        private void DeleteOldestTile()
        {
            if (activeTiles.Count > 0)
            {
                // Add a small safety margin before destroying so player doesn't see it disappear instantly
                float safetyMargin = tileLength * 2f;
                if (player.position.z > activeTiles[0].transform.position.z + safetyMargin)
                {
                    Destroy(activeTiles[0]);
                    activeTiles.RemoveAt(0);
                }
            }
        }
    }
}
