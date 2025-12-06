using System;
using UnityEngine;

// Token: 0x02000AE5 RID: 2789
public class DragonIconController : AssetReferenceComponent
{
	// Token: 0x06005281 RID: 21121 RVA: 0x0017C454 File Offset: 0x0017A654
	public void SetDragon(int dragonId)
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonId);
		if (dragonOwnedById != null)
		{
			this.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonOwnedById.Id, dragonOwnedById.SelectedSkin));
		}
		else
		{
			this.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, 0));
		}
	}

	// Token: 0x06005282 RID: 21122 RVA: 0x0017C4A8 File Offset: 0x0017A6A8
	public void SetSkinDragon(SkinsDragon skin)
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

	// Token: 0x06005283 RID: 21123 RVA: 0x0017C508 File Offset: 0x0017A708
	public void SetSkinDragon(string thumb)
	{
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(thumb, true, 1);
		if (assetOrDownload != null)
		{
			this.textureSkin.mainTexture = (assetOrDownload as Texture);
			this.DisableLoading();
		}
	}

	// Token: 0x06005284 RID: 21124 RVA: 0x0017C544 File Offset: 0x0017A744
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.textureSkin.mainTexture = (loadedAsset as Texture);
		}
		this.DisableLoading();
	}

	// Token: 0x06005285 RID: 21125 RVA: 0x0017C57C File Offset: 0x0017A77C
	private void DisableLoading()
	{
		if (this.loadingSprite != null)
		{
			this.loadingSprite.SetActive(false);
		}
		this.textureSkin.enabled = true;
	}

	// Token: 0x04004310 RID: 17168
	public GameObject loadingSprite;

	// Token: 0x04004311 RID: 17169
	public UITexture textureSkin;

	// Token: 0x04004312 RID: 17170
	[HideInInspector]
	public SkinsDragon skinDragon;

	// Token: 0x04004313 RID: 17171
	public string thumb;
}
