using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class FlowField : MonoBehaviour
{
    private static bool[,] _passable;
    private static Vector2[,] _flowVector;

    public static FlowField Instance;

    public void Awake()
    {
        if (!Instance) Instance = this;
        GameManager.GameStart += Initialize;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    private void Initialize()
    {
        _passable = new bool[MapControl.Width, MapControl.Height];
        _flowVector = new Vector2[MapControl.Width, MapControl.Height];

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        int[][] dis = new int[MapControl.Width][];
        for (int index = 0; index < MapControl.Width; index++)
        {
            dis[index] = new int[MapControl.Height];
        }

        for (int i = 0; i < MapControl.Width; i++)
        for (int j = 0; j < MapControl.Height; j++)
            dis[i][j] = -1;
        Vector2Int basePos = default;

        for (int i = 0; i < MapControl.Width; i++)
        {
            for (int j = 0; j < MapControl.Height; j++)
            {
                if (MapControl.Blocks[i, j] == null) continue;
                _passable[i, j] = MapControl.Blocks[i, j].Type == BlockType.Ground ||
                                  MapControl.Blocks[i, j].Type == BlockType.EnemySpawner ||
                                  MapControl.Blocks[i, j].Type == BlockType.Mine;
                if (MapControl.Blocks[i, j].Type == BlockType.Base)
                {
                    basePos = new Vector2Int(i, j);
                    dis[i][j] = 0;
                }
            }
        }

        queue.Enqueue(basePos);
        while (queue.Count > 0)
        {
            var now = queue.Dequeue();
            if (now.x < MapControl.Width && dis[now.x + 1][now.y] == -1 && _passable[now.x + 1, now.y])
            {
                dis[now.x + 1][now.y] = dis[now.x][now.y] + 1;
                queue.Enqueue(new Vector2Int(now.x + 1, now.y));
            }

            if (now.y < MapControl.Height && dis[now.x][now.y + 1] == -1 && _passable[now.x, now.y + 1])
            {
                dis[now.x][now.y + 1] = dis[now.x][now.y] + 1;
                queue.Enqueue(new Vector2Int(now.x, now.y + 1));
            }

            if (now.x > 0 && dis[now.x - 1][now.y] == -1 && _passable[now.x - 1, now.y])
            {
                dis[now.x - 1][now.y] = dis[now.x][now.y] + 1;
                queue.Enqueue(new Vector2Int(now.x - 1, now.y));
            }

            if (now.y > 0 && dis[now.x][now.y - 1] == -1 && _passable[now.x, now.y - 1])
            {
                dis[now.x][now.y - 1] = dis[now.x][now.y] + 1;
                queue.Enqueue(new Vector2Int(now.x, now.y - 1));
            }
        }

        Debug.Log(MyTool.PrintTwoDimensionalArray(dis, MapControl.Width, MapControl.Height));

        queue.Clear();
        queue.Enqueue(basePos);
        int[] offX = { 1, 1, 1, 0, 0, -1, -1, -1 };
        int[] offY = { 1, 0, -1, 1, -1, 1, 0, -1 };
        while (queue.Count > 0)
        {
            var now = queue.Dequeue();
            if (_flowVector[now.x, now.y].magnitude > 0.01f) continue;
            Vector2 nowVec = default;
            int nowMinDis = int.MaxValue;
            for (int i = 0; i < 8; ++i)
            {
                if (now.x + offX[i] < 0 || now.x + offX[i] >= MapControl.Width) continue;
                if (now.y + offY[i] < 0 || now.y + offY[i] >= MapControl.Height) continue;
                if (dis[now.x + offX[i]][now.y + offY[i]] == -1) continue;
                if (dis[now.x + offX[i]][now.y + offY[i]] < nowMinDis)
                {
                    nowMinDis = dis[now.x + offX[i]][now.y + offY[i]];
                    nowVec = new Vector2(offX[i], offY[i]);
                }

                if (_flowVector[now.x + offX[i], now.y + offY[i]].magnitude < 0.01f)
                {
                    queue.Enqueue(new Vector2Int(now.x + offX[i], now.y + offY[i]));
                }
            }

            _flowVector[now.x, now.y] = nowVec.normalized;
        }

        Debug.Log(MyTool.PrintTwoDimensionalArray(_flowVector, MapControl.Width, MapControl.Height));
    }

    /// <summary>
    /// 计算移动方向
    /// </summary>
    /// <param name="position">对象当前位置</param>
    /// <returns>归一化的移动方向</returns>
    public Vector2 GetFlowVector(Vector2 position)
    {
        var v = MapControl.Tilemap.WorldToCell(position);
        var pos = new Vector2Int(v.x, v.y) - MapControl.StartPos;
        return _flowVector[pos.x, pos.y];
    }
}