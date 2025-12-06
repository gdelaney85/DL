using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D67 RID: 3431
public class HttpConnectionManagerTimer : MonoBehaviour
{
	// Token: 0x06006700 RID: 26368 RVA: 0x001E3674 File Offset: 0x001E1874
	public void LoginAfter(float seconds)
	{
		base.StartCoroutine(this.WaitAndLogin(seconds));
	}

	// Token: 0x06006701 RID: 26369 RVA: 0x001E3684 File Offset: 0x001E1884
	private IEnumerator WaitAndLogin(float seconds)
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(seconds));
		if (!HttpConnectionManager.Instance.IsLoggedIn)
		{
			HttpConnectionManager.Instance.Login();
		}
		yield break;
	}
}
