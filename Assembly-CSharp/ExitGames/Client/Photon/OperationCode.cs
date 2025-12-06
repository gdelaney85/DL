using System;

namespace ExitGames.Client.Photon
{
	// Token: 0x02000364 RID: 868
	public class OperationCode
	{
		// Token: 0x04001602 RID: 5634
		[Obsolete("Exchanging encrpytion keys is done internally in the lib now. Don't expect this operation-result.")]
		public const byte ExchangeKeysForEncryption = 250;

		// Token: 0x04001603 RID: 5635
		public const byte Join = 255;

		// Token: 0x04001604 RID: 5636
		public const byte Authenticate = 230;

		// Token: 0x04001605 RID: 5637
		public const byte JoinLobby = 229;

		// Token: 0x04001606 RID: 5638
		public const byte LeaveLobby = 228;

		// Token: 0x04001607 RID: 5639
		public const byte CreateGame = 227;

		// Token: 0x04001608 RID: 5640
		public const byte JoinGame = 226;

		// Token: 0x04001609 RID: 5641
		public const byte JoinRandomGame = 225;

		// Token: 0x0400160A RID: 5642
		public const byte Leave = 254;

		// Token: 0x0400160B RID: 5643
		public const byte RaiseEvent = 253;

		// Token: 0x0400160C RID: 5644
		public const byte SetProperties = 252;

		// Token: 0x0400160D RID: 5645
		public const byte GetProperties = 251;

		// Token: 0x0400160E RID: 5646
		public const byte ChangeGroups = 248;

		// Token: 0x0400160F RID: 5647
		public const byte FindFriends = 222;

		// Token: 0x04001610 RID: 5648
		public const byte GetLobbyStats = 221;

		// Token: 0x04001611 RID: 5649
		public const byte GetRegions = 220;

		// Token: 0x04001612 RID: 5650
		public const byte WebRpc = 219;
	}
}
