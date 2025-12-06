using System;
using UnityEngine;

// Token: 0x02000D4B RID: 3403
public class CardAssetReferenceComponent : AssetReferenceComponent
{
	// Token: 0x06006514 RID: 25876 RVA: 0x001DA994 File Offset: 0x001D8B94
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.SetupCardTexture(loadedAsset as Texture);
			this.EnableLoading(false);
		}
	}

	// Token: 0x06006515 RID: 25877 RVA: 0x001DA9C8 File Offset: 0x001D8BC8
	public void SetupCardTexture(string cardName, string defaultCardName, bool unloadTexture = true)
	{
		string cardDefinititionImage = DownloadManager.Instance.GetCardDefinititionImage(cardName);
		this._unloadTexture = unloadTexture;
		if (DownloadManager.Instance.IsInBundle(cardDefinititionImage))
		{
			UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(cardDefinititionImage, true, 1);
			if (assetOrDownload != null)
			{
				this.SetupCardTexture(assetOrDownload as Texture);
				this.EnableLoading(false);
			}
			else
			{
				this.SetupCardTexture(Resources.Load(ResourcesFolderPathHelper.GetFullPath(defaultCardName, ResourcesFolderPathHelper.GamePlayCards)) as Texture);
				this.EnableLoading(true);
			}
		}
		else
		{
			Texture texture = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(cardName, ResourcesFolderPathHelper.GamePlayCards)) as Texture) ?? (Resources.Load(ResourcesFolderPathHelper.GetFullPath(defaultCardName, ResourcesFolderPathHelper.GamePlayCards)) as Texture);
			this.SetupCardTexture(texture);
			this.EnableLoading(false);
		}
	}

	// Token: 0x06006516 RID: 25878 RVA: 0x001DAA90 File Offset: 0x001D8C90
	private void SetupCardTexture(Texture texture)
	{
		this.Card.mainTexture = texture;
	}

	// Token: 0x06006517 RID: 25879 RVA: 0x001DAAA0 File Offset: 0x001D8CA0
	private void EnableLoading(bool enable)
	{
		if (this.loadingSprite != null)
		{
			this.loadingSprite.SetActive(enable);
		}
	}

	// Token: 0x06006518 RID: 25880 RVA: 0x001DAAC0 File Offset: 0x001D8CC0
	public void OverrideUnloadTexture(bool unload)
	{
		this._unloadTexture = unload;
	}

	// Token: 0x06006519 RID: 25881 RVA: 0x001DAACC File Offset: 0x001D8CCC
	protected override void DestroyReference()
	{
		base.DestroyReference();
		if (this._unloadTexture)
		{
			Resources.UnloadAsset(this.Card.mainTexture);
		}
	}

	// Token: 0x040056B6 RID: 22198
	public UITexture Card;

	// Token: 0x040056B7 RID: 22199
	public GameObject loadingSprite;

	// Token: 0x040056B8 RID: 22200
	protected bool _unloadTexture;
}
