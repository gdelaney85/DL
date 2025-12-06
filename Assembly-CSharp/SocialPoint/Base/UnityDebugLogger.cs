using System;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004A6 RID: 1190
	public class UnityDebugLogger : IDebugLogger
	{
		// Token: 0x060026E5 RID: 9957 RVA: 0x000B90E0 File Offset: 0x000B72E0
		public void Log(string message)
		{
			Debug.Log(message);
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x000B90E8 File Offset: 0x000B72E8
		public void LogWarning(string message)
		{
			Debug.LogWarning(message);
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x000B90F0 File Offset: 0x000B72F0
		public void LogError(string message)
		{
			Debug.LogError(message);
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x000B90F8 File Offset: 0x000B72F8
		public void LogException(Exception exception)
		{
			Debug.LogException(exception);
		}
	}
}
