using System;
using UnityEngine;

// Token: 0x02000ACC RID: 2764
public class SocialTextureDownloader : MonoBehaviour
{
	// Token: 0x060051C2 RID: 20930 RVA: 0x00178940 File Offset: 0x00176B40
	public void DownloadThumbnail(ulong id, string provider)
	{
		this.loadingObject.SetActive(true);
	}

	// Token: 0x060051C3 RID: 20931 RVA: 0x00178950 File Offset: 0x00176B50
	private void OnFinishDownload()
	{
		this.loadingObject.SetActive(false);
	}

	// Token: 0x04004230 RID: 16944
	public UITexture thumbnail;

	// Token: 0x04004231 RID: 16945
	public GameObject loadingObject;
}
