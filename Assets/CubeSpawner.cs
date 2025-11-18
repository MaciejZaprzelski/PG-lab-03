using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    public GameObject cubePrefab;
    public int cubeCount = 10;
    public float planeSize = 100f;

    private HashSet<Vector2Int> usedPositions = new HashSet<Vector2Int>();

    void Start()
    {
        if (cubePrefab == null)
        {
            Debug.LogError("CubeSpawner: Brak przypisanego cubePrefab w Inspectorze.");
            return;
        }

        SpawnCubes();
    }

    void SpawnCubes()
    {
        for (int i = 0; i < cubeCount; i++)
        {
            Vector2Int pos;
            do
            {
                int x = Random.Range(-(int)(planeSize / 2), (int)(planeSize / 2));
                int z = Random.Range(-(int)(planeSize / 2), (int)(planeSize / 2));
                pos = new Vector2Int(x, z);
            }
            while (usedPositions.Contains(pos));

            usedPositions.Add(pos);

            Vector3 spawnPos = new Vector3(pos.x, 0.5f, pos.y);
            Instantiate(cubePrefab, spawnPos, Quaternion.identity);
        }
    }
}
