using System;
using System.IO;
using SocialPoint.IO;

namespace SocialPoint.Crash
{
	// Token: 0x020004CE RID: 1230
	public class BreadcrumbManager
	{
		// Token: 0x0600286A RID: 10346 RVA: 0x000BEE60 File Offset: 0x000BD060
		public BreadcrumbManager()
		{
			BreadcrumbManager.InitializeBreadcrumbFile();
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x000BEE74 File Offset: 0x000BD074
		private static void InitializeBreadcrumbFile()
		{
			if (!BreadcrumbManager._initialized)
			{
				BreadcrumbManager._initialized = true;
				string path = PathsManager.PersistentDataPath + "/breadcrumb/";
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				if (FileUtils.Exists(BreadcrumbManager.BreadcrumbLogPath(string.Empty)))
				{
					FileUtils.CopyFile(BreadcrumbManager.BreadcrumbLogPath(string.Empty), BreadcrumbManager.BreadcrumbLogPath("old"), true);
				}
				BreadcrumbManager.WriteToFileStream("Breadcrumb log.", false);
			}
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x000BEEF0 File Offset: 0x000BD0F0
		public static string BreadcrumbLogPath(string uuid = "")
		{
			return string.Format("{0}/breadcrumb/Breadcrumb{1}.log", PathsManager.PersistentDataPath, (!(uuid != string.Empty)) ? string.Empty : ("-" + uuid));
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000BEF34 File Offset: 0x000BD134
		public void Log(string info)
		{
			BreadcrumbManager.WriteToFileStream(info, true);
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000BEF40 File Offset: 0x000BD140
		private static void WriteToFileStream(string info, bool append)
		{
			try
			{
				Breadcrumb breadcrumb = new Breadcrumb(info);
				using (StreamWriter streamWriter = new StreamWriter(BreadcrumbManager.BreadcrumbLogPath(string.Empty), append))
				{
					streamWriter.WriteLine(breadcrumb);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000BEFC4 File Offset: 0x000BD1C4
		public void RemoveData()
		{
			FileUtils.Delete(BreadcrumbManager.BreadcrumbLogPath(string.Empty));
			FileUtils.Delete(BreadcrumbManager.BreadcrumbLogPath("old"));
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x000BEFF4 File Offset: 0x000BD1F4
		public string CurrentBreadcrumb
		{
			get
			{
				string path = BreadcrumbManager.BreadcrumbLogPath(string.Empty);
				if (!FileUtils.Exists(path))
				{
					return null;
				}
				return FileUtils.ReadAllText(path);
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x000BF020 File Offset: 0x000BD220
		public string OldBreadcrumb
		{
			get
			{
				string path = BreadcrumbManager.BreadcrumbLogPath("old");
				if (!FileUtils.Exists(path))
				{
					return null;
				}
				return FileUtils.ReadAllText(path);
			}
		}

		// Token: 0x04001D16 RID: 7446
		private const string LastSessionBreadcrumbsName = "old";

		// Token: 0x04001D17 RID: 7447
		private static bool _initialized;
	}
}
