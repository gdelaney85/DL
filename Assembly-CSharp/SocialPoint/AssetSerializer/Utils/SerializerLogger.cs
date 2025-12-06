using System;
using System.Collections.Generic;
using SocialPoint.AssetSerializer.Exceptions;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Utils
{
	// Token: 0x02000470 RID: 1136
	public static class SerializerLogger
	{
		// Token: 0x06002501 RID: 9473 RVA: 0x000B0A88 File Offset: 0x000AEC88
		static SerializerLogger()
		{
			SerializerLogger.Enabled = false;
			SerializerLogger.Clear();
		}

		// Token: 0x06002502 RID: 9474 RVA: 0x000B0AC0 File Offset: 0x000AECC0
		public static void Clear()
		{
			SerializerLogger.SerializationLogs.Clear();
			SerializerLogger.SerializationWarnings.Clear();
			SerializerLogger.SerializationErrors.Clear();
			SerializerLogger.ScenePrefix = string.Empty;
			SerializerLogger.NestedNodePrefix.Clear();
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x000B0B00 File Offset: 0x000AED00
		public static void Enable(bool value)
		{
			SerializerLogger.Enabled = value;
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000B0B08 File Offset: 0x000AED08
		public static bool HasErrorLogs()
		{
			return SerializerLogger.SerializationErrors.Count > 0;
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000B0B18 File Offset: 0x000AED18
		public static void SetCurrentScene(string sceneName)
		{
			SerializerLogger.ScenePrefix = sceneName;
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000B0B20 File Offset: 0x000AED20
		public static void AddCurrentGameObject(string goName)
		{
			SerializerLogger.NestedNodePrefix.Add(new KeyValuePair<string, string>("GameObject", goName));
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000B0B38 File Offset: 0x000AED38
		public static void AddCurrentComponent(string compName)
		{
			SerializerLogger.NestedNodePrefix.Add(new KeyValuePair<string, string>("Component", compName));
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x000B0B50 File Offset: 0x000AED50
		public static void RemoveNode()
		{
			SerializerLogger.NestedNodePrefix.RemoveAt(SerializerLogger.NestedNodePrefix.Count - 1);
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x000B0B68 File Offset: 0x000AED68
		public static void LogMsg(string msg)
		{
			if (SerializerLogger.Enabled)
			{
				SerializerLogger.SerializationLogs.Add(SerializerLogger.WriteLog(msg));
			}
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x000B0B84 File Offset: 0x000AED84
		public static void LogWarning(string msg)
		{
			if (SerializerLogger.Enabled)
			{
				SerializerLogger.SerializationWarnings.Add(SerializerLogger.WriteLog(msg));
			}
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000B0BA0 File Offset: 0x000AEDA0
		public static void LogError(string msg)
		{
			if (SerializerLogger.Enabled)
			{
				SerializerLogger.SerializationErrors.Add(SerializerLogger.WriteLog(msg));
			}
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x000B0BBC File Offset: 0x000AEDBC
		public static void ShowLogAndExceptIfNeeded()
		{
			foreach (string message in SerializerLogger.SerializationLogs)
			{
				Debug.Log(message);
			}
			foreach (string message2 in SerializerLogger.SerializationWarnings)
			{
				Debug.LogWarning(message2);
			}
			foreach (string message3 in SerializerLogger.SerializationErrors)
			{
				Debug.LogError(message3);
			}
			if (SerializerLogger.SerializationErrors.Count > 0)
			{
				throw new SerializationProcessException(SerializerLogger.SerializationErrors);
			}
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x000B0CE8 File Offset: 0x000AEEE8
		private static string WriteLog(string msg)
		{
			string text = string.Empty;
			if (!SerializerLogger.ScenePrefix.Equals(string.Empty))
			{
				text += string.Format("On Scene {0}", SerializerLogger.ScenePrefix);
			}
			foreach (KeyValuePair<string, string> keyValuePair in SerializerLogger.NestedNodePrefix)
			{
				text += string.Format(" - ({0}, {1})", keyValuePair.Key, keyValuePair.Value);
			}
			text = text + ": " + msg;
			return text;
		}

		// Token: 0x04001B61 RID: 7009
		private static bool Enabled;

		// Token: 0x04001B62 RID: 7010
		private static List<string> SerializationLogs = new List<string>();

		// Token: 0x04001B63 RID: 7011
		private static List<string> SerializationWarnings = new List<string>();

		// Token: 0x04001B64 RID: 7012
		private static List<string> SerializationErrors = new List<string>();

		// Token: 0x04001B65 RID: 7013
		private static string ScenePrefix;

		// Token: 0x04001B66 RID: 7014
		private static List<KeyValuePair<string, string>> NestedNodePrefix = new List<KeyValuePair<string, string>>();
	}
}
