using System;

namespace SocialPoint.Hardware
{
	// Token: 0x020004FA RID: 1274
	public class IosMemoryInfo : IMemoryInfo
	{
		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06002A60 RID: 10848 RVA: 0x000C3AD0 File Offset: 0x000C1CD0
		public ulong TotalMemory
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetTotalMemory();
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06002A61 RID: 10849 RVA: 0x000C3AD8 File Offset: 0x000C1CD8
		public ulong FreeMemory
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetFreeMemory();
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002A62 RID: 10850 RVA: 0x000C3AE0 File Offset: 0x000C1CE0
		public ulong UsedMemory
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetUsedMemory();
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x000C3AE8 File Offset: 0x000C1CE8
		public ulong ActiveMemory
		{
			get
			{
				return IosHardwareBridge.SPUnityHardwareGetActiveMemory();
			}
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000C3AF0 File Offset: 0x000C1CF0
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
