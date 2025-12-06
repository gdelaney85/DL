using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x02000596 RID: 1430
	public class CryptographyUtils
	{
		// Token: 0x06003152 RID: 12626 RVA: 0x000D7694 File Offset: 0x000D5894
		public static string GetHashSha256(string original)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(original);
			SHA256Managed sha256Managed = new SHA256Managed();
			byte[] array = sha256Managed.ComputeHash(bytes);
			int capacity = 2 * array.Length + Mathf.CeilToInt((float)array.Length / 4f) - 1;
			StringBuilder stringBuilder = new StringBuilder(capacity);
			for (int i = 0; i < array.Length; i++)
			{
				if (i != 0 && i % 4 == 0)
				{
					stringBuilder.Append('-');
				}
				stringBuilder.AppendFormat("{0:x2}", array[i]);
			}
			return stringBuilder.ToString();
		}
	}
}
