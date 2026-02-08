using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BasicBullet : MonoBehaviour
{
    [SerializeField] protected int _flySpeed;

    protected int _attackDamage;
    protected BasicEnemy _targetEnemy;
    protected Rigidbody2D _rb;
    protected Vector2 _direction;
    protected Vector2 _targetPosition;
    protected virtual void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    protected virtual void Update()
    {

    }
    protected virtual void DestroyBullet()
    {

    }
    public void SetTarget(BasicEnemy enemy)
    {
        if (enemy == null) {
            return;
        }
        _targetEnemy = enemy;
        _targetPosition = enemy.transform.position;
        _direction = (enemy.transform.position - transform .position).normalized;
    }
    public void SetDamage(int damage)
    {
        _attackDamage = damage;
    }
    public void Fire()
    {
        _rb.velocity = _direction * _flySpeed;
    }
}
