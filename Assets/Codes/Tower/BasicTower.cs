using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class BasicTower : MonoBehaviour
{
    public int maxHp;
    private int _hp;
    public BlockType[] buildableBlock;

    public float actSpeed;
    private float _actTimer;

    protected void Start()
    {
        
    }

    protected void Update()
    {
        if (_actTimer <= 0 )
        {
            Act();
            _actTimer = 1.0f / actSpeed;
        }
        else
        {
            _actTimer -= Time.deltaTime;
        }
    }

    /// <summary>
    /// 炮塔定时行为，如攻击或生产甚至其他定时行为
    /// </summary>
    protected virtual void Act()
    {
        
    }
    
    /// <summary>
    /// 收到伤害
    /// </summary>
    /// <param name="damage">伤害量</param>
    protected virtual void OnDamaged(int damage)
    {
        
    }

    /// <summary>
    /// 死亡时
    /// </summary>
    protected virtual void OnDead()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// 建造时
    /// </summary>
    protected virtual void OnBuilt()
    {
        
    }

    public void TakeDamage(int damage)
    {
        _hp -= damage;
        if (_hp <= 0)
        {
            OnDead();
        }
    }
}
