using System;
using System.Collections;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x020003A4 RID: 932
public class InRoomTime : MonoBehaviour
{
	// Token: 0x17000485 RID: 1157
	// (get) Token: 0x06001F04 RID: 7940 RVA: 0x000937CC File Offset: 0x000919CC
	public double RoomTime
	{
		get
		{
			uint roomTimestamp = (uint)this.RoomTimestamp;
			double num = roomTimestamp;
			return num / 1000.0;
		}
	}

	// Token: 0x17000486 RID: 1158
	// (get) Token: 0x06001F05 RID: 7941 RVA: 0x000937F0 File Offset: 0x000919F0
	public int RoomTimestamp
	{
		get
		{
			return (!PhotonNetwork.inRoom) ? 0 : (PhotonNetwork.ServerTimestamp - this.roomStartTimestamp);
		}
	}

	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x06001F06 RID: 7942 RVA: 0x00093810 File Offset: 0x00091A10
	public bool IsRoomTimeSet
	{
		get
		{
			return PhotonNetwork.inRoom && PhotonNetwork.room.customProperties.ContainsKey("#rt");
		}
	}

	// Token: 0x06001F07 RID: 7943 RVA: 0x00093834 File Offset: 0x00091A34
	internal IEnumerator SetRoomStartTimestamp()
	{
		if (this.IsRoomTimeSet || !PhotonNetwork.isMasterClient)
		{
			yield break;
		}
		if (PhotonNetwork.ServerTimestamp == 0)
		{
			yield return 0;
		}
		ExitGames.Client.Photon.Hashtable startTimeProp = new ExitGames.Client.Photon.Hashtable();
		startTimeProp["#rt"] = PhotonNetwork.ServerTimestamp;
		PhotonNetwork.room.SetCustomProperties(startTimeProp, null, false);
		yield break;
	}

	// Token: 0x06001F08 RID: 7944 RVA: 0x00093850 File Offset: 0x00091A50
	public void OnJoinedRoom()
	{
		base.StartCoroutine("SetRoomStartTimestamp");
	}

	// Token: 0x06001F09 RID: 7945 RVA: 0x00093860 File Offset: 0x00091A60
	public void OnMasterClientSwitched(PhotonPlayer newMasterClient)
	{
		base.StartCoroutine("SetRoomStartTimestamp");
	}

	// Token: 0x06001F0A RID: 7946 RVA: 0x00093870 File Offset: 0x00091A70
	public void OnPhotonCustomRoomPropertiesChanged(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
	{
		if (propertiesThatChanged.ContainsKey("#rt"))
		{
			this.roomStartTimestamp = (int)propertiesThatChanged["#rt"];
		}
	}

	// Token: 0x040017AB RID: 6059
	private const string StartTimeKey = "#rt";

	// Token: 0x040017AC RID: 6060
	private int roomStartTimestamp;
}
