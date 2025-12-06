using System;

namespace ExitGames.Client.Photon
{
	// Token: 0x02000369 RID: 873
	[Flags]
	public enum PropertyTypeFlag : byte
	{
		// Token: 0x0400162E RID: 5678
		None = 0,
		// Token: 0x0400162F RID: 5679
		Game = 1,
		// Token: 0x04001630 RID: 5680
		Actor = 2,
		// Token: 0x04001631 RID: 5681
		GameAndActor = 3
	}
}
