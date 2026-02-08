using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FixedTargetBullet : BasicBullet
{
    protected override void Update()
    {
        float distance = Vector2.Distance((Vector2)transform.position, _targetPosition);
        if (distance <= 0.1f)
        {
            Destroy(gameObject);
        }
    }
}
 