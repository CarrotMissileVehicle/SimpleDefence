using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(FlowField))]
public class MapControl : MonoBehaviour
{
    public static int Width;
    public static int Height;
    public static Vector2Int StartPos;
    public static Block[,] Blocks;
    public static Tilemap Tilemap;

    public GameObject basePrefab;
    public GameObject wallPrefab;
    
    

    private void Awake()
    {
        Tilemap = FindFirstObjectByType<Tilemap>();
        Initialize();
    }

    private void Initialize()
    {
        Width = Tilemap.size.x;
        Height = Tilemap.size.y;
        StartPos = new Vector2Int(Tilemap.origin.x, Tilemap.origin.y);
        Blocks = new Block[Width, Height];
        Debug.Log($"map: size {Width}x{Height} StartPos {StartPos.x}x{StartPos.y}");

        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                Vector3Int cellPos = new Vector3Int(i + StartPos.x, j + StartPos.y);
                if (!Tilemap.HasTile(cellPos)) continue;
                Blocks[i, j] = new Block(Tilemap.GetTile(cellPos).name switch
                {
                    "Base" => BlockType.Base,
                    "Wall" => BlockType.Wall,
                    "Mine" => BlockType.Mine,
                    "EnemySpawner" => BlockType.EnemySpawner,
                    _ => BlockType.Ground
                });

                if (Blocks[i, j].Type == BlockType.Wall)
                    Instantiate(wallPrefab, Tilemap.CellToWorld(cellPos) + Vector3.one * 0.5f, Quaternion.identity,
                        transform);
                if (Blocks[i, j].Type == BlockType.Base)
                    Instantiate(basePrefab, Tilemap.CellToWorld(cellPos) + Vector3.one * 0.5f, Quaternion.identity,
                        transform);
            }
        }
    }
}