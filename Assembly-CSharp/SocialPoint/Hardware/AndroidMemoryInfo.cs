using System;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004E8 RID: 1256
	public class AndroidMemoryInfo : IMemoryInfo
	{
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060029B7 RID: 10679 RVA: 0x000C2CEC File Offset: 0x000C0EEC
		public static AndroidJavaObject MemoryInfo
		{
			get
			{
				AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.app.ActivityManager$MemoryInfo", new object[0]);
				AndroidDeviceInfo.ActivityManager.Call("getMemoryInfo", new object[]
				{
					androidJavaObject
				});
				return androidJavaObject;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060029B8 RID: 10680 RVA: 0x000C2D24 File Offset: 0x000C0F24
		public ulong TotalMemory
		{
			get
			{
				return (ulong)AndroidMemoryInfo.MemoryInfo.Get<long>("totalMem");
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060029B9 RID: 10681 RVA: 0x000C2D38 File Offset: 0x000C0F38
		public ulong FreeMemory
		{
			get
			{
				return (ulong)AndroidMemoryInfo.MemoryInfo.Get<long>("availMem");
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060029BA RID: 10682 RVA: 0x000C2D4C File Offset: 0x000C0F4C
		public ulong UsedMemory
		{
			get
			{
				AndroidJavaObject memoryInfo = AndroidMemoryInfo.MemoryInfo;
				return (ulong)(memoryInfo.Get<long>("totalMem") - memoryInfo.Get<long>("availMem"));
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060029BB RID: 10683 RVA: 0x000C2D78 File Offset: 0x000C0F78
		public ulong ActiveMemory
		{
			get
			{
				return this.UsedMemory;
			}
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x000C2D80 File Offset: 0x000C0F80
		public override string ToString()
		{
			return this.ToString();
		}
	}
}
