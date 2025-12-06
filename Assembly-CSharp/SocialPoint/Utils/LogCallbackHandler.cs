using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005A0 RID: 1440
	public static class LogCallbackHandler
	{
		// Token: 0x06003179 RID: 12665 RVA: 0x000D7BAC File Offset: 0x000D5DAC
		static LogCallbackHandler()
		{
			Application.logMessageReceived += LogCallbackHandler.HandleLog;
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x000D7BCC File Offset: 0x000D5DCC
		public static void RegisterLogCallback(Application.LogCallback logCallback)
		{
			LogCallbackHandler.callbacks.Add(logCallback);
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x000D7BDC File Offset: 0x000D5DDC
		public static void UnregisterLogCallback(Application.LogCallback logCallback)
		{
			LogCallbackHandler.callbacks.Remove(logCallback);
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x000D7BEC File Offset: 0x000D5DEC
		private static void HandleLog(string condition, string stackTrace, LogType type)
		{
			for (int i = 0; i < LogCallbackHandler.callbacks.Count; i++)
			{
				Application.LogCallback logCallback = LogCallbackHandler.callbacks[i];
				if (logCallback != null)
				{
					logCallback(condition, stackTrace, type);
				}
			}
		}

		// Token: 0x0400227F RID: 8831
		private static readonly List<Application.LogCallback> callbacks = new List<Application.LogCallback>();
	}
}
