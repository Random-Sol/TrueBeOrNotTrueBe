//using UnityEngine;

//using Photon.Pun;
//using Photon.Realtime;

//public partial class PhotonMgr : MonoBehaviourPunCallbacks
//{
//    public PhotonView PV;

//    private void Awake()
//    {
//        if (SharedObject.g_PhotonMgr == null)
//        {
//            SharedObject.g_PhotonMgr = this;

//            DontDestroyOnLoad(gameObject);
//        }

//        PhotonNetwork.GameVersion = "1.0.0";
//        PhotonNetwork.SendRate = 20;//통신속도 나누기 1000
//        PhotonNetwork.SerializationRate = 10; //통신속도

//        PhotonNetwork.ConnectUsingSettings();
//    }

//    public override void OnDisconnected(DisconnectCause cause)//실패 서버와 통신끝
//    {
//        base.OnDisconnected(cause);

//        Debug.Log(" OnDisconnected " + cause);
//    }

//    public override void OnConnectedToMaster() // 첫번째로 붙는 서버가 마스터
//    {
//        base.OnConnectedToMaster();

//        Debug.Log(" Photon OnConnectedToMaster ");

//        PhotonNetwork.JoinLobby();
//    }

//    public override void OnJoinedLobby()
//    {
//        base.OnJoinedLobby();

//        Debug.Log(" Photon OnJoinedLobby ");
//    }

//    public void OnLobby()//우리 로비에 진입시에 내가 호출하는 함수
//    {
//        PhotonNetwork.IsMessageQueueRunning = true;

//        Debug.Log(" Photon OnLobby ");
//    }
//}
