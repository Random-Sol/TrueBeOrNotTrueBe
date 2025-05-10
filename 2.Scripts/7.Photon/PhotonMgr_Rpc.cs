using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public partial class PhotonMgr : MonoBehaviourPunCallbacks
{
	[PunRPC]
	public void LobbyRoomEntry(bool _Owner, Player _Player) // 필요한 정보를 다 보낼수있다 
	{
	}

	[PunRPC]
	public void LobbyRoom()
	{
	}
}
