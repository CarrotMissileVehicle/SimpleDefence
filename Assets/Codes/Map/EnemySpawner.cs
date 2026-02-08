using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public MyObjectPool Pool;
    private Vector3[] _spawnPos;

    public float spawnSpeed;

    public static EnemySpawner Instance;

    private void Awake()
    {
        if (!Instance) Instance = this;
        GameManager.GameStart += Initialize;
    }

    private void Initialize()
    {
        List<Vector3> spawnPos = new List<Vector3>();
        for (int i = 0; i < MapControl.Width; ++i)
        {
            for (int j = 0; j < MapControl.Height; j++)
            {
                var pos = new Vector3Int(i, j) + (Vector3Int)MapControl.StartPos;
                if (MapControl.Tilemap.HasTile(pos) && MapControl.Tilemap.GetTile(pos).name == "EnemySpawner")
                {
                    spawnPos.Add(MapControl.Tilemap.CellToWorld(pos));
                }
            }
        }

        _spawnPos = spawnPos.ToArray();
        Pool = new MyObjectPool(enemyPrefabs, 10);
        
        KeepSpawning();
    }

    private void KeepSpawning()
    {
        MyTimer.AddEvent(() =>
        {
            GameObject g = Pool.Get();
            g.GetComponent<BasicEnemy>().OnAlive();
            g.transform.position = _spawnPos[Random.Range(0, _spawnPos.Length)] + Vector3.one * 0.5f;
            KeepSpawning();
        }, 1 / spawnSpeed);
    }
}