using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicProduceTower : BasicTower
{
    // Start is called before the first frame update
    protected new void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected new void Update()
    {
        base.Update();
    }

    protected override void Act()
    {
        base.Act();
        Produce();
    }

    /// <summary>
    /// 生产行为
    /// </summary>
    protected virtual void Produce()
    {
        
    }
}
