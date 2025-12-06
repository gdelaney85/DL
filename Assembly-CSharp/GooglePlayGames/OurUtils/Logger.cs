using System;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x02000115 RID: 277
	public class Logger
	{
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x00024C64 File Offset: 0x00022E64
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x00024C6C File Offset: 0x00022E6C
		public static bool DebugLogEnabled
		{
			get
			{
				return Logger.debugLogEnabled;
			}
			set
			{
				Logger.debugLogEnabled = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x00024C74 File Offset: 0x00022E74
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x00024C7C File Offset: 0x00022E7C
		public static bool WarningLogEnabled
		{
			get
			{
				return Logger.warningLogEnabled;
			}
			set
			{
				Logger.warningLogEnabled = value;
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00024C84 File Offset: 0x00022E84
		public static void d(string msg)
		{
			if (Logger.debugLogEnabled)
			{
				Debug.Log(Logger.ToLogMessage(string.Empty, "DEBUG", msg));
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00024CA8 File Offset: 0x00022EA8
		public static void w(string msg)
		{
			if (Logger.warningLogEnabled)
			{
				Debug.LogWarning(Logger.ToLogMessage("!!!", "WARNING", msg));
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00024CCC File Offset: 0x00022ECC
		public static void e(string msg)
		{
			if (Logger.warningLogEnabled)
			{
				Debug.LogWarning(Logger.ToLogMessage("***", "ERROR", msg));
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00024CF0 File Offset: 0x00022EF0
		public static string describe(byte[] b)
		{
			return (b != null) ? ("byte[" + b.Length + "]") : "(null)";
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00024D1C File Offset: 0x00022F1C
		private static string ToLogMessage(string prefix, string logType, string msg)
		{
			return string.Format("{0} [Play Games Plugin DLL] {1} {2}: {3}", new object[]
			{
				prefix,
				DateTime.Now.ToString("MM/dd/yy H:mm:ss zzz"),
				logType,
				msg
			});
		}

		// Token: 0x040007C6 RID: 1990
		private static bool debugLogEnabled;

		// Token: 0x040007C7 RID: 1991
		private static bool warningLogEnabled = true;
	}
}
