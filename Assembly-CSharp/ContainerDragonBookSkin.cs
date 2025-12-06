using System;
using UnityEngine;

// Token: 0x02000CDA RID: 3290
public class ContainerDragonBookSkin : AssetReferenceComponent
{
	// Token: 0x06006110 RID: 24848 RVA: 0x001C33B8 File Offset: 0x001C15B8
	private void Init(string img)
	{
		this.thumb = img;
		if (!string.IsNullOrEmpty(this.thumb))
		{
			this.SetSkinDragon(this.thumb);
		}
	}

	// Token: 0x06006111 RID: 24849 RVA: 0x001C33E0 File Offset: 0x001C15E0
	public void SetSkinDragon(SkinsDragon skin)
	{
		if (skin != null)
		{
			this.skinDragon = skin;
			this.thumb = skin.Thumb;
			this.textureSkin.enabled = false;
			UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(skin.Thumb, true, 1);
			if (assetOrDownload != null)
			{
				this.textureSkin.mainTexture = (assetOrDownload as Texture);
				this.DisableLoading();
			}
		}
	}

	// Token: 0x06006112 RID: 24850 RVA: 0x001C3444 File Offset: 0x001C1644
	public void SetSkinDragon(string thumb)
	{
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(thumb, true, 1);
		if (assetOrDownload != null)
		{
			this.textureSkin.mainTexture = (assetOrDownload as Texture);
			this.DisableLoading();
		}
	}

	// Token: 0x06006113 RID: 24851 RVA: 0x001C3480 File Offset: 0x001C1680
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.textureSkin.mainTexture = (loadedAsset as Texture);
		}
		this.DisableLoading();
	}

	// Token: 0x06006114 RID: 24852 RVA: 0x001C34B8 File Offset: 0x001C16B8
	private void DisableLoading()
	{
		if (this.loadingSprite != null)
		{
			this.textureSkin.enabled = true;
			this.loadingSprite.SetActive(false);
		}
	}

	// Token: 0x040052B6 RID: 21174
	public GameObject highlighted;

	// Token: 0x040052B7 RID: 21175
	public GameObject loadingSprite;

	// Token: 0x040052B8 RID: 21176
	public UITexture textureSkin;

	// Token: 0x040052B9 RID: 21177
	[HideInInspector]
	public SkinsDragon skinDragon;

	// Token: 0x040052BA RID: 21178
	public string thumb;
}
