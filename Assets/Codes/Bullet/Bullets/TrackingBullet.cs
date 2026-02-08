using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackingBullet :  BasicBullet
{
    protected override void Update()
    {
        if (_targetEnemy != null && _rb != null)
            _rb.velocity = (_targetEnemy.transform.position - transform.position).normalized * _flySpeed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsTargetEnemy(collision))
        {
            Destroy(gameObject);
        }
    }
    protected virtual bool IsTargetEnemy(Collider2D collision)
    {
        if (_targetEnemy == null) return false;

        return collision.gameObject == _targetEnemy.gameObject;
    }
}
