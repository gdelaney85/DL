using System;
using System.Collections;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x02000595 RID: 1429
	public static class CoroutineUtils
	{
		// Token: 0x06003150 RID: 12624 RVA: 0x000D7668 File Offset: 0x000D5868
		public static IEnumerator WaitForRealSeconds(float time)
		{
			float start = Time.realtimeSinceStartup;
			while (Time.realtimeSinceStartup < start + time)
			{
				yield return null;
			}
			yield break;
		}
	}
}
