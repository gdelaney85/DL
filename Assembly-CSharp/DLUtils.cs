using System;
using UnityEngine;

// Token: 0x02000DBB RID: 3515
public class DLUtils
{
	// Token: 0x06006B81 RID: 27521 RVA: 0x001F7280 File Offset: 0x001F5480
	public static string GetPositionString(int pos)
	{
		switch (pos)
		{
		case 1:
			return "tid_mp_1st";
		case 2:
			return "tid_mp_2nd";
		case 3:
			return "tid_mp_3rd";
		default:
			return "tid_mp_4th";
		}
	}

	// Token: 0x06006B82 RID: 27522 RVA: 0x001F72C0 File Offset: 0x001F54C0
	public static void LaunchAppStore(string versionUrl)
	{
		Application.OpenURL(versionUrl);
	}

	// Token: 0x02000EAB RID: 3755
	// (Invoke) Token: 0x0600706A RID: 28778
	public delegate void VoidDelegate();
}
