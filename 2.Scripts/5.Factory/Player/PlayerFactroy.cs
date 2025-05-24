using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Unity.Mathematics;

public class PlayerFactroy : ObjFatory
{
    private GameObject PlayerObj; // 현재 생성된 플레이어 인스턴스 참조 저장
    private static List<Transform> SpawnPoints = new List<Transform>();
    private static List<bool> UsedSpawnPoints = new List<bool>();
    private static GameObject PlayerStartObject;
    public static void InitializeSpawnPoints()
    {
        PlayerStartObject = GameObject.Find("PlayerStart");
        if (PlayerStartObject != null)
        {
            SpawnPoints.Clear();
            UsedSpawnPoints.Clear();
            foreach (Transform child in PlayerStartObject.transform)
            {
                SpawnPoints.Add(child);
                UsedSpawnPoints.Add(false);
            }
        }
        else
        {
            Debug.LogError("PlayerStart가 씬에 없음");
        }
    }
    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1)
    {
        if (PlayerObj != null)
        {
            return PlayerObj; // 이미 생성된 플레이어가 있다면 반환
        }

        int spawnIndex = GetAvailableSpawnPoint();
        if (spawnIndex == -1)
        {
            Debug.LogError("가능한 스폰장소가 없음");
            return null;
        }

        ePLAYERTYPE type = (ePLAYERTYPE)_CharIndex;

        PlayerObj = PhotonNetwork.Instantiate("Characters/PlayerObj", SpawnPoints[spawnIndex].position, Quaternion.identity, 0 );
        UsedSpawnPoints[spawnIndex] = true;

        if (PlayerStartObject != null)
            PlayerObj.transform.SetParent(PlayerStartObject.transform, true);

        SetupPlayer(PlayerObj, type);

        return PlayerObj;
    }

    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1, Transform _Parent = null) // 플레이어는 단일 인스턴스이므로 SetObject는 사용하지 않음
    {
        Debug.LogWarning("PlayerFactory는 사용 SetObject 사용안함");
    }

    public override GameObject GetObject(string _Name, int _Index)
    {
        return PlayerObj;   // 현재 생성된 플레이어 Obj 반환
    }

    private void SetupPlayer(GameObject player, ePLAYERTYPE type)
    {
        switch (type)
        {
            case ePLAYERTYPE.ePLAYERTYPE_GUNNER:
                // 플레이어 초기 설정
                break;
        }
    }
    private int GetAvailableSpawnPoint()
    {
        for (int i = 0; i < UsedSpawnPoints.Count; i++)
        {
            if (!UsedSpawnPoints[i])
            {
                return i;
            }
        }
        return -1;
    }

    public static void ReleaseSpawnPoint(Vector3 position)
    {
        for (int i = 0; i < SpawnPoints.Count; i++)
        {
            if (SpawnPoints[i].position == position)
            {
                UsedSpawnPoints[i] = false;
                break;
            }
        }
    }
}