using System;
using System.Collections.Generic;

namespace ExitGames.Client.Photon
{
	// Token: 0x0200035C RID: 860
	internal class LoadbalancingPeer : PhotonPeer
	{
		// Token: 0x06001C77 RID: 7287 RVA: 0x00085790 File Offset: 0x00083990
		public LoadbalancingPeer(ConnectionProtocol protocolType) : base(protocolType)
		{
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x000857A4 File Offset: 0x000839A4
		internal bool IsProtocolSecure
		{
			get
			{
				return base.UsedProtocol == ConnectionProtocol.WebSocketSecure;
			}
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000857B0 File Offset: 0x000839B0
		public virtual bool OpGetRegions(string appId)
		{
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			dictionary[224] = appId;
			return this.OpCustom(220, dictionary, true, 0, true);
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000857E0 File Offset: 0x000839E0
		public virtual bool OpJoinLobby(TypedLobby lobby)
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpJoinLobby()");
			}
			Dictionary<byte, object> dictionary = null;
			if (lobby != null && !lobby.IsDefault)
			{
				dictionary = new Dictionary<byte, object>();
				dictionary[213] = lobby.Name;
				dictionary[212] = (byte)lobby.Type;
			}
			return this.OpCustom(229, dictionary, true);
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00085858 File Offset: 0x00083A58
		public virtual bool OpLeaveLobby()
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpLeaveLobby()");
			}
			return this.OpCustom(228, null, true);
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x00085890 File Offset: 0x00083A90
		private void RoomOptionsToOpParameters(Dictionary<byte, object> op, RoomOptions roomOptions)
		{
			if (roomOptions == null)
			{
				roomOptions = new RoomOptions();
			}
			Hashtable hashtable = new Hashtable();
			hashtable[253] = roomOptions.isOpen;
			hashtable[254] = roomOptions.isVisible;
			hashtable[250] = ((roomOptions.customRoomPropertiesForLobby != null) ? roomOptions.customRoomPropertiesForLobby : new string[0]);
			hashtable.MergeStringKeys(roomOptions.customRoomProperties);
			if (roomOptions.maxPlayers > 0)
			{
				hashtable[byte.MaxValue] = roomOptions.maxPlayers;
			}
			op[248] = hashtable;
			op[241] = roomOptions.cleanupCacheOnLeave;
			if (roomOptions.cleanupCacheOnLeave)
			{
				hashtable[249] = true;
			}
			if (roomOptions.PlayerTtl > 0 || roomOptions.PlayerTtl == -1)
			{
				op[232] = true;
				op[235] = roomOptions.PlayerTtl;
				op[236] = roomOptions.PlayerTtl;
			}
			if (roomOptions.suppressRoomEvents)
			{
				op[237] = true;
			}
			if (roomOptions.plugins != null)
			{
				op[204] = roomOptions.plugins;
			}
			if (roomOptions.publishUserId)
			{
				op[239] = true;
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x00085A34 File Offset: 0x00083C34
		public virtual bool OpCreateRoom(LoadbalancingPeer.EnterRoomParams opParams)
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpCreateRoom()");
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			if (!string.IsNullOrEmpty(opParams.RoomName))
			{
				dictionary[byte.MaxValue] = opParams.RoomName;
			}
			if (opParams.Lobby != null && !string.IsNullOrEmpty(opParams.Lobby.Name))
			{
				dictionary[213] = opParams.Lobby.Name;
				dictionary[212] = (byte)opParams.Lobby.Type;
			}
			if (opParams.ExpectedUsers != null && opParams.ExpectedUsers.Length > 0)
			{
				dictionary[238] = opParams.ExpectedUsers;
			}
			if (opParams.OnGameServer)
			{
				if (opParams.PlayerProperties != null && opParams.PlayerProperties.Count > 0)
				{
					dictionary[249] = opParams.PlayerProperties;
					dictionary[250] = true;
				}
				this.RoomOptionsToOpParameters(dictionary, opParams.RoomOptions);
			}
			return this.OpCustom(227, dictionary, true);
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x00085B64 File Offset: 0x00083D64
		public virtual bool OpJoinRoom(LoadbalancingPeer.EnterRoomParams opParams)
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpJoinRoom()");
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			if (!string.IsNullOrEmpty(opParams.RoomName))
			{
				dictionary[byte.MaxValue] = opParams.RoomName;
			}
			if (opParams.CreateIfNotExists)
			{
				dictionary[215] = 1;
				if (opParams.Lobby != null)
				{
					dictionary[213] = opParams.Lobby.Name;
					dictionary[212] = (byte)opParams.Lobby.Type;
				}
			}
			if (opParams.RejoinOnly)
			{
				dictionary[215] = 3;
			}
			if (opParams.ExpectedUsers != null && opParams.ExpectedUsers.Length > 0)
			{
				dictionary[238] = opParams.ExpectedUsers;
			}
			if (opParams.OnGameServer)
			{
				if (opParams.PlayerProperties != null && opParams.PlayerProperties.Count > 0)
				{
					dictionary[249] = opParams.PlayerProperties;
					dictionary[250] = true;
				}
				if (opParams.CreateIfNotExists)
				{
					this.RoomOptionsToOpParameters(dictionary, opParams.RoomOptions);
				}
			}
			return this.OpCustom(226, dictionary, true);
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00085CC4 File Offset: 0x00083EC4
		public virtual bool OpJoinRandomRoom(LoadbalancingPeer.OpJoinRandomRoomParams opJoinRandomRoomParams)
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpJoinRandomRoom()");
			}
			Hashtable hashtable = new Hashtable();
			hashtable.MergeStringKeys(opJoinRandomRoomParams.ExpectedCustomRoomProperties);
			if (opJoinRandomRoomParams.ExpectedMaxPlayers > 0)
			{
				hashtable[byte.MaxValue] = opJoinRandomRoomParams.ExpectedMaxPlayers;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			if (hashtable.Count > 0)
			{
				dictionary[248] = hashtable;
			}
			if (opJoinRandomRoomParams.MatchingType != MatchmakingMode.FillRoom)
			{
				dictionary[223] = (byte)opJoinRandomRoomParams.MatchingType;
			}
			if (opJoinRandomRoomParams.TypedLobby != null && !string.IsNullOrEmpty(opJoinRandomRoomParams.TypedLobby.Name))
			{
				dictionary[213] = opJoinRandomRoomParams.TypedLobby.Name;
				dictionary[212] = (byte)opJoinRandomRoomParams.TypedLobby.Type;
			}
			if (!string.IsNullOrEmpty(opJoinRandomRoomParams.SqlLobbyFilter))
			{
				dictionary[245] = opJoinRandomRoomParams.SqlLobbyFilter;
			}
			if (opJoinRandomRoomParams.ExpectedUsers != null && opJoinRandomRoomParams.ExpectedUsers.Length > 0)
			{
				dictionary[238] = opJoinRandomRoomParams.ExpectedUsers;
			}
			return this.OpCustom(225, dictionary, true);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x00085E10 File Offset: 0x00084010
		public virtual bool OpLeaveRoom(bool becomeInactive)
		{
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			if (becomeInactive)
			{
				dictionary[233] = becomeInactive;
			}
			return this.OpCustom(254, dictionary, true);
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x00085E48 File Offset: 0x00084048
		public virtual bool OpFindFriends(string[] friendsToFind)
		{
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			if (friendsToFind != null && friendsToFind.Length > 0)
			{
				dictionary[1] = friendsToFind;
			}
			return this.OpCustom(222, dictionary, true);
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x00085E80 File Offset: 0x00084080
		public bool OpSetCustomPropertiesOfActor(int actorNr, Hashtable actorProperties)
		{
			return this.OpSetPropertiesOfActor(actorNr, actorProperties.StripToStringKeys(), null, false);
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00085E94 File Offset: 0x00084094
		protected internal bool OpSetPropertiesOfActor(int actorNr, Hashtable actorProperties, Hashtable expectedProperties = null, bool webForward = false)
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpSetPropertiesOfActor()");
			}
			if (actorNr <= 0 || actorProperties == null)
			{
				if (base.DebugOut >= DebugLevel.INFO)
				{
					base.Listener.DebugReturn(DebugLevel.INFO, "OpSetPropertiesOfActor not sent. ActorNr must be > 0 and actorProperties != null.");
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			dictionary.Add(251, actorProperties);
			dictionary.Add(254, actorNr);
			dictionary.Add(250, true);
			if (expectedProperties != null && expectedProperties.Count != 0)
			{
				dictionary.Add(231, expectedProperties);
			}
			if (webForward)
			{
				dictionary[234] = true;
			}
			return this.OpCustom(252, dictionary, true, 0, false);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00085F64 File Offset: 0x00084164
		protected void OpSetPropertyOfRoom(byte propCode, object value)
		{
			Hashtable hashtable = new Hashtable();
			hashtable[propCode] = value;
			this.OpSetPropertiesOfRoom(hashtable, null, false);
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x00085F90 File Offset: 0x00084190
		public bool OpSetCustomPropertiesOfRoom(Hashtable gameProperties, bool broadcast, byte channelId)
		{
			return this.OpSetPropertiesOfRoom(gameProperties.StripToStringKeys(), null, false);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00085FA0 File Offset: 0x000841A0
		protected internal bool OpSetPropertiesOfRoom(Hashtable gameProperties, Hashtable expectedProperties = null, bool webForward = false)
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpSetPropertiesOfRoom()");
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			dictionary.Add(251, gameProperties);
			dictionary.Add(250, true);
			if (expectedProperties != null && expectedProperties.Count != 0)
			{
				dictionary.Add(231, expectedProperties);
			}
			if (webForward)
			{
				dictionary[234] = true;
			}
			return this.OpCustom(252, dictionary, true, 0, false);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00086030 File Offset: 0x00084230
		public virtual bool OpAuthenticate(string appId, string appVersion, AuthenticationValues authValues, string regionCode, bool getLobbyStatistics)
		{
			if (base.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpAuthenticate()");
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			if (getLobbyStatistics)
			{
				dictionary[211] = true;
			}
			if (authValues != null && authValues.Token != null)
			{
				dictionary[221] = authValues.Token;
				return this.OpCustom(230, dictionary, true, 0, false);
			}
			dictionary[220] = appVersion;
			dictionary[224] = appId;
			if (!string.IsNullOrEmpty(regionCode))
			{
				dictionary[210] = regionCode;
			}
			if (authValues != null)
			{
				if (!string.IsNullOrEmpty(authValues.UserId))
				{
					dictionary[225] = authValues.UserId;
				}
				if (authValues.AuthType != CustomAuthenticationType.None)
				{
					if (!this.IsProtocolSecure && !base.IsEncryptionAvailable)
					{
						base.Listener.DebugReturn(DebugLevel.ERROR, "OpAuthenticate() failed. When you want Custom Authentication encryption is mandatory.");
						return false;
					}
					dictionary[217] = (byte)authValues.AuthType;
					if (!string.IsNullOrEmpty(authValues.Token))
					{
						dictionary[221] = authValues.Token;
					}
					else
					{
						if (!string.IsNullOrEmpty(authValues.AuthGetParameters))
						{
							dictionary[216] = authValues.AuthGetParameters;
						}
						if (authValues.AuthPostData != null)
						{
							dictionary[214] = authValues.AuthPostData;
						}
					}
				}
			}
			bool flag = this.OpCustom(230, dictionary, true, 0, base.IsEncryptionAvailable);
			if (!flag)
			{
				base.Listener.DebugReturn(DebugLevel.ERROR, "Error calling OpAuthenticate! Did not work. Check log output, CustomAuthenticationValues and if you're connected.");
			}
			return flag;
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x000861E4 File Offset: 0x000843E4
		public virtual bool OpChangeGroups(byte[] groupsToRemove, byte[] groupsToAdd)
		{
			if (base.DebugOut >= DebugLevel.ALL)
			{
				base.Listener.DebugReturn(DebugLevel.ALL, "OpChangeGroups()");
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			if (groupsToRemove != null)
			{
				dictionary[239] = groupsToRemove;
			}
			if (groupsToAdd != null)
			{
				dictionary[238] = groupsToAdd;
			}
			return this.OpCustom(248, dictionary, true, 0);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00086248 File Offset: 0x00084448
		public virtual bool OpRaiseEvent(byte eventCode, object customEventContent, bool sendReliable, RaiseEventOptions raiseEventOptions)
		{
			this.opParameters.Clear();
			this.opParameters[244] = eventCode;
			if (customEventContent != null)
			{
				this.opParameters[245] = customEventContent;
			}
			if (raiseEventOptions == null)
			{
				raiseEventOptions = RaiseEventOptions.Default;
			}
			else
			{
				if (raiseEventOptions.CachingOption != EventCaching.DoNotCache)
				{
					this.opParameters[247] = (byte)raiseEventOptions.CachingOption;
				}
				if (raiseEventOptions.Receivers != ReceiverGroup.Others)
				{
					this.opParameters[246] = (byte)raiseEventOptions.Receivers;
				}
				if (raiseEventOptions.InterestGroup != 0)
				{
					this.opParameters[240] = raiseEventOptions.InterestGroup;
				}
				if (raiseEventOptions.TargetActors != null)
				{
					this.opParameters[252] = raiseEventOptions.TargetActors;
				}
				if (raiseEventOptions.ForwardToWebhook)
				{
					this.opParameters[234] = true;
				}
			}
			return this.OpCustom(253, this.opParameters, sendReliable, raiseEventOptions.SequenceChannel, raiseEventOptions.Encrypt);
		}

		// Token: 0x04001580 RID: 5504
		private readonly Dictionary<byte, object> opParameters = new Dictionary<byte, object>();

		// Token: 0x0200035D RID: 861
		public class EnterRoomParams
		{
			// Token: 0x04001581 RID: 5505
			public string RoomName;

			// Token: 0x04001582 RID: 5506
			public RoomOptions RoomOptions;

			// Token: 0x04001583 RID: 5507
			public TypedLobby Lobby;

			// Token: 0x04001584 RID: 5508
			public Hashtable PlayerProperties;

			// Token: 0x04001585 RID: 5509
			public bool OnGameServer = true;

			// Token: 0x04001586 RID: 5510
			public bool CreateIfNotExists;

			// Token: 0x04001587 RID: 5511
			public bool RejoinOnly;

			// Token: 0x04001588 RID: 5512
			public string[] ExpectedUsers;
		}

		// Token: 0x0200035E RID: 862
		public class OpJoinRandomRoomParams
		{
			// Token: 0x04001589 RID: 5513
			public Hashtable ExpectedCustomRoomProperties;

			// Token: 0x0400158A RID: 5514
			public byte ExpectedMaxPlayers;

			// Token: 0x0400158B RID: 5515
			public MatchmakingMode MatchingType;

			// Token: 0x0400158C RID: 5516
			public TypedLobby TypedLobby;

			// Token: 0x0400158D RID: 5517
			public string SqlLobbyFilter;

			// Token: 0x0400158E RID: 5518
			public string[] ExpectedUsers;
		}
	}
}
