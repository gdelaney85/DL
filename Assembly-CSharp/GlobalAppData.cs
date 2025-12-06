using System;
using SocialPoint.Hardware;

// Token: 0x02000D64 RID: 3428
public static class GlobalAppData
{
	// Token: 0x17000B70 RID: 2928
	// (get) Token: 0x0600663D RID: 26173 RVA: 0x001E0518 File Offset: 0x001DE718
	public static string IP
	{
		get
		{
			GlobalAppData.LoadNative();
			return GlobalAppData._deviceInfo.NetworkInfo.IpAddress;
		}
	}

	// Token: 0x17000B71 RID: 2929
	// (get) Token: 0x0600663E RID: 26174 RVA: 0x001E0530 File Offset: 0x001DE730
	public static IDeviceInfo DeviceInfo
	{
		get
		{
			GlobalAppData.LoadNative();
			return GlobalAppData._deviceInfo;
		}
	}

	// Token: 0x17000B72 RID: 2930
	// (get) Token: 0x0600663F RID: 26175 RVA: 0x001E053C File Offset: 0x001DE73C
	public static string DeviceUid
	{
		get
		{
			GlobalAppData.LoadNative();
			return GlobalAppData._deviceInfo.Uid;
		}
	}

	// Token: 0x17000B73 RID: 2931
	// (get) Token: 0x06006640 RID: 26176 RVA: 0x001E0550 File Offset: 0x001DE750
	public static string Platform
	{
		get
		{
			GlobalAppData.LoadNative();
			return GlobalAppData._deviceInfo.Platform;
		}
	}

	// Token: 0x17000B74 RID: 2932
	// (get) Token: 0x06006641 RID: 26177 RVA: 0x001E0564 File Offset: 0x001DE764
	public static string IDFA
	{
		get
		{
			GlobalAppData.LoadNative();
			return GlobalAppData._deviceInfo.AdvertisingId;
		}
	}

	// Token: 0x17000B75 RID: 2933
	// (get) Token: 0x06006642 RID: 26178 RVA: 0x001E0578 File Offset: 0x001DE778
	public static string Version
	{
		get
		{
			GlobalAppData.LoadNative();
			return GlobalAppData._deviceInfo.AppInfo.Version;
		}
	}

	// Token: 0x17000B76 RID: 2934
	// (get) Token: 0x06006643 RID: 26179 RVA: 0x001E0590 File Offset: 0x001DE790
	public static string ShortVersion
	{
		get
		{
			GlobalAppData.LoadNative();
			return GlobalAppData._deviceInfo.AppInfo.ShortVersion;
		}
	}

	// Token: 0x17000B77 RID: 2935
	// (get) Token: 0x06006644 RID: 26180 RVA: 0x001E05A8 File Offset: 0x001DE7A8
	public static string VersionURL
	{
		get
		{
			return GlobalAppData._versionUrl;
		}
	}

	// Token: 0x17000B78 RID: 2936
	// (get) Token: 0x06006645 RID: 26181 RVA: 0x001E05B0 File Offset: 0x001DE7B0
	public static string HTTPVersionURL
	{
		get
		{
			return GlobalAppData._versionUrl;
		}
	}

	// Token: 0x06006646 RID: 26182 RVA: 0x001E05C4 File Offset: 0x001DE7C4
	public static void LoadStoreURL(string url)
	{
		GlobalAppData._versionUrl = url;
	}

	// Token: 0x06006647 RID: 26183 RVA: 0x001E05CC File Offset: 0x001DE7CC
	private static void LoadNative()
	{
		if (GlobalAppData._deviceInfo == null)
		{
			GlobalAppData._deviceInfo = new SocialPointDeviceInfo();
		}
	}

	// Token: 0x040058A6 RID: 22694
	private static IDeviceInfo _deviceInfo;

	// Token: 0x040058A7 RID: 22695
	private static string _versionUrl;
}
