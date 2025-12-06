using System;
using System.IO;
using UnityEngine;

namespace SocialPoint.IO
{
	// Token: 0x02000502 RID: 1282
	public class PathsManager
	{
		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002AC5 RID: 10949 RVA: 0x000C4FC0 File Offset: 0x000C31C0
		public static string DataPath
		{
			get
			{
				if (PathsManager._dataPath == null)
				{
					throw new Exception("Uninitialized PathsManager");
				}
				return PathsManager._dataPath;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06002AC6 RID: 10950 RVA: 0x000C4FDC File Offset: 0x000C31DC
		public static string PersistentDataPath
		{
			get
			{
				if (PathsManager._persistentDataPath == null)
				{
					throw new Exception("Uninitialized PathsManager");
				}
				return PathsManager._persistentDataPath;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002AC7 RID: 10951 RVA: 0x000C4FF8 File Offset: 0x000C31F8
		public static string StreamingAssetsPath
		{
			get
			{
				if (PathsManager._streamingAssetsPath == null)
				{
					throw new Exception("Uninitialized PathsManager");
				}
				return PathsManager._streamingAssetsPath;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002AC8 RID: 10952 RVA: 0x000C5014 File Offset: 0x000C3214
		public static string TemporaryCachePath
		{
			get
			{
				if (PathsManager._temporaryCachePath == null)
				{
					throw new Exception("Uninitialized PathsManager");
				}
				return PathsManager._temporaryCachePath;
			}
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000C5030 File Offset: 0x000C3230
		public static string Combine(string path1, string path2)
		{
			return Path.Combine(path1, path2);
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000C503C File Offset: 0x000C323C
		public static void Init()
		{
			PathsManager._dataPath = Application.dataPath;
			PathsManager._persistentDataPath = Application.persistentDataPath;
			PathsManager._streamingAssetsPath = Application.streamingAssetsPath;
			PathsManager._temporaryCachePath = Application.temporaryCachePath;
			if (PathsManager._loaded != null)
			{
				PathsManager._loaded();
			}
			PathsManager._loaded = null;
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000C508C File Offset: 0x000C328C
		public static void CallOnLoaded(Action action)
		{
			if (PathsManager._dataPath != null)
			{
				action();
			}
			else
			{
				PathsManager._loaded = (Action)Delegate.Combine(PathsManager._loaded, action);
			}
		}

		// Token: 0x04001E2E RID: 7726
		private static string _dataPath;

		// Token: 0x04001E2F RID: 7727
		private static string _persistentDataPath;

		// Token: 0x04001E30 RID: 7728
		private static string _streamingAssetsPath;

		// Token: 0x04001E31 RID: 7729
		private static string _temporaryCachePath;

		// Token: 0x04001E32 RID: 7730
		private static Action _loaded;
	}
}
