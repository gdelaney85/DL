using System;
using UnityEngine;

// Token: 0x020003BD RID: 957
public class SupportLogger : MonoBehaviour
{
	// Token: 0x06001F5F RID: 8031 RVA: 0x000952E4 File Offset: 0x000934E4
	public void Start()
	{
		GameObject gameObject = GameObject.Find("PunSupportLogger");
		if (gameObject == null)
		{
			gameObject = new GameObject("PunSupportLogger");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			SupportLogging supportLogging = gameObject.AddComponent<SupportLogging>();
			supportLogging.LogTrafficStats = this.LogTrafficStats;
		}
	}

	// Token: 0x040017E6 RID: 6118
	public bool LogTrafficStats = true;
}
