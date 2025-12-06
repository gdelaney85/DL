using System;

namespace ExitGames.Client.Photon
{
	// Token: 0x02000363 RID: 867
	public class ParameterCode
	{
		// Token: 0x040015C4 RID: 5572
		public const byte SuppressRoomEvents = 237;

		// Token: 0x040015C5 RID: 5573
		public const byte EmptyRoomTTL = 236;

		// Token: 0x040015C6 RID: 5574
		public const byte PlayerTTL = 235;

		// Token: 0x040015C7 RID: 5575
		public const byte EventForward = 234;

		// Token: 0x040015C8 RID: 5576
		[Obsolete("Use: IsInactive")]
		public const byte IsComingBack = 233;

		// Token: 0x040015C9 RID: 5577
		public const byte IsInactive = 233;

		// Token: 0x040015CA RID: 5578
		public const byte CheckUserOnJoin = 232;

		// Token: 0x040015CB RID: 5579
		public const byte ExpectedValues = 231;

		// Token: 0x040015CC RID: 5580
		public const byte Address = 230;

		// Token: 0x040015CD RID: 5581
		public const byte PeerCount = 229;

		// Token: 0x040015CE RID: 5582
		public const byte GameCount = 228;

		// Token: 0x040015CF RID: 5583
		public const byte MasterPeerCount = 227;

		// Token: 0x040015D0 RID: 5584
		public const byte UserId = 225;

		// Token: 0x040015D1 RID: 5585
		public const byte ApplicationId = 224;

		// Token: 0x040015D2 RID: 5586
		public const byte Position = 223;

		// Token: 0x040015D3 RID: 5587
		public const byte MatchMakingType = 223;

		// Token: 0x040015D4 RID: 5588
		public const byte GameList = 222;

		// Token: 0x040015D5 RID: 5589
		public const byte Secret = 221;

		// Token: 0x040015D6 RID: 5590
		public const byte AppVersion = 220;

		// Token: 0x040015D7 RID: 5591
		[Obsolete("TCP routing was removed after becoming obsolete.")]
		public const byte AzureNodeInfo = 210;

		// Token: 0x040015D8 RID: 5592
		[Obsolete("TCP routing was removed after becoming obsolete.")]
		public const byte AzureLocalNodeId = 209;

		// Token: 0x040015D9 RID: 5593
		[Obsolete("TCP routing was removed after becoming obsolete.")]
		public const byte AzureMasterNodeId = 208;

		// Token: 0x040015DA RID: 5594
		public const byte RoomName = 255;

		// Token: 0x040015DB RID: 5595
		public const byte Broadcast = 250;

		// Token: 0x040015DC RID: 5596
		public const byte ActorList = 252;

		// Token: 0x040015DD RID: 5597
		public const byte ActorNr = 254;

		// Token: 0x040015DE RID: 5598
		public const byte PlayerProperties = 249;

		// Token: 0x040015DF RID: 5599
		public const byte CustomEventContent = 245;

		// Token: 0x040015E0 RID: 5600
		public const byte Data = 245;

		// Token: 0x040015E1 RID: 5601
		public const byte Code = 244;

		// Token: 0x040015E2 RID: 5602
		public const byte GameProperties = 248;

		// Token: 0x040015E3 RID: 5603
		public const byte Properties = 251;

		// Token: 0x040015E4 RID: 5604
		public const byte TargetActorNr = 253;

		// Token: 0x040015E5 RID: 5605
		public const byte ReceiverGroup = 246;

		// Token: 0x040015E6 RID: 5606
		public const byte Cache = 247;

		// Token: 0x040015E7 RID: 5607
		public const byte CleanupCacheOnLeave = 241;

		// Token: 0x040015E8 RID: 5608
		public const byte Group = 240;

		// Token: 0x040015E9 RID: 5609
		public const byte Remove = 239;

		// Token: 0x040015EA RID: 5610
		public const byte PublishUserId = 239;

		// Token: 0x040015EB RID: 5611
		public const byte Add = 238;

		// Token: 0x040015EC RID: 5612
		public const byte Info = 218;

		// Token: 0x040015ED RID: 5613
		public const byte ClientAuthenticationType = 217;

		// Token: 0x040015EE RID: 5614
		public const byte ClientAuthenticationParams = 216;

		// Token: 0x040015EF RID: 5615
		public const byte JoinMode = 215;

		// Token: 0x040015F0 RID: 5616
		public const byte ClientAuthenticationData = 214;

		// Token: 0x040015F1 RID: 5617
		public const byte MasterClientId = 203;

		// Token: 0x040015F2 RID: 5618
		public const byte FindFriendsRequestList = 1;

		// Token: 0x040015F3 RID: 5619
		public const byte FindFriendsResponseOnlineList = 1;

		// Token: 0x040015F4 RID: 5620
		public const byte FindFriendsResponseRoomIdList = 2;

		// Token: 0x040015F5 RID: 5621
		public const byte LobbyName = 213;

		// Token: 0x040015F6 RID: 5622
		public const byte LobbyType = 212;

		// Token: 0x040015F7 RID: 5623
		public const byte LobbyStats = 211;

		// Token: 0x040015F8 RID: 5624
		public const byte Region = 210;

		// Token: 0x040015F9 RID: 5625
		public const byte UriPath = 209;

		// Token: 0x040015FA RID: 5626
		public const byte WebRpcParameters = 208;

		// Token: 0x040015FB RID: 5627
		public const byte WebRpcReturnCode = 207;

		// Token: 0x040015FC RID: 5628
		public const byte WebRpcReturnMessage = 206;

		// Token: 0x040015FD RID: 5629
		public const byte CacheSliceIndex = 205;

		// Token: 0x040015FE RID: 5630
		public const byte Plugins = 204;

		// Token: 0x040015FF RID: 5631
		public const byte NickName = 202;

		// Token: 0x04001600 RID: 5632
		public const byte PluginName = 201;

		// Token: 0x04001601 RID: 5633
		public const byte PluginVersion = 200;
	}
}
