using System;
using UnityEngine;

// Token: 0x02000CE8 RID: 3304
public class DragonFaceRace : AssetReferenceComponent
{
	// Token: 0x06006185 RID: 24965 RVA: 0x001C5980 File Offset: 0x001C3B80
	public void SetThumbDragon(string textureName)
	{
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(textureName, true, 1);
		if (assetOrDownload != null)
		{
			this.Face.mainTexture = (assetOrDownload as Texture);
		}
	}

	// Token: 0x06006186 RID: 24966 RVA: 0x001C59B4 File Offset: 0x001C3BB4
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.Face.mainTexture = (loadedAsset as Texture);
		}
	}

	// Token: 0x04005343 RID: 21315
	public UITexture Face;
}
