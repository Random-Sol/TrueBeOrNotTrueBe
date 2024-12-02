using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TSingleton<T> : MonoBehaviour where T : TSingleton<T>  

{
    static volatile T UniqueInstance = null; 
    static volatile GameObject UniqueObject = null;

    protected TSingleton() 
    {

    }

    public static T Instance
    {
        get
        {
            if (UniqueInstance == null)

            {
                lock (typeof(T)) 
                {
                    if (UniqueObject == null)
                    {
                        UniqueObject = new GameObject(typeof(T).Name, typeof(T));
                        UniqueInstance = UniqueObject.GetComponent<T>();
                        UniqueInstance.Init();

                    }
                }
            }

            return UniqueInstance;
        }

    }

    protected virtual void Init()
    {
        DontDestroyOnLoad(gameObject);
    }

}
