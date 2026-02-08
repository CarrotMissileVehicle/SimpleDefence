// updated in 2025/8/5

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.PlayerLoop;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public static class MyTimer
{
    private static readonly List<TimingEvent> L;

    static MyTimer()
    {
        L = new List<TimingEvent>();
    }

    public static void AddEvent(Action action, float time, bool isLoop = false)
    {
        var s = new TimingEvent
        {
            StartTime = Time.time,
            Action = action,
            Time = time,
            IsLoop = isLoop
        };
        L.Add(s);
    }

    public static void Update()
    {
        var n = L.Count;
        for (var i = 0; i < n; ++i)
            if (Time.time > L[i].StartTime + L[i].Time)
            {
                L[i].Action();
                if (!L[i].IsLoop)
                {
                    L.RemoveAt(i);
                    --i;
                    --n;
                }
                else
                {
                    TimingEvent t = L[i];
                    t.StartTime = Time.time;
                    L[i] = t;
                }
            }
    }

    private struct TimingEvent
    {
        public float StartTime;
        public Action Action;
        public float Time;
        public bool IsLoop;
    }
}


public static class MyConverter
{
    public static ArraySegment<byte> String2Byte(string str)
    {
        byte[] byteArray = Encoding.Default.GetBytes(str);
        return new ArraySegment<byte>(byteArray);
    }

    public static string Byte2String(ArraySegment<byte> bytes)
    {
        var list = (IList<byte>)bytes;
        var bt = bytes.ToArray();
        return Encoding.UTF8.GetString(bt);
    }
}

public static class MyTool
{
    public static float RandomRange(float baseNum, float offset)
    {
        return baseNum + (1 - Random.value * 2) * offset;
    }

    public static string PrintTwoDimensionalArray<T>(T[,] array, int w, int h)
    {
        StringBuilder s = new StringBuilder();
        for (int i = 0; i < w; ++i)
        {
            for (int j = 0; j < h; ++j)
            {
                s.Append(array[i,j]);
                s.Append("\t");
            }

            s.Append("\n");
        }

        return s.ToString();
    }
    
    public static string PrintTwoDimensionalArray<T>(T[][] array, int w, int h)
    {
        StringBuilder s = new StringBuilder();
        for (int i = 0; i < w; ++i)
        {
            for (int j = 0; j < h; ++j)
            {
                s.Append(array[i][j]);
                s.Append("\t");
            }

            s.Append("\n");
        }

        return s.ToString();
    }
}

public class MyObjectPool
{
    private readonly Stack<GameObject> stack;
    private readonly GameObject prefab;
    private readonly GameObject[] prefabs;
    private readonly int maxNum;

    public Action OnRelease;

    public MyObjectPool(GameObject prefab, int maxNum)
    {
        stack = new Stack<GameObject>(maxNum);
        this.prefab = prefab;
        this.maxNum = maxNum;
    }

    public MyObjectPool(GameObject[] prefabs, int maxNum)
    {
        stack = new Stack<GameObject>(maxNum);
        this.prefabs = prefabs;
        this.maxNum = maxNum;
    }

    public GameObject Get()
    {
        GameObject g;
        g = stack.Count > 0
            ? stack.Pop()
            : Object.Instantiate(!prefab ? prefabs[(int)(Random.value * prefabs.Length - 0.01f)] : prefab);

        g.SetActive(true);
        return g;
    }

    public void Release(GameObject g)
    {
        if (stack.Count < maxNum)
        {
            g.SetActive(false);
            stack.Push(g);
        }
        else
        {
            Object.Destroy(g);
        }
    }
}

#region MyEvent

public class MyEventCore
{
    private bool _joinFlag = false;

    public readonly List<Delegate> _actions = new();
    public int _index;
    private object[] _lastArgs;

    public Action EndAction;

    protected void Add(Delegate d) => _actions.Add(d);
    protected void Remove(Delegate d) => _actions.Remove(d);

    protected void Invoke(params object[] args)
    {
        _index = 0;
        _joinFlag = false;
        _lastArgs = args;
        
        Resume();
    }

    public void Resume()
    {
        _joinFlag = false;
        for (; _index < _actions.Count; ++_index)
        {
            if (_joinFlag) // to jump out
            {
                _joinFlag = false;
                return;
            }
            
            _actions[_index].DynamicInvoke(_lastArgs);
        }
        if (_joinFlag) // to jump out
        {
            _joinFlag = false;
            return;
        }
        EndAction?.Invoke();
    }

    public void Join() => _joinFlag = true;
}

public class MyEvent : MyEventCore
{
    public static MyEvent operator +(MyEvent e, Action a)
    {
        e.Add(a);
        return e;
    }

    public static MyEvent operator -(MyEvent e, Action a)
    {
        e.Remove(a);
        return e;
    }

    public void Invoke() => base.Invoke();
}

public class MyEvent<T1> : MyEventCore
{
    public static MyEvent<T1> operator +(MyEvent<T1> e, Action<T1> a)
    {
        e.Add(a);
        return e;
    }

    public static MyEvent<T1> operator -(MyEvent<T1> e, Action<T1> a)
    {
        e.Remove(a);
        return e;
    }

    public void Invoke(T1 arg1) => base.Invoke(arg1);
}

public class MyEvent<T1, T2> : MyEventCore
{
    public static MyEvent<T1, T2> operator +(MyEvent<T1, T2> e, Action<T1, T2> a)
    {
        e.Add(a);
        return e;
    }

    public static MyEvent<T1, T2> operator -(MyEvent<T1, T2> e, Action<T1, T2> a)
    {
        e.Remove(a);
        return e;
    }

    public void Invoke(T1 arg1, T2 arg2) => base.Invoke(arg1, arg2);
}

public class MyEvent<T1, T2, T3> : MyEventCore
{
    public static MyEvent<T1, T2, T3> operator +(MyEvent<T1, T2, T3> e, Action<T1, T2, T3> a)
    {
        e.Add(a);
        return e;
    }

    public static MyEvent<T1, T2, T3> operator -(MyEvent<T1, T2, T3> e, Action<T1, T2, T3> a)
    {
        e.Remove(a);
        return e;
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3) => base.Invoke(arg1, arg2, arg3);
}

public class MyEvent<T1, T2, T3, T4> : MyEventCore
{
    public static MyEvent<T1, T2, T3, T4> operator +(MyEvent<T1, T2, T3, T4> e, Action<T1, T2, T3, T4> a)
    {
        e.Add(a);
        return e;
    }

    public static MyEvent<T1, T2, T3, T4> operator -(MyEvent<T1, T2, T3, T4> e, Action<T1, T2, T3, T4> a)
    {
        e.Remove(a);
        return e;
    }

    public void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4) => base.Invoke(arg1, arg2, arg3, arg4);
}

#endregion

// # region MyEvent
// public class MyEvent
// {
//     public class MyEventJoin:Exception
//     {
//         public MyEventJoin(){}
//     }
//     
//     private readonly List<Action> _actions = new();
//     private int _index;
//
//     public static MyEvent operator +(MyEvent a,Action b)
//     {
//         a._actions.Add(b);
//         return a;
//     }
//
//     public static MyEvent operator -(MyEvent a, Action b)
//     {
//         for (int i = 0; i < a._actions.Count; i++)
//         {
//             if(Equals(a._actions[i],b))
//             {
//                 a._actions.RemoveAt(i);
//                 break;
//             }
//             
//         }
//
//         return a;
//     }
//
//     public void Invoke()
//     {
//         for (_index = 0; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index]();
//             }
//             catch (MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
//
//     public void Join()
//     {
//         throw new MyEventJoin();
//     }
//
//     public void Resume()
//     {
//         for (; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index]();
//             }
//             catch (MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
// }
//
// public class MyEvent<T1>
// {
//     private readonly List<Action<T1>> _actions = new();
//     private int _index;
//     
//     private T1 _param1;
//
//     public static MyEvent<T1> operator +(MyEvent<T1> a,Action<T1> b)
//     {
//         a._actions.Add(b);
//         return a;
//     }
//
//     public static MyEvent<T1> operator -(MyEvent<T1> a, Action<T1> b)
//     {
//         for (int i = 0; i < a._actions.Count; i++)
//         {
//             if(Equals(a._actions[i],b))
//             {
//                 a._actions.RemoveAt(i);
//                 break;
//             }
//             
//         }
//
//         return a;
//     }
//
//     public void Invoke(T1 p1)
//     {
//         _param1 = p1;
//         
//         for (_index = 0; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](p1);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
//
//     public void Join()
//     {
//         throw new MyEvent.MyEventJoin();
//     }
//
//     public void Resume()
//     {
//         for (; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](_param1);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
// }
//
// public class MyEvent<T1,T2>
// {
//     
//     private readonly List<Action<T1,T2>> _actions = new();
//     private int _index;
//     
//     private T1 _param1;
//     private T2 _param2;
//
//     public static MyEvent<T1,T2> operator +(MyEvent<T1,T2> a,Action<T1,T2> b)
//     {
//         a._actions.Add(b);
//         return a;
//     }
//
//     public static MyEvent<T1,T2> operator -(MyEvent<T1,T2> a, Action<T1,T2> b)
//     {
//         for (int i = 0; i < a._actions.Count; i++)
//         {
//             if(Equals(a._actions[i],b))
//             {
//                 a._actions.RemoveAt(i);
//                 break;
//             }
//             
//         }
//
//         return a;
//     }
//
//     public void Invoke(T1 p1, T2 p2)
//     {
//         _param1 = p1;
//         _param2 = p2;
//         for (_index = 0; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](p1, p2);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
//
//     public void Join()
//     {
//         throw new MyEvent.MyEventJoin();
//     }
//
//     public void Resume()
//     {
//         for (; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](_param1, _param2);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
// }
//
// public class MyEvent<T1,T2,T3>
// {
//     private readonly List<Action<T1,T2,T3>> _actions = new();
//     private int _index; 
//     
//     private T1 _param1;
//     private T2 _param2;
//     private T3 _param3;
//
//     public static MyEvent<T1,T2,T3> operator +(MyEvent<T1,T2,T3> a,Action<T1,T2,T3> b)
//     {
//         a._actions.Add(b);
//         return a;
//     }
//
//     public static MyEvent<T1,T2,T3> operator -(MyEvent<T1,T2,T3> a, Action<T1,T2,T3> b)
//     {
//         for (int i = 0; i < a._actions.Count; i++)
//         {
//             if(Equals(a._actions[i],b))
//             {
//                 a._actions.RemoveAt(i);
//                 break;
//             }
//             
//         }
//
//         return a;
//     }
//
//     public void Invoke(T1 p1, T2 p2, T3 p3)
//     {
//         _param1 = p1;
//         _param2 = p2;
//         _param3 = p3;
//         for (_index = 0; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](p1, p2, p3);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
//
//     public void Join()
//     {
//         throw new MyEvent.MyEventJoin();
//     }
//
//     public void Resume()
//     {
//         for (; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](_param1, _param2, _param3);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
// }
//
// public class MyEvent<T1,T2,T3,T4>
// {
//     private readonly List<Action<T1,T2,T3,T4>> _actions = new();
//     private int _index;
//     
//     private T1 _param1;
//     private T2 _param2;
//     private T3 _param3;
//     private T4 _param4;
//
//     public static MyEvent<T1,T2,T3,T4> operator +(MyEvent<T1,T2,T3,T4> a,Action<T1,T2,T3,T4> b)
//     {
//         a._actions.Add(b);
//         return a;
//     }
//
//     public static MyEvent<T1,T2,T3,T4> operator -(MyEvent<T1,T2,T3,T4> a, Action<T1,T2,T3,T4> b)
//     {
//         for (int i = 0; i < a._actions.Count; i++)
//         {
//             if(Equals(a._actions[i],b))
//             {
//                 a._actions.RemoveAt(i);
//                 break;
//             }
//             
//         }
//
//         return a;
//     }
//
//     public void Invoke(T1  p1, T2 p2, T3 p3, T4 p4)
//     {
//         _param1 = p1;
//         _param2 = p2;
//         _param3 = p3;
//         _param4 = p4;
//         for (_index = 0; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](p1, p2, p3, p4);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
//
//     public void Join()
//     {
//         throw new MyEvent.MyEventJoin();
//     }
//
//     public void Resume()
//     {
//         for (; _index < _actions.Count; ++_index)
//         {
//             try
//             {
//                 _actions[_index](_param1, _param2, _param3, _param4);
//             }
//             catch (MyEvent.MyEventJoin)
//             {
//                 ++_index;
//                 break;
//             }
//         }
//     }
// }
// #endregion