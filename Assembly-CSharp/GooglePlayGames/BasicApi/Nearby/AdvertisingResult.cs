using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000EE RID: 238
	public struct AdvertisingResult
	{
		// Token: 0x06000858 RID: 2136 RVA: 0x00022D50 File Offset: 0x00020F50
		public AdvertisingResult(ResponseStatus status, string localEndpointName)
		{
			this.mStatus = status;
			this.mLocalEndpointName = Misc.CheckNotNull<string>(localEndpointName);
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00022D68 File Offset: 0x00020F68
		public bool Succeeded
		{
			get
			{
				return this.mStatus == ResponseStatus.Success;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00022D74 File Offset: 0x00020F74
		public ResponseStatus Status
		{
			get
			{
				return this.mStatus;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00022D7C File Offset: 0x00020F7C
		public string LocalEndpointName
		{
			get
			{
				return this.mLocalEndpointName;
			}
		}

		// Token: 0x04000714 RID: 1812
		private readonly ResponseStatus mStatus;

		// Token: 0x04000715 RID: 1813
		private readonly string mLocalEndpointName;
	}
}
