using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000F8 RID: 248
	public struct NearbyConnectionConfiguration
	{
		// Token: 0x06000897 RID: 2199 RVA: 0x00022FC8 File Offset: 0x000211C8
		public NearbyConnectionConfiguration(Action<InitializationStatus> callback, long localClientId)
		{
			this.mInitializationCallback = Misc.CheckNotNull<Action<InitializationStatus>>(callback);
			this.mLocalClientId = localClientId;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00022FE0 File Offset: 0x000211E0
		public long LocalClientId
		{
			get
			{
				return this.mLocalClientId;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x00022FE8 File Offset: 0x000211E8
		public Action<InitializationStatus> InitializationCallback
		{
			get
			{
				return this.mInitializationCallback;
			}
		}

		// Token: 0x0400072C RID: 1836
		public const int MaxUnreliableMessagePayloadLength = 1168;

		// Token: 0x0400072D RID: 1837
		public const int MaxReliableMessagePayloadLength = 4096;

		// Token: 0x0400072E RID: 1838
		private readonly Action<InitializationStatus> mInitializationCallback;

		// Token: 0x0400072F RID: 1839
		private readonly long mLocalClientId;
	}
}
