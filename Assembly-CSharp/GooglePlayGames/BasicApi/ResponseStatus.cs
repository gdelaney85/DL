using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000D6 RID: 214
	public enum ResponseStatus
	{
		// Token: 0x040006B5 RID: 1717
		Success = 1,
		// Token: 0x040006B6 RID: 1718
		SuccessWithStale,
		// Token: 0x040006B7 RID: 1719
		LicenseCheckFailed = -1,
		// Token: 0x040006B8 RID: 1720
		InternalError = -2,
		// Token: 0x040006B9 RID: 1721
		NotAuthorized = -3,
		// Token: 0x040006BA RID: 1722
		VersionUpdateRequired = -4,
		// Token: 0x040006BB RID: 1723
		Timeout = -5
	}
}
