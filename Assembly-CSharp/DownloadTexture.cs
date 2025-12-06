using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000292 RID: 658
[RequireComponent(typeof(UITexture))]
public class DownloadTexture : MonoBehaviour
{
	// Token: 0x06001529 RID: 5417 RVA: 0x0004D7D0 File Offset: 0x0004B9D0
	private IEnumerator Start()
	{
		WWW www = new WWW(this.url);
		yield return www;
		this.mTex = www.texture;
		if (this.mTex != null)
		{
			UITexture ut = base.GetComponent<UITexture>();
			ut.mainTexture = this.mTex;
			if (this.pixelPerfect)
			{
				ut.MakePixelPerfect();
			}
		}
		www.Dispose();
		yield break;
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x0004D7EC File Offset: 0x0004B9EC
	private void OnDestroy()
	{
		if (this.mTex != null)
		{
			UnityEngine.Object.Destroy(this.mTex);
		}
	}

	// Token: 0x04000EF3 RID: 3827
	public string url = "http://www.yourwebsite.com/logo.png";

	// Token: 0x04000EF4 RID: 3828
	public bool pixelPerfect = true;

	// Token: 0x04000EF5 RID: 3829
	private Texture2D mTex;
}
