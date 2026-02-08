using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public delegate void GameDelegate();
    public static event GameDelegate GameStart;
    public static event GameDelegate GameOver;
    
    public static GameManager Instance;

    public void Awake()
    {
        if (!Instance) Instance = this;
        MyTimer.AddEvent(() => { GameStart?.Invoke(); }, 0.1f);
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MyTimer.Update();
    }
}
