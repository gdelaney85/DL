using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200025C RID: 604
	public static class DTMonoHelper
	{
		// Token: 0x060012D5 RID: 4821 RVA: 0x00042054 File Offset: 0x00040254
		public static bool IsActive(GameObject go)
		{
			return go.activeInHierarchy;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0004205C File Offset: 0x0004025C
		public static void SetActive(GameObject go, bool isActive)
		{
			go.SetActive(isActive);
		}
	}
}
