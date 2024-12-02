using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static DefineEnums;

public class SpawnFactory : MonoBehaviour
{
    [Header("생성정보")]
    [SerializeField] float SpawnDelay = 5;      // 생성 시간
    [SerializeField] int GenerateCount = 1;     // 생성 개수
    [SerializeField] int MaxBugCount = 16;

    GameObject PrefebBug;

    int LoopCount;


    void Awake()
    {
        LoopCount = GenerateCount * 4;
    }

    void Start()
    {

    }

    void SpawnInsect()
    {
        float ScreenHalfH = Camera.main.orthographicSize;
        float ScreeenHalfW = ScreenHalfH * Camera.main.aspect;
        Vector3 pos = Vector3.zero;
        float angle = 0;

        for (int n = 0; n < LoopCount; n++)
        {
            // 위치와 방향을 지정한다.
            switch (n % 4)
            {
                case 0: // 좌
                    pos = new Vector3(-ScreeenHalfW, Random.Range(-ScreenHalfH, ScreenHalfH));
                    angle = -90;
                    break;
                case 1:// 우
                    pos = new Vector3(ScreeenHalfW, Random.Range(-ScreenHalfH, ScreenHalfH));
                    angle = 90;
                    break;
                case 2:// 위
                    pos = new Vector3(Random.Range(-ScreeenHalfW, ScreeenHalfW), ScreenHalfH);
                    angle = 180;
                    break;
                case 3:// 아래
                    pos = new Vector3(Random.Range(-ScreeenHalfW, ScreeenHalfW), -ScreenHalfH);
                    angle = 0;
                    break;
            }
            GameObject go = Instantiate(PrefebBug, pos, Quaternion.Euler(0, 0, angle));
        }
    }

    public void IniteDate()
    {
        PrefebBug = new GameObject();
        PrefebBug = Shared.SharedResourcePoolManager.GetPrefabBugFromType(INSECTTYPE.INSECTTYPE_YellowSpider);
    }

    public void StartSpawn()
    {
        InvokeRepeating("SpawnInsect", 0.1f, SpawnDelay);
    }

    public void StopSpawn()
    {
        CancelInvoke("SpawnInsect");
    }

    
}
