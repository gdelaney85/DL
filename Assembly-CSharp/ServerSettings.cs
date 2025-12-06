using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x0200038C RID: 908
[Serializable]
public class ServerSettings : ScriptableObject
{
	// Token: 0x06001EB2 RID: 7858 RVA: 0x000919C8 File Offset: 0x0008FBC8
	public void UseCloudBestRegion(string cloudAppid)
	{
		this.HostType = ServerSettings.HostingOption.BestRegion;
		this.AppID = cloudAppid;
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x000919D8 File Offset: 0x0008FBD8
	public void UseCloud(string cloudAppid)
	{
		this.HostType = ServerSettings.HostingOption.PhotonCloud;
		this.AppID = cloudAppid;
	}

	// Token: 0x06001EB4 RID: 7860 RVA: 0x000919E8 File Offset: 0x0008FBE8
	public void UseCloud(string cloudAppid, CloudRegionCode code)
	{
		this.HostType = ServerSettings.HostingOption.PhotonCloud;
		this.AppID = cloudAppid;
		this.PreferredRegion = code;
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x00091A00 File Offset: 0x0008FC00
	public void UseMyServer(string serverAddress, int serverPort, string application)
	{
		this.HostType = ServerSettings.HostingOption.SelfHosted;
		this.AppID = ((application == null) ? "master" : application);
		this.ServerAddress = serverAddress;
		this.ServerPort = serverPort;
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x00091A3C File Offset: 0x0008FC3C
	public override string ToString()
	{
		return string.Concat(new object[]
		{
			"ServerSettings: ",
			this.HostType,
			" ",
			this.ServerAddress
		});
	}

	// Token: 0x0400172D RID: 5933
	public ServerSettings.HostingOption HostType;

	// Token: 0x0400172E RID: 5934
	public ConnectionProtocol Protocol;

	// Token: 0x0400172F RID: 5935
	public string ServerAddress = string.Empty;

	// Token: 0x04001730 RID: 5936
	public int ServerPort = 5055;

	// Token: 0x04001731 RID: 5937
	public string AppID = string.Empty;

	// Token: 0x04001732 RID: 5938
	public CloudRegionCode PreferredRegion;

	// Token: 0x04001733 RID: 5939
	public CloudRegionFlag EnabledRegions = (CloudRegionFlag)(-1);

	// Token: 0x04001734 RID: 5940
	public bool JoinLobby;

	// Token: 0x04001735 RID: 5941
	public bool EnableLobbyStatistics;

	// Token: 0x04001736 RID: 5942
	public List<string> RpcList = new List<string>();

	// Token: 0x04001737 RID: 5943
	[HideInInspector]
	public bool DisableAutoOpenWizard;

	// Token: 0x0200038D RID: 909
	public enum HostingOption
	{
		// Token: 0x04001739 RID: 5945
		NotSet,
		// Token: 0x0400173A RID: 5946
		PhotonCloud,
		// Token: 0x0400173B RID: 5947
		SelfHosted,
		// Token: 0x0400173C RID: 5948
		OfflineMode,
		// Token: 0x0400173D RID: 5949
		BestRegion
	}
}
