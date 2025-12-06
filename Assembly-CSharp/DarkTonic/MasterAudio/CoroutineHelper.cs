using System;
using System.Collections;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200025B RID: 603
	public static class CoroutineHelper
	{
		// Token: 0x060012D4 RID: 4820 RVA: 0x00042030 File Offset: 0x00040230
		public static IEnumerator WaitForActualSeconds(float time)
		{
			float start = Time.realtimeSinceStartup;
			while (Time.realtimeSinceStartup < start + time)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			yield break;
		}
	}
}
