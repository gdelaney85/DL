using System;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004EA RID: 1258
	public class AndroidStorageInfo : IStorageInfo
	{
		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060029C4 RID: 10692 RVA: 0x000C2FB4 File Offset: 0x000C11B4
		public static string RootPath
		{
			get
			{
				if (AndroidStorageInfo._rootPath == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Environment");
					AndroidStorageInfo._rootPath = androidJavaClass.CallStatic<AndroidJavaObject>("getRootDirectory", new object[0]).Call<string>("getAbsolutePath", new object[0]);
				}
				return AndroidStorageInfo._rootPath;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060029C5 RID: 10693 RVA: 0x000C3004 File Offset: 0x000C1204
		public static string DataPath
		{
			get
			{
				if (AndroidStorageInfo._dataPath == null)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Environment");
					AndroidStorageInfo._dataPath = androidJavaClass.CallStatic<AndroidJavaObject>("getDataDirectory", new object[0]).Call<string>("getAbsolutePath", new object[0]);
				}
				return AndroidStorageInfo._dataPath;
			}
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x000C3054 File Offset: 0x000C1254
		public static AndroidJavaObject StatFs(string path)
		{
			return new AndroidJavaObject("android.os.StatFs", new object[]
			{
				path
			});
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060029C7 RID: 10695 RVA: 0x000C306C File Offset: 0x000C126C
		public ulong TotalStorage
		{
			get
			{
				AndroidJavaObject androidJavaObject = AndroidStorageInfo.StatFs(AndroidStorageInfo.DataPath);
				return androidJavaObject.Call<ulong>("getBlockCount", new object[0]) * androidJavaObject.Call<ulong>("getBlockSize", new object[0]);
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060029C8 RID: 10696 RVA: 0x000C30A8 File Offset: 0x000C12A8
		public ulong FreeStorage
		{
			get
			{
				AndroidJavaObject androidJavaObject = AndroidStorageInfo.StatFs(AndroidStorageInfo.DataPath);
				return androidJavaObject.Call<ulong>("getAvailableBlocks", new object[0]) * androidJavaObject.Call<ulong>("getBlockSize", new object[0]);
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060029C9 RID: 10697 RVA: 0x000C30E4 File Offset: 0x000C12E4
		public ulong UsedStorage
		{
			get
			{
				return this.TotalStorage - this.FreeStorage;
			}
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x000C30F4 File Offset: 0x000C12F4
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001DDF RID: 7647
		private static string _rootPath;

		// Token: 0x04001DE0 RID: 7648
		private static string _dataPath;
	}
}
