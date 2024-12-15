//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//using Photon.Pun;
//using Photon.Realtime;

//public partial class PhotonMgr : MonoBehaviourPunCallbacks
//{
//    public void CreateLobbyRoom(string _strRoom = null)
//    {
//        if (null == _strRoom)
//            return;

//        PhotonNetwork.CreateRoom(_strRoom);

//        Debug.Log("CreateLobbyRoom = " + _strRoom);
//    }

//    public void RandomLobbyRoom()
//    {
//        PhotonNetwork.JoinRandomRoom();

//        Debug.Log("JoinRandomRoom = ");
//    }

//    public void JoinLobbyRoom(string _strRoom = null)
//    {
//        if (null == _strRoom)
//            return;

//        PhotonNetwork.JoinRoom(_strRoom);

//        Debug.Log("JoinLobbyRoom = " + _strRoom);
//    }

//    public void LeaveRoom(bool _bCom = true)
//    {
//        PhotonNetwork.LeaveRoom(_bCom);

//        Debug.Log("LeaveRoom = " + _bCom);
//    }

//    public void LeaveLobby()
//    {
//        PhotonNetwork.LeaveLobby();

//        Debug.Log(" LeaveLobby ");
//    }

//    public void SecretLobbyRoom(string _strRoom, byte _bySecret, byte _byMaxPlayer)
//    {
//        if (null == _strRoom)
//            return;

//        bool bOpen = _bySecret > 0 ? false : true;

//        RoomOptions roomoption = new RoomOptions() { IsVisible = bOpen, MaxPlayers = _byMaxPlayer };

//        if (null == roomoption)
//            return;

//        SharedObject.g_SceneMgr.m_LobbyRoomSelect.m_eOwner = eTEAM.eTEAM_PLAYER1;
//        SharedObject.g_SceneMgr.m_LobbyRoomSelect.m_strRoomName = _strRoom;
//        SharedObject.g_SceneMgr.m_LobbyRoomSelect.m_byCount = _byMaxPlayer;

//        PhotonNetwork.JoinOrCreateRoom(_strRoom, roomoption, null);
//    }

//    public override void OnRoomListUpdate(List<RoomInfo> roomList)
//    {
//        foreach (RoomInfo room in roomList)
//        {
//            //SharedObject.g_SceneMgr.InsertRoomInfo(
//            //room.Name, room.MaxPlayers, (byte)room.PlayerCount);

//            Debug.Log(" room = " + room.Name);
//        }
//    }

//    public override void OnJoinRoomFailed(short returnCode, string message)
//    {
//        base.OnJoinRoomFailed(returnCode, message);

//        Debug.Log("OnJoinRoomFailed = " + message);
//    }

//    public override void OnJoinRandomFailed(short returnCode, string message)
//    {
//        base.OnJoinRandomFailed(returnCode, message);

//        Debug.Log("OnJoinRandomFailed = " + message);
//    }

//    public void SendRoomEntry() //RPC
//    {
//        string str = SharedObject.g_SceneMgr.m_LobbyRoomSelect.m_eOwner.ToString();

//        PV.RPC("LobbyRoomEntry", RpcTarget.All,
//            SharedObject.g_SceneMgr.m_LobbyRoomSelect.m_eOwner, str);
//    }

//    public void SendRoomReady()
//    {
//        PV.RPC("LobbyRoomReady", RpcTarget.All,
//            SharedObject.g_SceneMgr.m_LobbyRoomSelect.m_eOwner);
//    }

//    public void SendStartInGame()//게임시작
//    {
//        PV.RPC("StartInGame", RpcTarget.All);
//    }

//    public override void OnJoinedRoom()//방을 정상적으로 만들면 호출되는곳
//    {
//        base.OnJoinedRoom();

//        //UI ROOM 처리

//        Debug.Log(" OnJoinedRoom ");
//    }

//    [PunRPC] // 
//    public void LobbyRoomEntry()
//    {
//    }
//}
