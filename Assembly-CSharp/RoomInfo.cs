using System;
using ExitGames.Client.Photon;

// Token: 0x0200038A RID: 906
public class RoomInfo
{
	// Token: 0x06001E9A RID: 7834 RVA: 0x000914D4 File Offset: 0x0008F6D4
	protected internal RoomInfo(string roomName, Hashtable properties)
	{
		this.InternalCacheProperties(properties);
		this.nameField = roomName;
	}

	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x06001E9B RID: 7835 RVA: 0x0009151C File Offset: 0x0008F71C
	// (set) Token: 0x06001E9C RID: 7836 RVA: 0x00091524 File Offset: 0x0008F724
	public bool removedFromList { get; internal set; }

	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x06001E9D RID: 7837 RVA: 0x00091530 File Offset: 0x0008F730
	// (set) Token: 0x06001E9E RID: 7838 RVA: 0x00091538 File Offset: 0x0008F738
	protected internal bool serverSideMasterClient { get; private set; }

	// Token: 0x1700047E RID: 1150
	// (get) Token: 0x06001E9F RID: 7839 RVA: 0x00091544 File Offset: 0x0008F744
	public Hashtable customProperties
	{
		get
		{
			return this.customPropertiesField;
		}
	}

	// Token: 0x1700047F RID: 1151
	// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x0009154C File Offset: 0x0008F74C
	public string name
	{
		get
		{
			return this.nameField;
		}
	}

	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x00091554 File Offset: 0x0008F754
	// (set) Token: 0x06001EA2 RID: 7842 RVA: 0x0009155C File Offset: 0x0008F75C
	public int playerCount { get; private set; }

	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x00091568 File Offset: 0x0008F768
	// (set) Token: 0x06001EA4 RID: 7844 RVA: 0x00091570 File Offset: 0x0008F770
	public bool isLocalClientInside { get; set; }

	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x0009157C File Offset: 0x0008F77C
	public byte maxPlayers
	{
		get
		{
			return this.maxPlayersField;
		}
	}

	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x00091584 File Offset: 0x0008F784
	public bool open
	{
		get
		{
			return this.openField;
		}
	}

	// Token: 0x17000484 RID: 1156
	// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x0009158C File Offset: 0x0008F78C
	public bool visible
	{
		get
		{
			return this.visibleField;
		}
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x00091594 File Offset: 0x0008F794
	public override bool Equals(object other)
	{
		RoomInfo roomInfo = other as RoomInfo;
		return roomInfo != null && this.name.Equals(roomInfo.nameField);
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x000915C4 File Offset: 0x0008F7C4
	public override int GetHashCode()
	{
		return this.nameField.GetHashCode();
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x000915D4 File Offset: 0x0008F7D4
	public override string ToString()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.", new object[]
		{
			this.nameField,
			(!this.visibleField) ? "hidden" : "visible",
			(!this.openField) ? "closed" : "open",
			this.maxPlayersField,
			this.playerCount
		});
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x00091650 File Offset: 0x0008F850
	public string ToStringFull()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.\ncustomProps: {5}", new object[]
		{
			this.nameField,
			(!this.visibleField) ? "hidden" : "visible",
			(!this.openField) ? "closed" : "open",
			this.maxPlayersField,
			this.playerCount,
			this.customPropertiesField.ToStringFull()
		});
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x000916DC File Offset: 0x0008F8DC
	protected internal void InternalCacheProperties(Hashtable propertiesToCache)
	{
		if (propertiesToCache == null || propertiesToCache.Count == 0 || this.customPropertiesField.Equals(propertiesToCache))
		{
			return;
		}
		if (propertiesToCache.ContainsKey(251))
		{
			this.removedFromList = (bool)propertiesToCache[251];
			if (this.removedFromList)
			{
				return;
			}
		}
		if (propertiesToCache.ContainsKey(255))
		{
			this.maxPlayersField = (byte)propertiesToCache[byte.MaxValue];
		}
		if (propertiesToCache.ContainsKey(253))
		{
			this.openField = (bool)propertiesToCache[253];
		}
		if (propertiesToCache.ContainsKey(254))
		{
			this.visibleField = (bool)propertiesToCache[254];
		}
		if (propertiesToCache.ContainsKey(252))
		{
			this.playerCount = (int)((byte)propertiesToCache[252]);
		}
		if (propertiesToCache.ContainsKey(249))
		{
			this.autoCleanUpField = (bool)propertiesToCache[249];
		}
		if (propertiesToCache.ContainsKey(248))
		{
			this.serverSideMasterClient = true;
			bool flag = this.masterClientIdField != 0;
			this.masterClientIdField = (int)propertiesToCache[248];
			if (flag)
			{
				PhotonNetwork.networkingPeer.UpdateMasterClient();
			}
		}
		if (propertiesToCache.ContainsKey(247))
		{
			this.expectedUsersField = (string[])propertiesToCache[247];
		}
		this.customPropertiesField.MergeStringKeys(propertiesToCache);
	}

	// Token: 0x0400171E RID: 5918
	private Hashtable customPropertiesField = new Hashtable();

	// Token: 0x0400171F RID: 5919
	protected byte maxPlayersField;

	// Token: 0x04001720 RID: 5920
	protected string[] expectedUsersField;

	// Token: 0x04001721 RID: 5921
	protected bool openField = true;

	// Token: 0x04001722 RID: 5922
	protected bool visibleField = true;

	// Token: 0x04001723 RID: 5923
	protected bool autoCleanUpField = PhotonNetwork.autoCleanUpPlayerObjects;

	// Token: 0x04001724 RID: 5924
	protected string nameField;

	// Token: 0x04001725 RID: 5925
	protected internal int masterClientIdField;
}
