using System;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Nearby
{
	// Token: 0x020000F3 RID: 243
	public struct EndpointDetails
	{
		// Token: 0x0600087D RID: 2173 RVA: 0x00022F74 File Offset: 0x00021174
		public EndpointDetails(string endpointId, string deviceId, string name, string serviceId)
		{
			this.mEndpointId = Misc.CheckNotNull<string>(endpointId);
			this.mDeviceId = Misc.CheckNotNull<string>(deviceId);
			this.mName = Misc.CheckNotNull<string>(name);
			this.mServiceId = Misc.CheckNotNull<string>(serviceId);
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x00022FA8 File Offset: 0x000211A8
		public string EndpointId
		{
			get
			{
				return this.mEndpointId;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00022FB0 File Offset: 0x000211B0
		public string DeviceId
		{
			get
			{
				return this.mDeviceId;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x00022FB8 File Offset: 0x000211B8
		public string Name
		{
			get
			{
				return this.mName;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00022FC0 File Offset: 0x000211C0
		public string ServiceId
		{
			get
			{
				return this.mServiceId;
			}
		}

		// Token: 0x04000724 RID: 1828
		private readonly string mEndpointId;

		// Token: 0x04000725 RID: 1829
		private readonly string mDeviceId;

		// Token: 0x04000726 RID: 1830
		private readonly string mName;

		// Token: 0x04000727 RID: 1831
		private readonly string mServiceId;
	}
}
