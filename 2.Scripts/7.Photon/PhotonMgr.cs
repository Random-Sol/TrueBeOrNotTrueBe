using UnityEngine;

using Photon.Pun;
using Photon.Realtime;
using System;

public partial class PhotonMgr : MonoBehaviourPunCallbacks 
{
    public PhotonView PV;
    public bool IsStart { get; set; }

    private void Awake()
    {
        if (Shared.PhotonMgr == null)
        {
            Shared.PhotonMgr = this;
            DontDestroyOnLoad(gameObject);
        }
        IsStart = false;

        PhotonNetwork.GameVersion = "1.0.0";
        PhotonNetwork.SendRate = 20;//통신속도 나누기 1000
        PhotonNetwork.SerializationRate = 10; //통신속도

        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnDisconnected(DisconnectCause cause)//실패 서버와 통신끝
    {
        base.OnDisconnected(cause);

        Debug.Log(" OnDisconnected " + cause);
    }

    public override void OnConnectedToMaster() // 첫번째로 붙는 서버가 마스터
    {
        base.OnConnectedToMaster();

        Debug.Log(" Photon OnConnectedToMaster ");

        PhotonNetwork.JoinLobby();
        
    }

    public override void OnJoinedLobby()
    {
        base.OnJoinedLobby();
        string userId = "";

        if (Shared.LoginManager != null && !string.IsNullOrEmpty(Shared.LoginManager.GetLoggedInID()))
        {
            userId = Shared.LoginManager.GetLoggedInID();
        }
        else
        {
            userId = "Guest_" + UnityEngine.Random.Range(1, 100);
        }

        PhotonNetwork.NickName = userId;
        CreateLobbyRoom("테스트");
    }

    public void OnLobby()//우리 로비에 진입시에 내가 호출하는 함수
    {
        PhotonNetwork.IsMessageQueueRunning = true;

        Debug.Log(" Photon OnLobby ");
    }

    //public void LeaveLobby()
    //{
    //    PhotonNetwork.LeaveLobby();
    //}
}

// 1일차 Photon 
// Connect->MasterServer->Lobby->Room 순이다.
// AppId, 지역, GameVersion 이 같으면 같은 MasterServer 에 입장하게 된다.
// 누군가가 A라는 방을 만들면 다른 누군가는 같은이름인 A라는 방을 만들 수 없다.
// 그러니, 코드를 짤 때, A라는 방을 만들건데, 입장에 Fail 하게 되면 JoinRoom(A) 로 하면 다른 누군가는 만들 수 있게된다. 
// using Photon.Pun;  네임스페이스를 추가하고
// MonoBehaviourPun 으로 상속받게 한다.
// 이걸 가지고 있으면, GetComponent 로 PhotonView 를 안가져와도 됨 or
// GetComponent로 선언후 받아오기