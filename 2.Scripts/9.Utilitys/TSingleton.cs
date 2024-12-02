using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TSingleton<T> : MonoBehaviour where T : TSingleton<T>  //where = 제한는주는방식 TSingleton<T>를상속받는애만사용가능하게제한

{
	static volatile T _uniqueInstance = null;                        //C#에서 쓸떄 MonoBehaviour 만없으면 된다. volatile 멀티쓰레드 동기화하기 위해
    static volatile GameObject _uniqueObject = null;

   protected TSingleton() // 생성자를 프로텍티드로하는 이유는 상속전용으로 하기 위해서이다. 
   {

   }

	public static T _instance
	{
		get {		
			if (_uniqueInstance == null)//인스턴스가없으면 생성
			{	
				lock (typeof(T)) //lock=다른곳에서쓰레드에서 사용중일때 변질안되게 잠궈두는거 
				{
					if (_uniqueObject == null)
					{
						_uniqueObject = new GameObject(typeof(T).Name, typeof(T));//받은애이름으로 컴포넌트생성하고
						_uniqueInstance = _uniqueObject.GetComponent<T>();//붙임
						_uniqueInstance.Init();//파괴불가로만들려고

					}
				}
			}

			return _uniqueInstance;
		}

	}

	protected virtual void Init()
    {
        DontDestroyOnLoad(gameObject);
    }    

}
