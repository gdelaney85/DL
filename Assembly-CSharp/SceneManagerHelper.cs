using System;
using UnityEngine.SceneManagement;

// Token: 0x0200037A RID: 890
public class SceneManagerHelper
{
	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x06001D8C RID: 7564 RVA: 0x0008CE74 File Offset: 0x0008B074
	public static string ActiveSceneName
	{
		get
		{
			return SceneManager.GetActiveScene().name;
		}
	}

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x06001D8D RID: 7565 RVA: 0x0008CE90 File Offset: 0x0008B090
	public static int ActiveSceneBuildIndex
	{
		get
		{
			return SceneManager.GetActiveScene().buildIndex;
		}
	}
}
