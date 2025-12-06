using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x02000597 RID: 1431
	public static class EmailUtils
	{
		// Token: 0x06003153 RID: 12627 RVA: 0x000D772C File Offset: 0x000D592C
		public static void SendEmail(string mailto, string subject, string body)
		{
			Application.OpenURL(string.Concat(new string[]
			{
				"mailto:",
				mailto,
				"?subject=",
				EmailUtils.EscapeUrl(subject),
				"&body=",
				EmailUtils.EscapeUrl(body)
			}));
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x000D7778 File Offset: 0x000D5978
		public static string EscapeUrl(string url)
		{
			return WWW.EscapeURL(url).Replace("+", "%20");
		}
	}
}
