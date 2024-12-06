using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using Unity.VisualScripting;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UIElements;

public class ActionCamaraObj : MonoBehaviour
{
    
    [Header("효과액션 정보")]
    [SerializeField] float Roughness = 10; // 숫자가 크면 여러번 흔들린다.
    [SerializeField] float MagniRange = 0.5f; // 숫자가 크면 크게 흔들린다.
    [Header("설정 정보")]
    [SerializeField] Vector3 OffSetVector3;
    [SerializeField] Quaternion OffSetQuaternion;

    bool IsShaking;
    bool IsTakeTurn = false;
    int NowIndex;
    float CamSpeed = 22f;
    float RotSpeed = 60f;
    float CamDistance = 2f;

    Transform ExamineLookAtPoint;
    List<Vector3> ExaminePositionList;
    Vector3 NextPosition;
    GameObject PlayerObj;
    Vector3 TargetPos;
    Vector3 TargetRot;

    public Camera MyCam { get { return GetComponent<Camera>(); } }

    private void Update() // fixed는 동기화하는곳에서 쓰는것이 좋다.
    {
        if (Shared.IngameManager.CurrentState == eINGAMESTATE.eINGAMESTATE_MAPEXAMINECAMERA)
        {
            if (IsTakeTurn) // 한바퀴돌면 트루 천천히 내려간뒤 플레이어 보는방향으로 간다음 래디게임으로 넘어간다. 팁 
            {
				GameObject go = GameObject.FindGameObjectWithTag("PlayerStart");
                NextPosition = go.transform.position + OffSetVector3;
				transform.position = Vector3.Lerp(transform.position, NextPosition, Time.deltaTime );
                transform.rotation = Quaternion.Lerp(transform.rotation, OffSetQuaternion, Time.deltaTime);
                if (Vector3.Distance(NextPosition, transform.position) < Time.deltaTime)
				{
                    Shared.IngameManager.StartGame();
				}
			}
            else
            {
				if (Vector3.Distance(NextPosition, transform.position) < Time.deltaTime * 2)
				{
                    NextPosition = NextCameraPosition();
				}
				transform.position = Vector3.MoveTowards(transform.position, NextPosition, Time.deltaTime * 40);
                
                if (Vector3.Distance(NextPosition, ExaminePositionList[0]) < Time.deltaTime)
                {
                    IsTakeTurn = true;
                }
                transform.LookAt(ExamineLookAtPoint);
            }
        }



    }

    private void LateUpdate() // 플레이어가 돈다음에 움직이게하기위해서 late업데이트에
    {
        if (Shared.IngameManager.CurrentState == eINGAMESTATE.eINGAMESTATE_PLAY) // SRT 3D공간에서 계산한는순서 
        {
            TargetPos = Shared.SharedIngameManager.PlayerObj.transform.position - transform.forward * CamDistance;
            TargetRot = new Vector3(transform.rotation.eulerAngles.x, Shared.SharedIngameManager.PlayerObj.transform.rotation.eulerAngles.y, 0);

            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(TargetRot), RotSpeed * Time.deltaTime); // Quaternion쓰는이유는 짐벌락이 발생하는 곳은 Quaternion 끼는현상을해결
            TargetPos.y += OffSetVector3.y;
            transform.position = Vector3.Lerp(transform.position, TargetPos, Time.deltaTime * CamSpeed);
            // 케릭턴나 카메라는 Quaternion을 쓴다 Quaternion이 rotationq보다 느리다..
        }
    }



    public void SetPositions(Transform _Root, int _StartIndex = 0)
    {
        ExaminePositionList = new List<Vector3>();
        ExamineLookAtPoint = _Root;

        for (int n = 0; n < _Root.childCount; n++)
        {
            ExaminePositionList.Add(_Root.GetChild(n).position);
        }

        transform.position = ExaminePositionList[_StartIndex];
        transform.LookAt(ExamineLookAtPoint);
        NowIndex = _StartIndex + 1;
        NextPosition = ExaminePositionList[NowIndex];
    }

    Vector3 NextCameraPosition()
    {
        int nextIndex = 0;

        if (++NowIndex >= ExaminePositionList.Count)
        {
            nextIndex = 0;
        }
        else
        {
            nextIndex = NowIndex;
        }
        return ExaminePositionList[nextIndex];
    }

    public void StartHitShake(float _Duration)// 테스트방법
    {
        if (IsShaking)
        {
            return;
        }
        IsShaking = true; // 한번맞고 끝나야 시작하게끔 넣었다
        StartCoroutine(HitShake(_Duration));
    }
    IEnumerator HitShake(float _Duration) // 지속시간 duration
    {
        float halfDuration = _Duration / 2;
        float elapsed = 0;
        float tick = Random.Range(-10f, 10f);
        Vector3 originPos = transform.position;
        
        while (elapsed < _Duration)
        {
            float x = Mathf.PerlinNoise(tick, 0) - 0.5f; // perlinNoise 연속적인 일련의 의사 난수 값을 생성하는 알고리즘으로 유기적인 모양의 노이즈를 생성한다; 
            float y = Mathf.PerlinNoise(0, tick) - 0.5f; // 랜덤레인지로 해도 괜찮다 좀더 난수를 많이 일으키기위해 했다.
            
            tick += Time.deltaTime * Roughness; //
            elapsed += Time.deltaTime / halfDuration; //

            transform.position += new Vector3(x, y, 0) * MagniRange * Mathf.PingPong(elapsed,halfDuration); // 핑퐁을 이용해 -+를 만들어 흔들리는 효과 핑퐁이없으면 한쪽으로만 움직인다.
            // 지금 카메라가 흔들렸다 안흔들렸다함 왜지?

            yield return null;
        }

        IsShaking = false;
        transform.position = originPos;
        yield return null;
    }
}
