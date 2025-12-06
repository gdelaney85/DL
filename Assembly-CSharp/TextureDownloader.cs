using System;
using UnityEngine;

// Token: 0x02000ACE RID: 2766
[RequireComponent(typeof(UITexture))]
public class TextureDownloader : AssetReferenceComponent
{
	// Token: 0x060051C9 RID: 20937 RVA: 0x001789B0 File Offset: 0x00176BB0
	public void SetTexture(string aTextureName)
	{
		if (this.TextureObject == null)
		{
			this.TextureObject = base.GetComponent<UITexture>();
		}
		this.TextureName = aTextureName;
		this.TextureObject.enabled = false;
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(this.TextureName, true, 1);
		if (assetOrDownload != null)
		{
			this.TextureObject.mainTexture = (assetOrDownload as Texture);
			this.DisableLoading();
		}
	}

	// Token: 0x060051CA RID: 20938 RVA: 0x00178A20 File Offset: 0x00176C20
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.TextureObject.mainTexture = (loadedAsset as Texture);
		}
		this.DisableLoading();
	}

	// Token: 0x060051CB RID: 20939 RVA: 0x00178A58 File Offset: 0x00176C58
	private void DisableLoading()
	{
		if (this.LoadingSprite != null)
		{
			this.LoadingSprite.SetActive(false);
		}
		if (this.TextureObject != null)
		{
			this.TextureObject.enabled = true;
		}
	}

	// Token: 0x04004234 RID: 16948
	public GameObject LoadingSprite;

	// Token: 0x04004235 RID: 16949
	public UITexture TextureObject;

	// Token: 0x04004236 RID: 16950
	public string TextureName;
}
