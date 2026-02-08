using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    private float _hp;
    public float maxHp;
    public bool isVisible;

    private EnemyNavigation _navigation;

    public void Start()
    {
        _navigation = GetComponent<EnemyNavigation>();
    }

    public void Update()
    {
        
    }

    /// <summary>
    /// 收到伤害
    /// </summary>
    /// <param name="damage">伤害量</param>
    public void OnDamage(int damage)
    {
        _hp -= damage;
        if (_hp <= 0)
        {
            OnDead();
            EnemySpawner.Instance.Pool.Release(gameObject);
        }
    }

    /// <summary>
    /// 出生时行为，战吼
    /// </summary>
    public virtual void OnAlive()
    {
        
    }

    /// <summary>
    /// 死亡时行为，亡语
    /// </summary>
    public virtual void OnDead()
    {
        
    }
}