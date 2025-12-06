using System;
using UnityEngine;

// Token: 0x02000358 RID: 856
public static class GameObjectExtensions
{
	// Token: 0x06001C6B RID: 7275 RVA: 0x00085650 File Offset: 0x00083850
	public static bool GetActive(this GameObject target)
	{
		return target.activeInHierarchy;
	}
}
