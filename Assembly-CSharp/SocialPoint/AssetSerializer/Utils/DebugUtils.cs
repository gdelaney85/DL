using System;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Utils
{
	// Token: 0x0200046D RID: 1133
	public class DebugUtils
	{
		// Token: 0x060024DE RID: 9438 RVA: 0x000AFD0C File Offset: 0x000ADF0C
		public static void Log(string data)
		{
			if (DebugUtils.Verbose)
			{
				Debug.Log(data);
			}
		}

		// Token: 0x04001B5A RID: 7002
		public static bool Verbose;
	}
}
