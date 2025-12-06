using System;
using UnityEngine;

// Token: 0x02000CEF RID: 3311
public class GachaGetDragonFace : AssetReferenceComponent
{
	// Token: 0x06006218 RID: 25112 RVA: 0x001CA814 File Offset: 0x001C8A14
	public void SetSkinDragon(SkinsDragon skin)
	{
		this.skinDragon = skin;
		this.thumb = skin.Thumb;
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(skin.Thumb, true, 1);
		if (assetOrDownload != null)
		{
			this.material.mainTexture = (assetOrDownload as Texture);
		}
	}

	// Token: 0x06006219 RID: 25113 RVA: 0x001CA860 File Offset: 0x001C8A60
	public void SetSkinDragon(string thumb)
	{
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(thumb, true, 1);
		if (assetOrDownload != null)
		{
			this.material.mainTexture = (assetOrDownload as Texture);
		}
	}

	// Token: 0x0600621A RID: 25114 RVA: 0x001CA894 File Offset: 0x001C8A94
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.material.mainTexture = (loadedAsset as Texture);
		}
	}

	// Token: 0x040053DB RID: 21467
	public Material material;

	// Token: 0x040053DC RID: 21468
	[HideInInspector]
	public SkinsDragon skinDragon;

	// Token: 0x040053DD RID: 21469
	public string thumb;
}
