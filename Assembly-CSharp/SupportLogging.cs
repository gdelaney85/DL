using System;
using System.Text;
using UnityEngine;

// Token: 0x020003BE RID: 958
public class SupportLogging : MonoBehaviour
{
	// Token: 0x06001F61 RID: 8033 RVA: 0x00095334 File Offset: 0x00093534
	public void Start()
	{
		if (this.LogTrafficStats)
		{
			base.InvokeRepeating("LogStats", 10f, 10f);
		}
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x00095364 File Offset: 0x00093564
	protected void OnApplicationPause(bool pause)
	{
		Debug.Log(string.Concat(new object[]
		{
			"SupportLogger OnApplicationPause: ",
			pause,
			" connected: ",
			PhotonNetwork.connected
		}));
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x000953A8 File Offset: 0x000935A8
	public void OnApplicationQuit()
	{
		base.CancelInvoke();
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x000953B0 File Offset: 0x000935B0
	public void LogStats()
	{
		if (this.LogTrafficStats)
		{
			Debug.Log("SupportLogger " + PhotonNetwork.NetworkStatisticsToString());
		}
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x000953D4 File Offset: 0x000935D4
	private void LogBasics()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SupportLogger Info: PUN {0}: ", "1.69");
		stringBuilder.AppendFormat("AppID: {0}*** GameVersion: {1} ", PhotonNetwork.networkingPeer.mAppId.Substring(0, 8), PhotonNetwork.networkingPeer.mAppVersionPun);
		stringBuilder.AppendFormat("Server: {0}. Region: {1} ", PhotonNetwork.ServerAddress, PhotonNetwork.networkingPeer.CloudRegion);
		stringBuilder.AppendFormat("HostType: {0} ", PhotonNetwork.PhotonServerSettings.HostType);
		Debug.Log(stringBuilder.ToString());
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x00095468 File Offset: 0x00093668
	public void OnConnectedToPhoton()
	{
		Debug.Log("SupportLogger OnConnectedToPhoton().");
		this.LogBasics();
		if (this.LogTrafficStats)
		{
			PhotonNetwork.NetworkStatisticsEnabled = true;
		}
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x0009548C File Offset: 0x0009368C
	public void OnFailedToConnectToPhoton(DisconnectCause cause)
	{
		Debug.Log("SupportLogger OnFailedToConnectToPhoton(" + cause + ").");
		this.LogBasics();
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x000954BC File Offset: 0x000936BC
	public void OnJoinedLobby()
	{
		Debug.Log("SupportLogger OnJoinedLobby(" + PhotonNetwork.lobby + ").");
	}

	// Token: 0x06001F69 RID: 8041 RVA: 0x000954D8 File Offset: 0x000936D8
	public void OnJoinedRoom()
	{
		Debug.Log(string.Concat(new object[]
		{
			"SupportLogger OnJoinedRoom(",
			PhotonNetwork.room,
			"). ",
			PhotonNetwork.lobby,
			" GameServer:",
			PhotonNetwork.ServerAddress
		}));
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x00095528 File Offset: 0x00093728
	public void OnCreatedRoom()
	{
		Debug.Log(string.Concat(new object[]
		{
			"SupportLogger OnCreatedRoom(",
			PhotonNetwork.room,
			"). ",
			PhotonNetwork.lobby,
			" GameServer:",
			PhotonNetwork.ServerAddress
		}));
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x00095578 File Offset: 0x00093778
	public void OnLeftRoom()
	{
		Debug.Log("SupportLogger OnLeftRoom().");
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x00095584 File Offset: 0x00093784
	public void OnDisconnectedFromPhoton()
	{
		Debug.Log("SupportLogger OnDisconnectedFromPhoton().");
	}

	// Token: 0x040017E7 RID: 6119
	public bool LogTrafficStats;
}
