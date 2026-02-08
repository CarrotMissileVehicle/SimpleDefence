using UnityEngine;
using UnityEngine.Serialization;

public enum BlockType
{
    Ground,
    Wall,
    Mine,
    EnemySpawner,
    Base
}

public class Block
{
    public Block(BlockType type)
    {
        Type = type;
    }
    public readonly BlockType Type;
    public bool HasTower;
}