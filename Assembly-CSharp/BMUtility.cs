using System;
using System.Text.RegularExpressions;
using UnityEngine;

// Token: 0x020001F7 RID: 503
public class BMUtility
{
	// Token: 0x0600105A RID: 4186 RVA: 0x000321DC File Offset: 0x000303DC
	public static void Swap<T>(ref T a, ref T b)
	{
		T t = a;
		a = b;
		b = t;
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x00032204 File Offset: 0x00030404
	public static string InterpretPath(string origPath, BuildPlatform platform, string texfmt = null)
	{
		MatchCollection matchCollection = Regex.Matches(origPath, "\\$\\((\\w+)\\)");
		foreach (object obj in matchCollection)
		{
			Match match = (Match)obj;
			string value = match.Groups[1].Value;
			string text = "$(" + value + ")";
			if (value == "TextureFmt")
			{
				if (texfmt == null || platform != BuildPlatform.Android)
				{
					int num = origPath.IndexOf(text);
					int num2 = num + text.Length - 1;
					if (num == 0 && origPath.Length >= num2 + 2 && origPath[num2 + 1] == '/')
					{
						origPath = origPath.Replace(text + "/", string.Empty);
					}
					else if (num > 0 && origPath[num - 1] == '/' && (origPath.Length < num2 + 2 || origPath[num2 + 1] == '/'))
					{
						origPath = origPath.Replace("/" + text, string.Empty);
					}
					else
					{
						origPath = origPath.Replace(text, string.Empty);
					}
				}
				else
				{
					origPath = origPath.Replace(text, texfmt);
				}
			}
			else
			{
				origPath = origPath.Replace(text, BMUtility.EnvVarToString(value, platform));
			}
		}
		return origPath;
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x000323A4 File Offset: 0x000305A4
	public static int[] long2doubleInt(long a)
	{
		int num = (int)(a & (long)((ulong)-1));
		int num2 = (int)(a >> 32);
		return new int[]
		{
			num,
			num2
		};
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x000323CC File Offset: 0x000305CC
	public static long doubleInt2long(int a1, int a2)
	{
		long num = (long)a2;
		num <<= 32;
		return num | (long)((ulong)a1);
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x000323E8 File Offset: 0x000305E8
	private static string EnvVarToString(string varString, BuildPlatform platform)
	{
		switch (varString)
		{
		case "DataPath":
			return Application.dataPath;
		case "PersistentDataPath":
			return Application.persistentDataPath;
		case "StreamingAssetsPath":
			return Application.streamingAssetsPath;
		case "Platform":
			return platform.ToString();
		}
		Debug.LogError("Cannot solve enviroment var " + varString);
		return string.Empty;
	}
}
