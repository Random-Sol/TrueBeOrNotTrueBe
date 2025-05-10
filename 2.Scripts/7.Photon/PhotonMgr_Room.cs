using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Photon.Pun;
using Photon.Realtime;
using DefineEnums;
using static UnityEditor.Experimental.GraphView.GraphView;

public partial class PhotonMgr : MonoBehaviourPunCallbacks
{
    public void CreateLobbyRoom(string _strRoom = null)
    {
        if (null == _strRoom)
            return;
        if (PhotonNetwork.CreateRoom(_strRoom) == true)
        { 
        }
        else
        {
            PhotonNetwork.JoinRoom(_strRoom);
        }


        Debug.Log("CreateLobbyRoom = " + _strRoom);
       
    }

    public void RandomLobbyRoom()
    {
        PhotonNetwork.JoinRandomRoom();

        Debug.Log("JoinRandomRoom = ");
    }

    public void JoinLobbyRoom(string _strRoom = null)
    {
        if (null == _strRoom)
            return;

        PhotonNetwork.JoinRoom(_strRoom);

        Debug.Log("JoinLobbyRoom = " + _strRoom);
    }

    public void LeaveRoom(bool _bCom = true)
    {
        PhotonNetwork.LeaveRoom(_bCom);

        Debug.Log("LeaveRoom = " + _bCom);
    }

    public void LeaveLobby()
    {
        PhotonNetwork.LeaveLobby();

        Debug.Log(" LeaveLobby ");
    }

    public void SecretLobbyRoom(string _strRoom, byte _bySecret, byte _byMaxPlayer)
    {
        if (null == _strRoom)
            return;

        bool bOpen = _bySecret > 0 ? false : true;

        RoomOptions roomoption = new RoomOptions() { IsVisible = bOpen, MaxPlayers = _byMaxPlayer };

        if (null == roomoption)
            return;

        //Shared.g_SceneMgr.m_LobbyRoomSelect.m_eOwner = eTEAM.eTEAM_PLAYER1;
        //Shared.g_SceneMgr.m_LobbyRoomSelect.m_strRoomName = _strRoom;
        //Shared.g_SceneMgr.m_LobbyRoomSelect.m_byCount = _byMaxPlayer;

        PhotonNetwork.JoinOrCreateRoom(_strRoom, roomoption, null);
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (RoomInfo room in roomList)
        {
            //SharedObject.g_SceneMgr.InsertRoomInfo( // 여기에 ui만들어서 방들을 보여주는걸 만들어야한다.
            //room.Name, room.MaxPlayers, (byte)room.PlayerCount);

            Debug.Log(" room = " + room.Name);
        }
        
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        base.OnJoinRoomFailed(returnCode, message);

        Debug.Log("OnJoinRoomFailed = " + message);
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        base.OnJoinRandomFailed(returnCode, message);

        Debug.Log("OnJoinRandomFailed = " + message);
    }

    public void SendRoomEntry() //RPC
    {
		//string str = Shared.g_SceneMgr.m_LobbyRoomSelect.m_eOwner.ToString();

		//PV.RPC("LobbyRoomEntry", RpcTarget.All, Shared.g_SceneMgr.m_LobbyRoomSelect.m_eOwner, str);

		PV.RPC("LobbyRoomEntry", RpcTarget.All, true, Shared.SharedIngameManager.PlayerObj);
    }

    public void SendRoomReady()
    {
		//PV.RPC("LobbyRoomReady", RpcTarget.All, Shared.g_SceneMgr.m_LobbyRoomSelect.m_eOwner);
		PV.RPC("LobbyRoomEntry", RpcTarget.Others);
	}

    public void SendStartInGame()//게임시작
    {
        PV.RPC("StartInGame", RpcTarget.All);
    }

    public override void OnJoinedRoom()//방을 정상적으로 만들면 호출되는곳
    {
        base.OnJoinedRoom();

        //UI ROOM 처리
        
        Debug.Log(" OnJoinedRoom" );
        Shared.ResPoolManager.LoadResource(eSCENENAME.eSCENENAME_INGAMESCENE);
        Shared.UIManager.InitScene(); 
        Initset();


        IsStart = true;
    }


    void Initset()
    {
        Shared.SharedIngameManager.InitializeGame(1);
        Shared.SharedActionCamaraObj.Init();
    }
    
}
//충돌타입 aabb obb
