using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

[SuppressMessage("ReSharper", "PossibleNullReferenceException")]
public class TowerBuilder : MonoBehaviour
{
    public static TowerBuilder Instance;

    public GameObject towerPrefab;
    private BasicTower _towerScript;

    public GameObject square;
    private SpriteRenderer _squareRenderer;
    public GameObject circle;
    private Camera _camera;

    private void Awake()
    {
        if (!Instance) Instance = this;
    }

    private void Start()
    {
        _camera = Camera.main;
        square = Instantiate(square);
        square.SetActive(false);
        _squareRenderer = square.GetComponent<SpriteRenderer>();
        circle = Instantiate(circle);
        circle.SetActive(false);
        circle.GetComponent<SpriteRenderer>().color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
    }

    /// <summary>
    /// 在开始拖拽塔的图标时调用
    /// </summary>
    /// <param name="tower">对应塔的预制件</param>
    public void TryBuildTower(GameObject tower)
    {
        Debug.Log("Build");
        towerPrefab = tower;
        _towerScript = tower.GetComponent<BasicTower>();
        square.SetActive(true);
        circle.transform.localScale = Vector3.one * (towerPrefab.TryGetComponent(out BasicAttackTower a) ? a.range : 0);
        circle.SetActive(true);
        UpdateTip();
    }

    private void Update()
    {
        if (Input.GetMouseButtonUp(0) && towerPrefab)
        {
            square.SetActive(false);
            circle.SetActive(false);

            if (UpdateTip())
            {
                Vector3Int cellPos = MapControl.Tilemap.WorldToCell(_camera.ScreenToWorldPoint(Input.mousePosition));
                Vector2Int v2 = (Vector2Int)cellPos - MapControl.StartPos;
                Vector3 v = MapControl.Tilemap.CellToWorld(cellPos) + Vector3.one * 0.5f;
                Instantiate(towerPrefab, v, Quaternion.identity);
                MapControl.Blocks[v2.x, v2.y].HasTower = true;
            }

            towerPrefab = null;
        }

        if (!towerPrefab) return;
        UpdateTip();
    }

    private bool UpdateTip()
    {
        Vector3Int cellPos = MapControl.Tilemap.WorldToCell(_camera.ScreenToWorldPoint(Input.mousePosition));
        Vector3 v = MapControl.Tilemap.CellToWorld(cellPos) + Vector3.one * 0.5f;
        square.transform.position = towerPrefab.transform.position = circle.transform.position = v;
        Vector2Int v2 = (Vector2Int)cellPos - MapControl.StartPos;

        if (MapControl.Blocks[v2.x, v2.y] == null || MapControl.Blocks[v2.x, v2.y].HasTower)
        {
            _squareRenderer.color = new Color(1, 0, 0, 0.5f);
            return false;
        }

        bool bo = false;
        BlockType b = MapControl.Blocks[v2.x, v2.y].Type;
        for (int i = 0; i < _towerScript.buildableBlock.Length; ++i)
        {
            if (b == _towerScript.buildableBlock[i])
            {
                bo = true;
                break;
            }
        }

        _squareRenderer.color = bo ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
        return bo;
    }
}