using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Test : MonoBehaviour,IPointerDownHandler
{
    public GameObject  tower;
    public void OnPointerDown(PointerEventData eventData)
    {
        TowerBuilder.Instance.TryBuildTower(tower);
    }
}
