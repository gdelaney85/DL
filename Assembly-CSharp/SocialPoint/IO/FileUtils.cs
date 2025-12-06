using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.IO
{
	// Token: 0x02000501 RID: 1281
	public class FileUtils
	{
		// Token: 0x06002A9C RID: 10908 RVA: 0x000C4208 File Offset: 0x000C2408
		private static WWW Download(string path)
		{
			WWW www = new WWW(path);
			while (!www.isDone)
			{
			}
			return www;
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x000C4230 File Offset: 0x000C2430
		public static bool IsBinary(string path)
		{
			byte[] array = FileUtils.ReadAllBytes(path);
			int num = 1;
			while (num < 512 && num < array.Length)
			{
				if (array[num] == 0 && array[num - 1] == 0)
				{
					return true;
				}
				num++;
			}
			return false;
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x000C4278 File Offset: 0x000C2478
		public static bool IsWritable(string path)
		{
			if (FileUtils.IsUrl(path))
			{
				return false;
			}
			FileInfo fileInfo = new FileInfo(path);
			return !fileInfo.Exists || !fileInfo.IsReadOnly;
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x000C42B0 File Offset: 0x000C24B0
		public static string Combine(string basePath, string relPath)
		{
			if (FileUtils.IsUrl(basePath))
			{
				return new Uri(new Uri(basePath), relPath).AbsoluteUri;
			}
			return Path.Combine(basePath, relPath);
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x000C42E4 File Offset: 0x000C24E4
		public static bool CopyFile(string from, string to, bool overwrite = false)
		{
			if (FileUtils.Exists(to) && !overwrite)
			{
				return false;
			}
			FileUtils.CheckWritablePath(to);
			byte[] bytes = FileUtils.ReadAllBytes(from);
			FileUtils.WriteAllBytes(to, bytes);
			return true;
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x000C431C File Offset: 0x000C251C
		public static bool ExistsFile(string path)
		{
			if (FileUtils.IsUrl(path))
			{
				WWW www = FileUtils.Download(path);
				return string.IsNullOrEmpty(www.error);
			}
			return File.Exists(path);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x000C4350 File Offset: 0x000C2550
		public static bool Exists(string path)
		{
			if (FileUtils.IsUrl(path))
			{
				WWW www = FileUtils.Download(path);
				return string.IsNullOrEmpty(www.error);
			}
			return File.Exists(path);
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x000C4384 File Offset: 0x000C2584
		public static bool IsUrl(string path)
		{
			return path.Contains("://");
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000C4394 File Offset: 0x000C2594
		public static string ReadAllText(string path)
		{
			if (FileUtils.IsUrl(path))
			{
				WWW www = FileUtils.Download(path);
				return www.text;
			}
			return File.ReadAllText(path);
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x000C43C0 File Offset: 0x000C25C0
		public static byte[] ReadAllBytes(string path)
		{
			if (FileUtils.IsUrl(path))
			{
				WWW www = FileUtils.Download(path);
				return www.bytes;
			}
			return File.ReadAllBytes(path);
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000C43EC File Offset: 0x000C25EC
		public static void WriteAllBytes(string path, byte[] bytes)
		{
			FileUtils.CheckWritablePath(path);
			FileUtils.CreateFile(path, true);
			File.WriteAllBytes(path, bytes);
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000C4404 File Offset: 0x000C2604
		public static void WriteAllText(string path, string text)
		{
			FileUtils.CheckWritablePath(path);
			FileUtils.CreateFile(path, true);
			File.WriteAllText(path, text);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000C441C File Offset: 0x000C261C
		public static string[] GetFilesInDirectory(string path)
		{
			FileUtils.CheckLocalPath(path);
			path = Path.GetFullPath(path);
			string[] result = null;
			try
			{
				result = Directory.GetFiles(path);
			}
			catch (Exception e)
			{
				FileUtils.CatchException(e);
			}
			return result;
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000C4470 File Offset: 0x000C2670
		public static void CreateDirectory(string path)
		{
			if (!Directory.Exists(path))
			{
				FileUtils.CheckLocalPath(path);
				path = Path.GetFullPath(path);
				try
				{
					Directory.CreateDirectory(path);
				}
				catch (Exception e)
				{
					FileUtils.CatchException(e);
				}
			}
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x000C44CC File Offset: 0x000C26CC
		public static void CreateFile(string path, bool overwrite = false)
		{
			if (FileUtils.Exists(path) && !overwrite)
			{
				throw new IOException("File already exists.");
			}
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !FileUtils.Exists(directoryName))
			{
				FileUtils.CreateDirectory(directoryName);
			}
			File.Create(path).Close();
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000C4524 File Offset: 0x000C2724
		public static bool DeleteFile(string path)
		{
			if (FileUtils.IsUrl(path))
			{
				return false;
			}
			if (!FileUtils.ExistsFile(path))
			{
				return false;
			}
			File.Delete(path);
			return true;
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x000C4548 File Offset: 0x000C2748
		public static bool Delete(string path)
		{
			if (!FileUtils.Exists(path))
			{
				return false;
			}
			FileAttributes attributes = File.GetAttributes(path);
			if ((attributes & FileAttributes.Directory) == FileAttributes.Directory)
			{
				Directory.Delete(path, true);
				return true;
			}
			File.Delete(path);
			return true;
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x000C4584 File Offset: 0x000C2784
		private static void CheckWritablePath(string path)
		{
			if (!FileUtils.IsWritable(path))
			{
				throw new IOException("Path needs to be writable.");
			}
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000C459C File Offset: 0x000C279C
		private static void CheckLocalPath(string path)
		{
			if (FileUtils.IsUrl(path))
			{
				throw new IOException("Path needs to be local.");
			}
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000C45B4 File Offset: 0x000C27B4
		public static string MakeRelativePath(string startFile, string targetFile)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (startFile == null || targetFile == null)
			{
				return null;
			}
			if (startFile == targetFile)
			{
				return Path.GetFileName(targetFile);
			}
			List<string> list = new List<string>(startFile.Split(new char[]
			{
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar
			}));
			List<string> list2 = new List<string>(targetFile.Split(new char[]
			{
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar
			}));
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i] == ".")
				{
					list.RemoveAt(i);
				}
			}
			for (int j = list2.Count - 1; j >= 0; j--)
			{
				if (list2[j] == ".")
				{
					list2.RemoveAt(j);
				}
			}
			int num = Math.Min(list.Count - 1, list2.Count - 1);
			int k;
			for (k = 0; k < num; k++)
			{
				if (!StringComparer.OrdinalIgnoreCase.Equals(list[k], list2[k]))
				{
					break;
				}
			}
			if (k == 0 && Path.IsPathRooted(targetFile))
			{
				return targetFile;
			}
			for (int l = k; l < list.Count - 1; l++)
			{
				stringBuilder.AppendFormat("..{0}", Path.DirectorySeparatorChar);
			}
			for (int m = k; m < list2.Count; m++)
			{
				stringBuilder.Append(list2[m]);
				if (m + 1 < list2.Count)
				{
					stringBuilder.Append(Path.DirectorySeparatorChar);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x000C4784 File Offset: 0x000C2984
		public static bool IsDirectoryEmpty(string path)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			return directoryInfo.Exists && directoryInfo.GetFileSystemInfos().Length == 0;
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000C47B0 File Offset: 0x000C29B0
		public static bool GlobMatch(string pattern, string value)
		{
			return StringUtils.GlobMatch(pattern, value);
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000C47BC File Offset: 0x000C29BC
		public static void ReplaceFileNames(string path, string pattern, IDictionary<string, string> repls, FileUtils.OperationFilter dlg = null)
		{
			FileUtils.CheckLocalPath(path);
			Dictionary<Regex, string> dictionary = new Dictionary<Regex, string>();
			foreach (KeyValuePair<string, string> keyValuePair in repls)
			{
				dictionary.Add(new Regex(keyValuePair.Key), keyValuePair.Value);
			}
			string[] files = Directory.GetFiles(path);
			foreach (string text in files)
			{
				string fileName = Path.GetFileName(text);
				if (FileUtils.GlobMatch(pattern, fileName))
				{
					string text2 = fileName;
					foreach (KeyValuePair<Regex, string> keyValuePair2 in dictionary)
					{
						text2 = keyValuePair2.Key.Replace(text2, keyValuePair2.Value);
					}
					text2 = Path.Combine(path, text2);
					if (text != text2)
					{
						if (dlg == null || dlg(text, text2))
						{
							File.Move(text, text2);
						}
					}
				}
			}
			string[] directories = Directory.GetDirectories(path);
			string[] array2 = directories;
			int j = 0;
			while (j < array2.Length)
			{
				string text3 = array2[j];
				string path2 = text3;
				string fileName2 = Path.GetFileName(text3);
				if (FileUtils.GlobMatch(pattern, fileName2))
				{
					string text4 = fileName2;
					foreach (KeyValuePair<Regex, string> keyValuePair3 in dictionary)
					{
						text4 = keyValuePair3.Key.Replace(text4, keyValuePair3.Value);
					}
					text4 = Path.Combine(path, text4);
					if (text3 != text4)
					{
						if (dlg != null && !dlg(text3, text4))
						{
							goto IL_1EF;
						}
						Directory.Move(text3, text4);
					}
					path2 = text4;
					goto IL_1E5;
				}
				goto IL_1E5;
				IL_1EF:
				j++;
				continue;
				IL_1E5:
				FileUtils.ReplaceFileNames(path2, pattern, repls, dlg);
				goto IL_1EF;
			}
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000C4A18 File Offset: 0x000C2C18
		public static void ReplaceTextInFile(string path, IDictionary<string, string> repls)
		{
			string text = FileUtils.ReadAllText(path);
			foreach (KeyValuePair<string, string> keyValuePair in repls)
			{
				text = new Regex(keyValuePair.Key).Replace(text, keyValuePair.Value);
			}
			FileUtils.WriteAllText(path, text);
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000C4A98 File Offset: 0x000C2C98
		public static string CleanPath(string path)
		{
			return path.TrimEnd(new char[]
			{
				Path.DirectorySeparatorChar
			});
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000C4AB0 File Offset: 0x000C2CB0
		public static string[] Find(string src)
		{
			string text;
			return FileUtils.Find(src, out text);
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000C4AC8 File Offset: 0x000C2CC8
		public static string[] Find(string src, out string dirOut)
		{
			FileUtils.CheckLocalPath(src);
			SearchOption searchOption;
			string text;
			string text2;
			if (File.Exists(src))
			{
				searchOption = SearchOption.TopDirectoryOnly;
				text = null;
				text2 = null;
			}
			else if (Directory.Exists(src))
			{
				searchOption = SearchOption.AllDirectories;
				text = src;
				text2 = '*'.ToString();
			}
			else
			{
				if (src.Contains("**"))
				{
					src = src.Replace("**", '*'.ToString());
					searchOption = SearchOption.AllDirectories;
				}
				else
				{
					searchOption = SearchOption.TopDirectoryOnly;
				}
				text = FileUtils.GetWildcardBasePath(src);
				if (src.Length > text.Length)
				{
					text2 = src.Substring(text.Length + 1);
				}
				else
				{
					text2 = '*'.ToString();
				}
			}
			string[] result;
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text) && Directory.Exists(text))
			{
				result = Directory.GetFiles(text, text2, searchOption);
				text = FileUtils.CleanPath(text) + Path.DirectorySeparatorChar;
			}
			else if (File.Exists(src))
			{
				result = new string[]
				{
					src
				};
			}
			else
			{
				result = new string[0];
			}
			dirOut = text;
			return result;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000C4BE8 File Offset: 0x000C2DE8
		public static void Copy(string src, string dst, FileUtils.OperationFilter each = null)
		{
			FileUtils.CheckLocalPath(dst);
			string text;
			string[] array = FileUtils.Find(src, out text);
			foreach (string text2 in array)
			{
				string text3 = dst;
				if (text != null && text2.StartsWith(text))
				{
					string path = text2.Substring(text.Length);
					text3 = Path.Combine(text3, path);
				}
				if (each == null || each(text2, text3))
				{
					FileUtils.CopyFile(text2, text3, true);
				}
			}
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000C4C70 File Offset: 0x000C2E70
		public static Dictionary<string, string> Compare(string src, string dst)
		{
			return FileUtils.Compare(src, dst, (string srcPath, string dstPath) => !FileUtils.CompareFiles(srcPath, dstPath));
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000C4CA4 File Offset: 0x000C2EA4
		public static Dictionary<string, string> Compare(string src, string dst, FileUtils.OperationFilter op)
		{
			return FileUtils.Compare(src, dst, true, op);
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000C4CB0 File Offset: 0x000C2EB0
		public static Dictionary<string, string> CompareSource(string src, string dst, FileUtils.OperationFilter op)
		{
			return FileUtils.Compare(src, dst, false, op);
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000C4CBC File Offset: 0x000C2EBC
		public static Dictionary<string, string> CompareSource(string src, string dst)
		{
			return FileUtils.Compare(src, dst, false, (string srcPath, string dstPath) => !FileUtils.CompareFiles(srcPath, dstPath));
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000C4CE4 File Offset: 0x000C2EE4
		public static Dictionary<string, string> Compare(string src, string dst, bool checkDst, FileUtils.OperationFilter op)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text;
			string[] array = FileUtils.Find(src, out text);
			foreach (string text2 in array)
			{
				string text3 = dst;
				if (text != null && text2.StartsWith(text))
				{
					string path = text2.Substring(text.Length);
					text3 = Path.Combine(text3, path);
				}
				if (op(text2, text3))
				{
					dictionary[text2] = text3;
				}
			}
			if (checkDst && text != null)
			{
				if (Directory.Exists(dst) && FileUtils.IsWildcard(src))
				{
					string wildcardBasePath = FileUtils.GetWildcardBasePath(src);
					string path2 = '?'.ToString();
					if (src.Length > wildcardBasePath.Length)
					{
						path2 = src.Substring(wildcardBasePath.Length + 1);
					}
					dst = Path.Combine(dst, path2);
				}
				string text4;
				string[] array3 = FileUtils.Find(dst, out text4);
				foreach (string text5 in array3)
				{
					string text6 = text;
					if (text4 != null && text5.StartsWith(text4))
					{
						string path3 = text5.Substring(text4.Length);
						text6 = Path.Combine(text6, path3);
					}
					if (op(text6, text5))
					{
						dictionary[text6] = text5;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000C4E48 File Offset: 0x000C3048
		public static bool IsWildcard(string path)
		{
			return StringUtils.IsWildcard(path);
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000C4E50 File Offset: 0x000C3050
		public static string GetWildcardBasePath(string path)
		{
			path = FileUtils.CleanPath(path);
			int num = path.IndexOfAny(new char[]
			{
				'?',
				'*'
			});
			if (num == -1)
			{
				return path;
			}
			num = path.LastIndexOf(Path.DirectorySeparatorChar, num, num + 1);
			if (num == -1)
			{
				return string.Empty;
			}
			return path.Substring(0, num);
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000C4EAC File Offset: 0x000C30AC
		public static string SetDefaultFileName(string path, string filename)
		{
			if (Directory.Exists(path) || path.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				return Path.Combine(path, filename);
			}
			return path;
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000C4EE8 File Offset: 0x000C30E8
		public static bool CompareFiles(string path1, string path2)
		{
			FileUtils.CheckLocalPath(path1);
			FileUtils.CheckLocalPath(path2);
			if (!File.Exists(path1))
			{
				return !File.Exists(path2);
			}
			if (!File.Exists(path2))
			{
				return !File.Exists(path1);
			}
			if (path1 == path2)
			{
				return true;
			}
			FileStream fileStream = new FileStream(path1, FileMode.Open, FileAccess.Read);
			FileStream fileStream2 = new FileStream(path2, FileMode.Open, FileAccess.Read);
			if (fileStream.Length != fileStream2.Length)
			{
				fileStream.Close();
				fileStream2.Close();
				return false;
			}
			int num;
			int num2;
			do
			{
				num = fileStream.ReadByte();
				num2 = fileStream2.ReadByte();
			}
			while (num == num2 && num != -1);
			fileStream.Close();
			fileStream2.Close();
			return num - num2 == 0;
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000C4F98 File Offset: 0x000C3198
		private static void CatchException(Exception e)
		{
			Debug.LogException(e);
		}

		// Token: 0x02000E60 RID: 3680
		// (Invoke) Token: 0x06006F3E RID: 28478
		public delegate bool OperationFilter(string src, string dst);
	}
}
