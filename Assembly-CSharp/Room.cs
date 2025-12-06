using System;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x02000389 RID: 905
public class Room : RoomInfo
{
	// Token: 0x06001E85 RID: 7813 RVA: 0x00091084 File Offset: 0x0008F284
	internal Room(string roomName, RoomOptions options) : base(roomName, null)
	{
		if (options == null)
		{
			options = new RoomOptions();
		}
		this.visibleField = options.isVisible;
		this.openField = options.isOpen;
		this.maxPlayersField = options.maxPlayers;
		this.autoCleanUpField = false;
		base.InternalCacheProperties(options.customRoomProperties);
		this.propertiesListedInLobby = options.customRoomPropertiesForLobby;
	}

	// Token: 0x17000473 RID: 1139
	// (get) Token: 0x06001E86 RID: 7814 RVA: 0x000910EC File Offset: 0x0008F2EC
	public new int playerCount
	{
		get
		{
			if (PhotonNetwork.playerList != null)
			{
				return PhotonNetwork.playerList.Length;
			}
			return 0;
		}
	}

	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x06001E87 RID: 7815 RVA: 0x00091104 File Offset: 0x0008F304
	// (set) Token: 0x06001E88 RID: 7816 RVA: 0x0009110C File Offset: 0x0008F30C
	public new string name
	{
		get
		{
			return this.nameField;
		}
		internal set
		{
			this.nameField = value;
		}
	}

	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x06001E89 RID: 7817 RVA: 0x00091118 File Offset: 0x0008F318
	// (set) Token: 0x06001E8A RID: 7818 RVA: 0x00091120 File Offset: 0x0008F320
	public new int maxPlayers
	{
		get
		{
			return (int)this.maxPlayersField;
		}
		set
		{
			if (!this.Equals(PhotonNetwork.room))
			{
				Debug.LogWarning("Can't set maxPlayers when not in that room.");
			}
			if (value > 255)
			{
				Debug.LogWarning("Can't set Room.maxPlayers to: " + value + ". Using max value: 255.");
				value = 255;
			}
			if (value != (int)this.maxPlayersField && !PhotonNetwork.offlineMode)
			{
				PhotonNetwork.networkingPeer.OpSetPropertiesOfRoom(new Hashtable
				{
					{
						byte.MaxValue,
						(byte)value
					}
				}, null, false);
			}
			this.maxPlayersField = (byte)value;
		}
	}

	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06001E8B RID: 7819 RVA: 0x000911BC File Offset: 0x0008F3BC
	// (set) Token: 0x06001E8C RID: 7820 RVA: 0x000911C4 File Offset: 0x0008F3C4
	public new bool open
	{
		get
		{
			return this.openField;
		}
		set
		{
			if (!this.Equals(PhotonNetwork.room))
			{
				Debug.LogWarning("Can't set open when not in that room.");
			}
			if (value != this.openField && !PhotonNetwork.offlineMode)
			{
				PhotonNetwork.networkingPeer.OpSetPropertiesOfRoom(new Hashtable
				{
					{
						253,
						value
					}
				}, null, false);
			}
			this.openField = value;
		}
	}

	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x06001E8D RID: 7821 RVA: 0x00091234 File Offset: 0x0008F434
	// (set) Token: 0x06001E8E RID: 7822 RVA: 0x0009123C File Offset: 0x0008F43C
	public new bool visible
	{
		get
		{
			return this.visibleField;
		}
		set
		{
			if (!this.Equals(PhotonNetwork.room))
			{
				Debug.LogWarning("Can't set visible when not in that room.");
			}
			if (value != this.visibleField && !PhotonNetwork.offlineMode)
			{
				PhotonNetwork.networkingPeer.OpSetPropertiesOfRoom(new Hashtable
				{
					{
						254,
						value
					}
				}, null, false);
			}
			this.visibleField = value;
		}
	}

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x06001E8F RID: 7823 RVA: 0x000912AC File Offset: 0x0008F4AC
	// (set) Token: 0x06001E90 RID: 7824 RVA: 0x000912B4 File Offset: 0x0008F4B4
	public string[] propertiesListedInLobby { get; private set; }

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x06001E91 RID: 7825 RVA: 0x000912C0 File Offset: 0x0008F4C0
	public bool autoCleanUp
	{
		get
		{
			return this.autoCleanUpField;
		}
	}

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x06001E92 RID: 7826 RVA: 0x000912C8 File Offset: 0x0008F4C8
	public string[] expectedUsers
	{
		get
		{
			return this.expectedUsersField;
		}
	}

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x06001E93 RID: 7827 RVA: 0x000912D0 File Offset: 0x0008F4D0
	// (set) Token: 0x06001E94 RID: 7828 RVA: 0x000912D8 File Offset: 0x0008F4D8
	protected internal int masterClientId
	{
		get
		{
			return this.masterClientIdField;
		}
		set
		{
			this.masterClientIdField = value;
		}
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x000912E4 File Offset: 0x0008F4E4
	public void SetCustomProperties(Hashtable propertiesToSet, Hashtable expectedValues = null, bool webForward = false)
	{
		if (propertiesToSet == null)
		{
			return;
		}
		Hashtable hashtable = propertiesToSet.StripToStringKeys();
		Hashtable hashtable2 = expectedValues.StripToStringKeys();
		bool flag = hashtable2 == null || hashtable2.Count == 0;
		if (!PhotonNetwork.offlineMode)
		{
			PhotonNetwork.networkingPeer.OpSetPropertiesOfRoom(hashtable, hashtable2, webForward);
		}
		if (PhotonNetwork.offlineMode || flag)
		{
			base.InternalCacheProperties(hashtable);
			NetworkingPeer.SendMonoMessage(PhotonNetworkingMessage.OnPhotonCustomRoomPropertiesChanged, new object[]
			{
				hashtable
			});
		}
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x0009135C File Offset: 0x0008F55C
	public void SetPropertiesListedInLobby(string[] propsListedInLobby)
	{
		Hashtable hashtable = new Hashtable();
		hashtable[250] = propsListedInLobby;
		PhotonNetwork.networkingPeer.OpSetPropertiesOfRoom(hashtable, null, false);
		this.propertiesListedInLobby = propsListedInLobby;
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x00091398 File Offset: 0x0008F598
	public void ClearExpectedUsers()
	{
		Hashtable hashtable = new Hashtable();
		hashtable[247] = null;
		PhotonNetwork.networkingPeer.OpSetPropertiesOfRoom(hashtable, null, false);
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x000913CC File Offset: 0x0008F5CC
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

	// Token: 0x06001E99 RID: 7833 RVA: 0x00091448 File Offset: 0x0008F648
	public new string ToStringFull()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.\ncustomProps: {5}", new object[]
		{
			this.nameField,
			(!this.visibleField) ? "hidden" : "visible",
			(!this.openField) ? "closed" : "open",
			this.maxPlayersField,
			this.playerCount,
			base.customProperties.ToStringFull()
		});
	}
}
