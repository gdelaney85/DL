using System;
using UnityEngine;

// Token: 0x02000CDD RID: 3293
public class ContainerDragonRequired : AssetReferenceComponent
{
	// Token: 0x0600611C RID: 24860 RVA: 0x001C3704 File Offset: 0x001C1904
	public void SetThumbDragon(string thumb)
	{
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(thumb, true, 1);
		if (assetOrDownload != null)
		{
			base.gameObject.GetComponent<UITexture>().mainTexture = (assetOrDownload as Texture);
		}
	}

	// Token: 0x0600611D RID: 24861 RVA: 0x001C3740 File Offset: 0x001C1940
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			base.gameObject.GetComponent<UITexture>().mainTexture = (loadedAsset as Texture);
		}
	}
}
