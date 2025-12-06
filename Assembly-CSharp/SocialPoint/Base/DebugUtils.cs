using System;
using System.Diagnostics;
using System.Text;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004A7 RID: 1191
	public static class DebugUtils
	{
		// Token: 0x060026EA RID: 9962 RVA: 0x000B910C File Offset: 0x000B730C
		[Conditional("TRACE")]
		public static void StackTrace(params object[] objs)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StackTrace stackTrace = new StackTrace();
			stringBuilder.AppendLine(stackTrace.ToString());
			if (objs.Length > 0)
			{
				stringBuilder.AppendLine("OBJECTS:");
				foreach (object obj in objs)
				{
					stringBuilder.AppendLine(obj.ToString());
				}
			}
			UnityEngine.Debug.Log(stringBuilder.ToString());
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000B9180 File Offset: 0x000B7380
		[Conditional("DEBUG")]
		public static void Assert(bool condition, string msg = "")
		{
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x000B9184 File Offset: 0x000B7384
		[Conditional("DEBUG")]
		public static void Log(string message)
		{
			if (DebugUtils.Logger != null)
			{
				DebugUtils.Logger.Log(message);
			}
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000B919C File Offset: 0x000B739C
		[Conditional("DEBUG")]
		public static void LogError(string message)
		{
			if (DebugUtils.Logger != null)
			{
				DebugUtils.Logger.LogError(message);
			}
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000B91B4 File Offset: 0x000B73B4
		public static void LogException(Exception exception)
		{
			if (DebugUtils.Logger != null)
			{
				DebugUtils.Logger.LogException(exception);
			}
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000B91CC File Offset: 0x000B73CC
		[Conditional("DEBUG")]
		public static void LogWarning(string message)
		{
			if (DebugUtils.Logger != null)
			{
				DebugUtils.Logger.LogWarning(message);
			}
		}

		// Token: 0x04001C27 RID: 7207
		public static IDebugLogger Logger = new UnityDebugLogger();
	}
}
