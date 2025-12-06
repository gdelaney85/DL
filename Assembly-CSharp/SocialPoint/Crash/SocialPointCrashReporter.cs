using System;
using SocialPoint.Hardware;
using SocialPoint.Network;
using UnityEngine;

namespace SocialPoint.Crash
{
	// Token: 0x020004D4 RID: 1236
	public class SocialPointCrashReporter : DeviceCrashReporter
	{
		// Token: 0x060028A4 RID: 10404 RVA: 0x000BF584 File Offset: 0x000BD784
		public SocialPointCrashReporter(MonoBehaviour behaviour, IHttpClient client, IDeviceInfo deviceInfo, BreadcrumbManager breadcrumbs = null) : base(behaviour, client, deviceInfo, breadcrumbs)
		{
		}
	}
}
