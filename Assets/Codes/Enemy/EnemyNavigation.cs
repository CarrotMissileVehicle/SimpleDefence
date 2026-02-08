using System;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 控制敌人移动
/// </summary>
public class EnemyNavigation : MonoBehaviour
{
    [Header("通用寻路参数调节")] public float seekForce;
    public float avoidWallForce;
    public float avoidTowerForce;
    public float avoidanceRadius;

    [Header("各种怪物单独调整")] 
    public float mass;
    public float speed;


    private Collider2D[] _hits;
    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _hits = new Collider2D[32];
    }

    public void Update()
    {
        Vector2 force = Seek() + Avoidance();
        _rb.velocity = (_rb.velocity + force / mass).normalized * speed;
    }

    private Vector2 Seek()
    {
        return (FlowField.Instance.GetFlowVector(transform.position) - _rb.velocity) * seekForce;
    }

    private Vector2 Avoidance()
    {
        Vector2 res = Vector2.zero;
        int size = Physics2D.OverlapCircleNonAlloc(transform.position, avoidanceRadius, _hits,
            LayerMask.GetMask("Map", "Tower"));
        for (int i = 0; i < size; ++i)
        {
            Vector2 va = _hits[i].transform.position - transform.position;
            if (Vector2.Angle(va, _rb.velocity) < 90)
            {
                Vector2 projection = Vector2.Dot(va, _rb.velocity) / (_rb.velocity.magnitude * _rb.velocity.magnitude) *
                                     _rb.velocity;
                res += (1 - (va.magnitude - 0.6f) / avoidanceRadius) *
                       (_hits[i].CompareTag("Tower") ? avoidTowerForce : avoidWallForce) * (projection - va).normalized;
            }
        }

        return res;
    }
}