using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;

namespace Photon
{
	// Token: 0x02000375 RID: 885
	public class PunBehaviour : MonoBehaviour, IPunCallbacks
	{
		// Token: 0x06001D4E RID: 7502 RVA: 0x0008C764 File Offset: 0x0008A964
		public virtual void OnConnectedToPhoton()
		{
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x0008C768 File Offset: 0x0008A968
		public virtual void OnLeftRoom()
		{
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x0008C76C File Offset: 0x0008A96C
		public virtual void OnMasterClientSwitched(PhotonPlayer newMasterClient)
		{
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x0008C770 File Offset: 0x0008A970
		public virtual void OnPhotonCreateRoomFailed(object[] codeAndMsg)
		{
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x0008C774 File Offset: 0x0008A974
		public virtual void OnPhotonJoinRoomFailed(object[] codeAndMsg)
		{
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x0008C778 File Offset: 0x0008A978
		public virtual void OnCreatedRoom()
		{
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x0008C77C File Offset: 0x0008A97C
		public virtual void OnJoinedLobby()
		{
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x0008C780 File Offset: 0x0008A980
		public virtual void OnLeftLobby()
		{
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x0008C784 File Offset: 0x0008A984
		public virtual void OnFailedToConnectToPhoton(DisconnectCause cause)
		{
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x0008C788 File Offset: 0x0008A988
		public virtual void OnDisconnectedFromPhoton()
		{
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x0008C78C File Offset: 0x0008A98C
		public virtual void OnConnectionFail(DisconnectCause cause)
		{
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0008C790 File Offset: 0x0008A990
		public virtual void OnPhotonInstantiate(PhotonMessageInfo info)
		{
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x0008C794 File Offset: 0x0008A994
		public virtual void OnReceivedRoomListUpdate()
		{
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0008C798 File Offset: 0x0008A998
		public virtual void OnJoinedRoom()
		{
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0008C79C File Offset: 0x0008A99C
		public virtual void OnPhotonPlayerConnected(PhotonPlayer newPlayer)
		{
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x0008C7A0 File Offset: 0x0008A9A0
		public virtual void OnPhotonPlayerDisconnected(PhotonPlayer otherPlayer)
		{
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x0008C7A4 File Offset: 0x0008A9A4
		public virtual void OnPhotonRandomJoinFailed(object[] codeAndMsg)
		{
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x0008C7A8 File Offset: 0x0008A9A8
		public virtual void OnConnectedToMaster()
		{
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x0008C7AC File Offset: 0x0008A9AC
		public virtual void OnPhotonMaxCccuReached()
		{
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x0008C7B0 File Offset: 0x0008A9B0
		public virtual void OnPhotonCustomRoomPropertiesChanged(Hashtable propertiesThatChanged)
		{
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x0008C7B4 File Offset: 0x0008A9B4
		public virtual void OnPhotonPlayerPropertiesChanged(object[] playerAndUpdatedProps)
		{
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x0008C7B8 File Offset: 0x0008A9B8
		public virtual void OnUpdatedFriendList()
		{
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0008C7BC File Offset: 0x0008A9BC
		public virtual void OnCustomAuthenticationFailed(string debugMessage)
		{
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x0008C7C0 File Offset: 0x0008A9C0
		public virtual void OnCustomAuthenticationResponse(Dictionary<string, object> data)
		{
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x0008C7C4 File Offset: 0x0008A9C4
		public virtual void OnWebRpcResponse(OperationResponse response)
		{
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0008C7C8 File Offset: 0x0008A9C8
		public virtual void OnOwnershipRequest(object[] viewAndPlayer)
		{
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0008C7CC File Offset: 0x0008A9CC
		public virtual void OnLobbyStatisticsUpdate()
		{
		}
	}
}
