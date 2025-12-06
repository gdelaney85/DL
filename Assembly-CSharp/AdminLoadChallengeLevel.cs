using System;
using UnityEngine;

// Token: 0x02000931 RID: 2353
public class AdminLoadChallengeLevel : MonoBehaviour
{
	// Token: 0x0600438B RID: 17291 RVA: 0x00127B14 File Offset: 0x00125D14
	private void Update()
	{
		GameObject gameObject = GameObject.Find("MICROLEVEL_" + this.SceneName);
		if (gameObject != null)
		{
			gameObject.transform.GetChild(0).gameObject.SetActive(true);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04003553 RID: 13651
	public string SceneName;
}
