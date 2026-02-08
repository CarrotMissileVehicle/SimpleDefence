using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class BasicAttackTower : BasicTower
{
    public int range;      // 攻击范围，用数值指定，用代码更改触发器半径
    [SerializeField] protected int _attackDamage;
    [SerializeField] protected int _attackNum;
    [SerializeField] protected float _attackSpeed;
    [SerializeField] protected Transform _rangeTransform;
    [SerializeField] GameObject _bulletPrefab;
    [SerializeField] protected BasicEnemy _targetEnemy;
    [SerializeField] protected List<BasicEnemy> _enemyAttackQueue = new();      // 建议改为Queue<BasicEnemy>

    protected Collider2D _rangeCollider;

    protected new void Start()
    {
        base.Start();
        _attackSpeed = actSpeed;
    }

    protected new void Update()
    {
        base.Update();
    }

    protected override void Act()
    {
        base.Act();
        Attack();
    }

    /// <summary>
    /// 攻击行为
    /// </summary>
    protected virtual void Attack()
    {
        if(_enemyAttackQueue == null) return;
        
        GameObject bullet = Instantiate(
        _bulletPrefab,
        transform.position,
        transform.rotation);

        BasicBullet bulletScript = bullet.GetComponent<BasicBullet>();
        bulletScript.SetTarget(_targetEnemy);
        bulletScript.SetDamage(_attackDamage);
        bulletScript.Fire();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="position">放置的位置</param>>
    public void Place(Vector2Int position)
    {
        
    }
    /// <summary>
    /// 得到指示攻击范围的触发器
    /// </summary>
    public void GetRangeCollider()
    {
        if (_rangeTransform != null)
        {
            _rangeCollider = _rangeTransform.GetComponent<Collider2D>();
            return;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<BasicEnemy>() != null)
        {
            if (!_enemyAttackQueue.Contains(other.gameObject.GetComponent<BasicEnemy>()))
            {
                _enemyAttackQueue.Add(other.gameObject.GetComponent<BasicEnemy>());
                Debug.Log($"敌人进入范围：{other.name}，当前范围内数_enemyAttackQueue量：{_enemyAttackQueue.Count}");
            }
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<BasicEnemy>() != null)
        {
            if (!_enemyAttackQueue.Contains(other.gameObject.GetComponent<BasicEnemy>()))
            {
                _enemyAttackQueue.Remove(other.gameObject.GetComponent<BasicEnemy>());
                Debug.Log($"敌人离开范围：{other.name}，当前范围内数_enemyAttackQueue量：{_enemyAttackQueue.Count}");
            }
        }
    }
}
