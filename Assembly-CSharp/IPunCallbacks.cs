using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;

// Token: 0x02000372 RID: 882
public interface IPunCallbacks
{
	// Token: 0x06001D2E RID: 7470
	void OnConnectedToPhoton();

	// Token: 0x06001D2F RID: 7471
	void OnLeftRoom();

	// Token: 0x06001D30 RID: 7472
	void OnMasterClientSwitched(PhotonPlayer newMasterClient);

	// Token: 0x06001D31 RID: 7473
	void OnPhotonCreateRoomFailed(object[] codeAndMsg);

	// Token: 0x06001D32 RID: 7474
	void OnPhotonJoinRoomFailed(object[] codeAndMsg);

	// Token: 0x06001D33 RID: 7475
	void OnCreatedRoom();

	// Token: 0x06001D34 RID: 7476
	void OnJoinedLobby();

	// Token: 0x06001D35 RID: 7477
	void OnLeftLobby();

	// Token: 0x06001D36 RID: 7478
	void OnFailedToConnectToPhoton(DisconnectCause cause);

	// Token: 0x06001D37 RID: 7479
	void OnConnectionFail(DisconnectCause cause);

	// Token: 0x06001D38 RID: 7480
	void OnDisconnectedFromPhoton();

	// Token: 0x06001D39 RID: 7481
	void OnPhotonInstantiate(PhotonMessageInfo info);

	// Token: 0x06001D3A RID: 7482
	void OnReceivedRoomListUpdate();

	// Token: 0x06001D3B RID: 7483
	void OnJoinedRoom();

	// Token: 0x06001D3C RID: 7484
	void OnPhotonPlayerConnected(PhotonPlayer newPlayer);

	// Token: 0x06001D3D RID: 7485
	void OnPhotonPlayerDisconnected(PhotonPlayer otherPlayer);

	// Token: 0x06001D3E RID: 7486
	void OnPhotonRandomJoinFailed(object[] codeAndMsg);

	// Token: 0x06001D3F RID: 7487
	void OnConnectedToMaster();

	// Token: 0x06001D40 RID: 7488
	void OnPhotonMaxCccuReached();

	// Token: 0x06001D41 RID: 7489
	void OnPhotonCustomRoomPropertiesChanged(Hashtable propertiesThatChanged);

	// Token: 0x06001D42 RID: 7490
	void OnPhotonPlayerPropertiesChanged(object[] playerAndUpdatedProps);

	// Token: 0x06001D43 RID: 7491
	void OnUpdatedFriendList();

	// Token: 0x06001D44 RID: 7492
	void OnCustomAuthenticationFailed(string debugMessage);

	// Token: 0x06001D45 RID: 7493
	void OnCustomAuthenticationResponse(Dictionary<string, object> data);

	// Token: 0x06001D46 RID: 7494
	void OnWebRpcResponse(OperationResponse response);

	// Token: 0x06001D47 RID: 7495
	void OnOwnershipRequest(object[] viewAndPlayer);

	// Token: 0x06001D48 RID: 7496
	void OnLobbyStatisticsUpdate();
}
