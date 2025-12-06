using System;
using SocialPoint.IO;
using UnityEngine;

namespace SocialPoint.Crash
{
	// Token: 0x020004D1 RID: 1233
	internal class DeviceCrashReporterListener : MonoBehaviour
	{
		// Token: 0x0600288C RID: 10380 RVA: 0x000BF4EC File Offset: 0x000BD6EC
		public void OnCrashDumped(string path)
		{
			if (FileUtils.ExistsFile(path))
			{
				FileUtils.DeleteFile(path);
			}
		}
	}
}
