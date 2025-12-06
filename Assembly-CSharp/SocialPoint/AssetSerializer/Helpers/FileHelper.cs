using System;
using System.Collections.Generic;
using System.IO;

namespace SocialPoint.AssetSerializer.Helpers
{
	// Token: 0x02000453 RID: 1107
	public class FileHelper
	{
		// Token: 0x060024A0 RID: 9376 RVA: 0x000AEF08 File Offset: 0x000AD108
		public static List<FileInfo> GetFilesFromPathWithSearchPattern(string path, string searchPattern, bool recursive = false)
		{
			DirectoryInfo dir = new DirectoryInfo(path);
			List<FileInfo> result = new List<FileInfo>();
			FileHelper.GetFilesFromDirectoryWithSearchPattern(ref result, dir, searchPattern, recursive);
			return result;
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000AEF30 File Offset: 0x000AD130
		private static void GetFilesFromDirectoryWithSearchPattern(ref List<FileInfo> files, DirectoryInfo dir, string searchPattern, bool recursive = false)
		{
			FileInfo[] files2 = dir.GetFiles(searchPattern);
			foreach (FileInfo item in files2)
			{
				files.Add(item);
			}
			if (recursive)
			{
				DirectoryInfo[] directories = dir.GetDirectories();
				foreach (DirectoryInfo dir2 in directories)
				{
					FileHelper.GetFilesFromDirectoryWithSearchPattern(ref files, dir2, searchPattern, recursive);
				}
			}
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000AEFA4 File Offset: 0x000AD1A4
		public static string GetFileStringContent(string filePath)
		{
			string text = string.Empty;
			using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
			{
				using (StreamReader streamReader = new StreamReader(fileStream))
				{
					while (!streamReader.EndOfStream)
					{
						text += streamReader.ReadLine();
					}
				}
			}
			return text;
		}
	}
}
