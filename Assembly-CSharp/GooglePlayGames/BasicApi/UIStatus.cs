using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000D7 RID: 215
	public enum UIStatus
	{
		// Token: 0x040006BD RID: 1725
		Valid = 1,
		// Token: 0x040006BE RID: 1726
		InternalError = -2,
		// Token: 0x040006BF RID: 1727
		NotAuthorized = -3,
		// Token: 0x040006C0 RID: 1728
		VersionUpdateRequired = -4,
		// Token: 0x040006C1 RID: 1729
		Timeout = -5,
		// Token: 0x040006C2 RID: 1730
		UserClosedUI = -6,
		// Token: 0x040006C3 RID: 1731
		UiBusy = -12,
		// Token: 0x040006C4 RID: 1732
		LeftRoom = -18
	}
}
