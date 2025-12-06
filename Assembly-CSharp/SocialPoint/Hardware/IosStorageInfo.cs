using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004FC RID: 1276
	public class IosStorageInfo : IStorageInfo
	{
		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06002A6B RID: 10859 RVA: 0x000C3BBC File Offset: 0x000C1DBC
		public ulong TotalStorage
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetTotalStorage();
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002A6C RID: 10860 RVA: 0x000C3BC4 File Offset: 0x000C1DC4
		public ulong FreeStorage
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetFreeStorage();
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002A6D RID: 10861 RVA: 0x000C3BCC File Offset: 0x000C1DCC
		public ulong UsedStorage
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetUsedStorage();
			}
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x000C3BD4 File Offset: 0x000C1DD4
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
