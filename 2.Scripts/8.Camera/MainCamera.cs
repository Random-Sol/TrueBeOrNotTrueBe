using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class MainCamera : MonoBehaviour
{
    public bool CameraShake = false;

    Transform ShakeTr;
    [SerializeField ]float LeftBoundary = -20f;
    [SerializeField] float RightBoundary = 20f;

    public class cShakeInfo
    {
        public float StartDelay;
        public bool UseTotalTime;
        public float TotalTime;
        public Vector3 Dest;
        public Vector3 Shake;
        public Vector3 Dir;

        public float RemainDist;
        public float RemainCountDis;

        public bool UseCount;
        public int Count;

        public float Veclocity;

        public bool UseDamping;
        public float Damping;
        public float DampingTime;
    }

    cShakeInfo ShakeInfo = new cShakeInfo();

    Vector3 OrgPos;

    float FovX = 0.2f; // field of view
    float FovY = 0.2f;

    private void Awake()
    {
        Shared.MainCamera = this;
        OrgPos = transform.position;

        InitShake();
    }

    private void Update()
    {
        //if (Input.GetKey(KeyCode.E))
        //{
        //    Shake(1);
        //}
    }

    protected void InitShake()
    {
        ShakeTr = transform.parent;
        CameraShake = false;
    }

    protected void ResetShakeTr()
    {
        ShakeTr.localPosition = Vector3.zero;
        CameraShake = false;

        CameraLimit();
    }
    
    void CameraLimit(bool OrgPosY = false) // false는 y축이동허용 true는 고정
    {
        Vector3 camera = OrgPos;

        if (camera.x - FovX < 1/*Shared.Zone.LEFT*/)  // Zone은  Shared.Zone.LEFT,RIGHT 1씩 확인
            camera.x = 1 + FovX; 
        else if (camera.x + FovX > 1/*Shared.Zone.RIGHT*/)
            camera.x = 1/*Shared.Zone.RIGHT*/ - FovX;

        if (OrgPosY)
            camera.y = OrgPos.y;
    }

    public void Shake( float time )
    {
        //if (false == IsFallowMe)
        //    return;

        ShakeInfo.StartDelay = 0f;
        ShakeInfo.TotalTime = /*3f*/time;
        ShakeInfo.UseTotalTime = true;

        //ShakeInfo.Shake = new Vector3(0.2f, 0.2f, 0f);
        ShakeInfo.Shake = new Vector3(0.2f, 0.2f, 0f);

        ShakeInfo.Dest = ShakeInfo.Shake;
        ShakeInfo.Dir = ShakeInfo.Shake;
        ShakeInfo.Dir.Normalize();

        ShakeInfo.RemainDist = ShakeInfo.Shake.magnitude;
        ShakeInfo.RemainCountDis = float.MaxValue;  

        ShakeInfo.Veclocity = /*8*/6;

        ShakeInfo.Damping = 0.5f;  // 흔들림이 점차 줄어드는
        ShakeInfo.UseDamping = true;

        ShakeInfo.DampingTime = ShakeInfo.RemainDist / ShakeInfo.Veclocity;

        ShakeInfo.Count =4;
        ShakeInfo.UseCount = true;

        StopCoroutine("ShakeCoroutine");
        ResetShakeTr();
        StartCoroutine("ShakeCoroutine");
    }

    IEnumerator ShakeCoroutine()
    {
        // 카메라 쉐이크 시작
        CameraShake = true;

        float dt, dist;

        // 시작 딜레이가 있다면 대기
        if (ShakeInfo.StartDelay > 0)
            yield return new WaitForSeconds(ShakeInfo.StartDelay);

        while (true)
        {
            // 프레임당 시간과 이동할 거리 계산
            dt = Time.fixedDeltaTime;
            dist = dt * ShakeInfo.Veclocity;

            // 남은 거리가 있다면 카메라 이동
            if ((ShakeInfo.RemainDist -= dist) > 0)
            {
                // 현재 방향으로 카메라 이동
                ShakeTr.localPosition += ShakeInfo.Dir * dist;

                // 왼쪽 경계 체크 및 보정
                    //float rc = transform.position.x - FovX - /*Shared.Zone.LEFT*/1;
                    //if (rc < 0)
                    //    ShakeTr.localPosition += new Vector3(-rc, 0, 0);

                    //// 오른쪽 경계 체크 및 보정
                    //rc = 1/*Shared.Zone.RIGHT*/ - (transform.position.x + FovX);
                    //if (rc < 0)
                    //    ShakeTr.localPosition += new Vector3(rc, 0, 0);

                // 카메라 위치 제한
                CameraLimit(true);

                // 반복 횟수 체크
                if (ShakeInfo.UseCount)
                {
                    if ((ShakeInfo.RemainCountDis -= dist) < 0)
                    {
                        ShakeInfo.RemainCountDis = float.MaxValue;
                        // 반복 횟수 감소, 모두 소진시 종료
                        if (--ShakeInfo.Count < 0)
                            break;
                    }
                }
            }
            else
            {
                // 댐핑(감쇠) 효과 적용
                if (ShakeInfo.UseDamping)
                {
                    float distdamping = Mathf.Max(ShakeInfo.Damping * ShakeInfo.DampingTime,
                        ShakeInfo.Damping * dt);

                    // 댐핑 적용하여 흔들림 감소
                    if (ShakeInfo.Shake.magnitude > distdamping)
                        ShakeInfo.Shake -= ShakeInfo.Dir * distdamping;
                    else
                    {
                        // 마지막 반복으로 설정
                        ShakeInfo.UseCount = true;
                        ShakeInfo.Count = 1;
                    }
                }

                // 목표 위치로 이동
                ShakeTr.localPosition = ShakeInfo.Dest - ShakeInfo.Dir * (-ShakeInfo.RemainDist);

                // 경계 체크 및 보정
                //float rc = transform.position.x - FovX - /*Shared.Zone.LEFT*/1;
                //if (rc < 0)
                //    ShakeTr.localPosition += new Vector3(-rc, 0, 0);

                //rc = /*Shared.Zone.RIGHT*/1 - (transform.position.x + FovX);
                //if (rc < 0)
                //    ShakeTr.localPosition += new Vector3(rc, 0, 0);

                // 카메라 위치 제한
                CameraLimit(true);

                // 방향 전환 및 다음 이동 준비
                ShakeInfo.Shake = -ShakeInfo.Shake;
                ShakeInfo.Dest = ShakeInfo.Shake;
                ShakeInfo.Dir = -ShakeInfo.Dir;

                // 다음 이동을 위한 거리 계산
                float len = ShakeInfo.Shake.magnitude;
                ShakeInfo.RemainCountDis = len + ShakeInfo.RemainDist;
                ShakeInfo.RemainDist += len * 2f;
                ShakeInfo.DampingTime = ShakeInfo.RemainDist / ShakeInfo.Veclocity;

                // 최소 이동 거리보다 작으면 종료
                if (ShakeInfo.RemainDist < dist)
                    break;
            }

            // 전체 시간 체크
            if (ShakeInfo.UseTotalTime && (ShakeInfo.TotalTime -= dt) < 0)
                break;

            // 다음 물리 프레임까지 대기
            yield return new WaitForFixedUpdate();
        }

        // 쉐이크 종료 및 초기화
        ResetShakeTr();
        yield break;
    }

}
