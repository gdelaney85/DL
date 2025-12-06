using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x020000D4 RID: 212
	public enum CommonStatusCodes
	{
		// Token: 0x04000699 RID: 1689
		SuccessCached = -1,
		// Token: 0x0400069A RID: 1690
		Success,
		// Token: 0x0400069B RID: 1691
		ServiceMissing,
		// Token: 0x0400069C RID: 1692
		ServiceVersionUpdateRequired,
		// Token: 0x0400069D RID: 1693
		ServiceDisabled,
		// Token: 0x0400069E RID: 1694
		SignInRequired,
		// Token: 0x0400069F RID: 1695
		InvalidAccount,
		// Token: 0x040006A0 RID: 1696
		ResolutionRequired,
		// Token: 0x040006A1 RID: 1697
		NetworkError,
		// Token: 0x040006A2 RID: 1698
		InternalError,
		// Token: 0x040006A3 RID: 1699
		ServiceInvalid,
		// Token: 0x040006A4 RID: 1700
		DeveloperError,
		// Token: 0x040006A5 RID: 1701
		LicenseCheckFailed,
		// Token: 0x040006A6 RID: 1702
		Error = 13,
		// Token: 0x040006A7 RID: 1703
		Interrupted,
		// Token: 0x040006A8 RID: 1704
		Timeout,
		// Token: 0x040006A9 RID: 1705
		Canceled,
		// Token: 0x040006AA RID: 1706
		ApiNotConnected,
		// Token: 0x040006AB RID: 1707
		AuthApiInvalidCredentials = 3000,
		// Token: 0x040006AC RID: 1708
		AuthApiAccessForbidden,
		// Token: 0x040006AD RID: 1709
		AuthApiClientError,
		// Token: 0x040006AE RID: 1710
		AuthApiServerError,
		// Token: 0x040006AF RID: 1711
		AuthTokenError,
		// Token: 0x040006B0 RID: 1712
		AuthUrlResolution
	}
}
