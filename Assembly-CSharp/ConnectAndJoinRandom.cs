using System;
using Photon;
using UnityEngine;

// Token: 0x020003A0 RID: 928
public class ConnectAndJoinRandom : Photon.MonoBehaviour
{
	// Token: 0x06001EED RID: 7917 RVA: 0x0009311C File Offset: 0x0009131C
	public virtual void Start()
	{
		PhotonNetwork.autoJoinLobby = false;
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x00093124 File Offset: 0x00091324
	public virtual void Update()
	{
		if (this.ConnectInUpdate && this.AutoConnect && !PhotonNetwork.connected)
		{
			Debug.Log("Update() was called by Unity. Scene is loaded. Let's connect to the Photon Master Server. Calling: PhotonNetwork.ConnectUsingSettings();");
			this.ConnectInUpdate = false;
			PhotonNetwork.ConnectUsingSettings(this.Version + "." + SceneManagerHelper.ActiveSceneBuildIndex);
		}
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x00093188 File Offset: 0x00091388
	public virtual void OnConnectedToMaster()
	{
		Debug.Log("OnConnectedToMaster() was called by PUN. Now this client is connected and could join a room. Calling: PhotonNetwork.JoinRandomRoom();");
		PhotonNetwork.JoinRandomRoom();
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x0009319C File Offset: 0x0009139C
	public virtual void OnJoinedLobby()
	{
		Debug.Log("OnJoinedLobby(). This client is connected and does get a room-list, which gets stored as PhotonNetwork.GetRoomList(). This script now calls: PhotonNetwork.JoinRandomRoom();");
		PhotonNetwork.JoinRandomRoom();
	}

	// Token: 0x06001EF1 RID: 7921 RVA: 0x000931B0 File Offset: 0x000913B0
	public virtual void OnPhotonRandomJoinFailed()
	{
		Debug.Log("OnPhotonRandomJoinFailed() was called by PUN. No random room available, so we create one. Calling: PhotonNetwork.CreateRoom(null, new RoomOptions() {maxPlayers = 4}, null);");
		PhotonNetwork.CreateRoom(null, new RoomOptions
		{
			maxPlayers = 4
		}, null);
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x000931E0 File Offset: 0x000913E0
	public virtual void OnFailedToConnectToPhoton(DisconnectCause cause)
	{
		Debug.LogError("Cause: " + cause);
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x000931F8 File Offset: 0x000913F8
	public void OnJoinedRoom()
	{
		Debug.Log("OnJoinedRoom() called by PUN. Now this client is in a room. From here on, your game would be running. For reference, all callbacks are listed in enum: PhotonNetworkingMessage");
	}

	// Token: 0x04001799 RID: 6041
	public bool AutoConnect = true;

	// Token: 0x0400179A RID: 6042
	public byte Version = 1;

	// Token: 0x0400179B RID: 6043
	private bool ConnectInUpdate = true;
}
