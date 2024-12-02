using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;


public class TestController : MonoBehaviour
{
    [SerializeField] GameObject _controlObj;
    

    AIMonster _EnemyObj;
	Vector3 _tagetPosition;
	bool _moveEnd;

    void Awake()
    {
        _EnemyObj = _controlObj.GetComponent<AIMonster>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            RaycastHit rHit;
            Ray r = Camera.main.ScreenPointToRay(Input.mousePosition);
            int mask = 1 << LayerMask.NameToLayer("Map");
            if (Physics.Raycast(r, out rHit, Mathf.Infinity, mask))
            {
                //Debug.Log(rHit.point);
                _EnemyObj.SetPosition(rHit.point);
				_tagetPosition = rHit.point;
				
			}

			
		}

		//Vector3 dir = _tagetPosition - _controlObj.transform.position;
		//_EnemyObj.Stop(dir);
		//if (dir.magnitude < 0.6 * Time.deltaTime)
		//{
		//	_EnemyObj.ChangeAniStateFromType(AniTypeChar.IDLE);
		//}

		
		

	}
}
