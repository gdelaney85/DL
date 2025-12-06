using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x0200037F RID: 895
public class PhotonPlayer
{
	// Token: 0x06001E38 RID: 7736 RVA: 0x0008F858 File Offset: 0x0008DA58
	public PhotonPlayer(bool isLocal, int actorID, string name)
	{
		this.customProperties = new Hashtable();
		this.isLocal = isLocal;
		this.actorID = actorID;
		this.nameField = name;
	}

	// Token: 0x06001E39 RID: 7737 RVA: 0x0008F8A0 File Offset: 0x0008DAA0
	protected internal PhotonPlayer(bool isLocal, int actorID, Hashtable properties)
	{
		this.customProperties = new Hashtable();
		this.isLocal = isLocal;
		this.actorID = actorID;
		this.InternalCacheProperties(properties);
	}

	// Token: 0x17000461 RID: 1121
	// (get) Token: 0x06001E3A RID: 7738 RVA: 0x0008F8E8 File Offset: 0x0008DAE8
	public int ID
	{
		get
		{
			return this.actorID;
		}
	}

	// Token: 0x17000462 RID: 1122
	// (get) Token: 0x06001E3B RID: 7739 RVA: 0x0008F8F0 File Offset: 0x0008DAF0
	// (set) Token: 0x06001E3C RID: 7740 RVA: 0x0008F8F8 File Offset: 0x0008DAF8
	public string name
	{
		get
		{
			return this.nameField;
		}
		set
		{
			if (!this.isLocal)
			{
				Debug.LogError("Error: Cannot change the name of a remote player!");
				return;
			}
			if (string.IsNullOrEmpty(value) || value.Equals(this.nameField))
			{
				return;
			}
			this.nameField = value;
			PhotonNetwork.playerName = value;
		}
	}

	// Token: 0x17000463 RID: 1123
	// (get) Token: 0x06001E3D RID: 7741 RVA: 0x0008F948 File Offset: 0x0008DB48
	// (set) Token: 0x06001E3E RID: 7742 RVA: 0x0008F950 File Offset: 0x0008DB50
	public string userId { get; internal set; }

	// Token: 0x17000464 RID: 1124
	// (get) Token: 0x06001E3F RID: 7743 RVA: 0x0008F95C File Offset: 0x0008DB5C
	public bool isMasterClient
	{
		get
		{
			return PhotonNetwork.networkingPeer.mMasterClientId == this.ID;
		}
	}

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0008F970 File Offset: 0x0008DB70
	// (set) Token: 0x06001E41 RID: 7745 RVA: 0x0008F978 File Offset: 0x0008DB78
	public bool isInactive { get; set; }

	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0008F984 File Offset: 0x0008DB84
	// (set) Token: 0x06001E43 RID: 7747 RVA: 0x0008F98C File Offset: 0x0008DB8C
	public Hashtable customProperties { get; internal set; }

	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x06001E44 RID: 7748 RVA: 0x0008F998 File Offset: 0x0008DB98
	public Hashtable allProperties
	{
		get
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Merge(this.customProperties);
			hashtable[byte.MaxValue] = this.name;
			return hashtable;
		}
	}

	// Token: 0x06001E45 RID: 7749 RVA: 0x0008F9D0 File Offset: 0x0008DBD0
	public override bool Equals(object p)
	{
		PhotonPlayer photonPlayer = p as PhotonPlayer;
		return photonPlayer != null && this.GetHashCode() == photonPlayer.GetHashCode();
	}

	// Token: 0x06001E46 RID: 7750 RVA: 0x0008F9FC File Offset: 0x0008DBFC
	public override int GetHashCode()
	{
		return this.ID;
	}

	// Token: 0x06001E47 RID: 7751 RVA: 0x0008FA04 File Offset: 0x0008DC04
	internal void InternalChangeLocalID(int newID)
	{
		if (!this.isLocal)
		{
			Debug.LogError("ERROR You should never change PhotonPlayer IDs!");
			return;
		}
		this.actorID = newID;
	}

	// Token: 0x06001E48 RID: 7752 RVA: 0x0008FA24 File Offset: 0x0008DC24
	internal void InternalCacheProperties(Hashtable properties)
	{
		if (properties == null || properties.Count == 0 || this.customProperties.Equals(properties))
		{
			return;
		}
		if (properties.ContainsKey(255))
		{
			this.nameField = (string)properties[byte.MaxValue];
		}
		if (properties.ContainsKey(253))
		{
			this.userId = (string)properties[253];
		}
		if (properties.ContainsKey(254))
		{
			this.isInactive = (bool)properties[254];
		}
		this.customProperties.MergeStringKeys(properties);
		this.customProperties.StripKeysWithNullValues();
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x0008FAFC File Offset: 0x0008DCFC
	public void SetCustomProperties(Hashtable propertiesToSet, Hashtable expectedValues = null, bool webForward = false)
	{
		if (propertiesToSet == null)
		{
			return;
		}
		Hashtable hashtable = propertiesToSet.StripToStringKeys();
		Hashtable hashtable2 = expectedValues.StripToStringKeys();
		bool flag = hashtable2 == null || hashtable2.Count == 0;
		bool flag2 = this.actorID > 0 && !PhotonNetwork.offlineMode;
		if (flag2)
		{
			PhotonNetwork.networkingPeer.OpSetPropertiesOfActor(this.actorID, hashtable, hashtable2, webForward);
		}
		if (!flag2 || flag)
		{
			this.InternalCacheProperties(hashtable);
			NetworkingPeer.SendMonoMessage(PhotonNetworkingMessage.OnPhotonPlayerPropertiesChanged, new object[]
			{
				this,
				hashtable
			});
		}
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x0008FB8C File Offset: 0x0008DD8C
	public static PhotonPlayer Find(int ID)
	{
		if (PhotonNetwork.networkingPeer != null)
		{
			return PhotonNetwork.networkingPeer.GetPlayerWithId(ID);
		}
		return null;
	}

	// Token: 0x06001E4B RID: 7755 RVA: 0x0008FBA8 File Offset: 0x0008DDA8
	public PhotonPlayer Get(int id)
	{
		return PhotonPlayer.Find(id);
	}

	// Token: 0x06001E4C RID: 7756 RVA: 0x0008FBB0 File Offset: 0x0008DDB0
	public PhotonPlayer GetNext()
	{
		return this.GetNextFor(this.ID);
	}

	// Token: 0x06001E4D RID: 7757 RVA: 0x0008FBC0 File Offset: 0x0008DDC0
	public PhotonPlayer GetNextFor(PhotonPlayer currentPlayer)
	{
		if (currentPlayer == null)
		{
			return null;
		}
		return this.GetNextFor(currentPlayer.ID);
	}

	// Token: 0x06001E4E RID: 7758 RVA: 0x0008FBD8 File Offset: 0x0008DDD8
	public PhotonPlayer GetNextFor(int currentPlayerId)
	{
		if (PhotonNetwork.networkingPeer == null || PhotonNetwork.networkingPeer.mActors == null || PhotonNetwork.networkingPeer.mActors.Count < 2)
		{
			return null;
		}
		Dictionary<int, PhotonPlayer> mActors = PhotonNetwork.networkingPeer.mActors;
		int num = int.MaxValue;
		int num2 = currentPlayerId;
		foreach (int num3 in mActors.Keys)
		{
			if (num3 < num2)
			{
				num2 = num3;
			}
			else if (num3 > currentPlayerId && num3 < num)
			{
				num = num3;
			}
		}
		return (num == int.MaxValue) ? mActors[num2] : mActors[num];
	}

	// Token: 0x06001E4F RID: 7759 RVA: 0x0008FCB8 File Offset: 0x0008DEB8
	public override string ToString()
	{
		if (string.IsNullOrEmpty(this.name))
		{
			return string.Format("#{0:00}{1}{2}", this.ID, (!this.isInactive) ? " " : " (inactive)", (!this.isMasterClient) ? string.Empty : "(master)");
		}
		return string.Format("'{0}'{1}{2}", this.name, (!this.isInactive) ? " " : " (inactive)", (!this.isMasterClient) ? string.Empty : "(master)");
	}

	// Token: 0x06001E50 RID: 7760 RVA: 0x0008FD64 File Offset: 0x0008DF64
	public string ToStringFull()
	{
		return string.Format("#{0:00} '{1}'{2} {3}", new object[]
		{
			this.ID,
			this.name,
			(!this.isInactive) ? string.Empty : " (inactive)",
			this.customProperties.ToStringFull()
		});
	}

	// Token: 0x040016D9 RID: 5849
	private int actorID = -1;

	// Token: 0x040016DA RID: 5850
	private string nameField = string.Empty;

	// Token: 0x040016DB RID: 5851
	public readonly bool isLocal;

	// Token: 0x040016DC RID: 5852
	public object TagObject;
}
