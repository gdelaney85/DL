using System;
using ExitGames.Client.Photon;

// Token: 0x02000377 RID: 887
public class RoomOptions
{
	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x06001D6E RID: 7534 RVA: 0x0008C8A0 File Offset: 0x0008AAA0
	// (set) Token: 0x06001D6F RID: 7535 RVA: 0x0008C8A8 File Offset: 0x0008AAA8
	public bool isVisible
	{
		get
		{
			return this.isVisibleField;
		}
		set
		{
			this.isVisibleField = value;
		}
	}

	// Token: 0x17000425 RID: 1061
	// (get) Token: 0x06001D70 RID: 7536 RVA: 0x0008C8B4 File Offset: 0x0008AAB4
	// (set) Token: 0x06001D71 RID: 7537 RVA: 0x0008C8BC File Offset: 0x0008AABC
	public bool isOpen
	{
		get
		{
			return this.isOpenField;
		}
		set
		{
			this.isOpenField = value;
		}
	}

	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x06001D72 RID: 7538 RVA: 0x0008C8C8 File Offset: 0x0008AAC8
	// (set) Token: 0x06001D73 RID: 7539 RVA: 0x0008C8D0 File Offset: 0x0008AAD0
	public bool cleanupCacheOnLeave
	{
		get
		{
			return this.cleanupCacheOnLeaveField;
		}
		set
		{
			this.cleanupCacheOnLeaveField = value;
		}
	}

	// Token: 0x17000427 RID: 1063
	// (get) Token: 0x06001D74 RID: 7540 RVA: 0x0008C8DC File Offset: 0x0008AADC
	public bool suppressRoomEvents
	{
		get
		{
			return this.suppressRoomEventsField;
		}
	}

	// Token: 0x17000428 RID: 1064
	// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0008C8E4 File Offset: 0x0008AAE4
	// (set) Token: 0x06001D76 RID: 7542 RVA: 0x0008C8EC File Offset: 0x0008AAEC
	public bool publishUserId
	{
		get
		{
			return this.publishUserIdField;
		}
		set
		{
			this.publishUserIdField = value;
		}
	}

	// Token: 0x04001688 RID: 5768
	private bool isVisibleField = true;

	// Token: 0x04001689 RID: 5769
	private bool isOpenField = true;

	// Token: 0x0400168A RID: 5770
	public byte maxPlayers;

	// Token: 0x0400168B RID: 5771
	public int PlayerTtl;

	// Token: 0x0400168C RID: 5772
	private bool cleanupCacheOnLeaveField = PhotonNetwork.autoCleanUpPlayerObjects;

	// Token: 0x0400168D RID: 5773
	public Hashtable customRoomProperties;

	// Token: 0x0400168E RID: 5774
	public string[] customRoomPropertiesForLobby = new string[0];

	// Token: 0x0400168F RID: 5775
	public string[] plugins;

	// Token: 0x04001690 RID: 5776
	private bool suppressRoomEventsField;

	// Token: 0x04001691 RID: 5777
	private bool publishUserIdField;
}
