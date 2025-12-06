using System;

namespace ExitGames.Client.Photon
{
	// Token: 0x02000362 RID: 866
	public class EventCode
	{
		// Token: 0x040015B7 RID: 5559
		public const byte GameList = 230;

		// Token: 0x040015B8 RID: 5560
		public const byte GameListUpdate = 229;

		// Token: 0x040015B9 RID: 5561
		public const byte QueueState = 228;

		// Token: 0x040015BA RID: 5562
		public const byte Match = 227;

		// Token: 0x040015BB RID: 5563
		public const byte AppStats = 226;

		// Token: 0x040015BC RID: 5564
		public const byte LobbyStats = 224;

		// Token: 0x040015BD RID: 5565
		[Obsolete("TCP routing was removed after becoming obsolete.")]
		public const byte AzureNodeInfo = 210;

		// Token: 0x040015BE RID: 5566
		public const byte Join = 255;

		// Token: 0x040015BF RID: 5567
		public const byte Leave = 254;

		// Token: 0x040015C0 RID: 5568
		public const byte PropertiesChanged = 253;

		// Token: 0x040015C1 RID: 5569
		[Obsolete("Use PropertiesChanged now.")]
		public const byte SetProperties = 253;

		// Token: 0x040015C2 RID: 5570
		public const byte ErrorInfo = 251;

		// Token: 0x040015C3 RID: 5571
		public const byte CacheSliceChanged = 250;
	}
}
