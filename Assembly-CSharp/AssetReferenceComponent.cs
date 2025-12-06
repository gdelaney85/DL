using System;
using UnityEngine;

// Token: 0x02000D49 RID: 3401
public class AssetReferenceComponent : MonoBehaviour
{
	// Token: 0x140000A6 RID: 166
	// (add) Token: 0x060064D5 RID: 25813 RVA: 0x001D9FC0 File Offset: 0x001D81C0
	// (remove) Token: 0x060064D6 RID: 25814 RVA: 0x001D9FDC File Offset: 0x001D81DC
	public event AssetReferenceComponent.AssetLoadedDelegate AssetLoadedEvent;

	// Token: 0x17000B60 RID: 2912
	// (get) Token: 0x060064D7 RID: 25815 RVA: 0x001D9FF8 File Offset: 0x001D81F8
	public bool IsAssetLoaded
	{
		get
		{
			return this._asset != null;
		}
	}

	// Token: 0x17000B61 RID: 2913
	// (get) Token: 0x060064D8 RID: 25816 RVA: 0x001DA008 File Offset: 0x001D8208
	public string Error
	{
		get
		{
			return this._error;
		}
	}

	// Token: 0x060064D9 RID: 25817 RVA: 0x001DA010 File Offset: 0x001D8210
	public UnityEngine.Object GetAssetOrDownload(string assetId, bool loadMainAsset, int priority)
	{
		if (!string.IsNullOrEmpty(this._assetId))
		{
			if (this._assetId.Equals(assetId))
			{
				return (!this.IsAssetLoaded) ? null : this._asset;
			}
			this.RemoveReference();
		}
		this.SetAssetId(assetId);
		if (string.IsNullOrEmpty(assetId))
		{
			return null;
		}
		UnityEngine.Object asset = AssetBundleManager.Instance.GetAsset(this._assetId, this);
		if (asset != null)
		{
			this.SetAssetObject(asset);
			return asset;
		}
		if (AssetBundleManager.Instance.HasError(this._assetId))
		{
			this._error = AssetBundleManager.Instance.Error(this._assetId);
		}
		else
		{
			AssetBundleManager.Instance.DownloadAsset(this._assetId, loadMainAsset, false, priority, this);
		}
		return null;
	}

	// Token: 0x060064DA RID: 25818 RVA: 0x001DA0DC File Offset: 0x001D82DC
	private void SetAssetId(string assetId)
	{
		this._assetId = assetId;
		this._asset = null;
		this._error = null;
	}

	// Token: 0x060064DB RID: 25819 RVA: 0x001DA0F4 File Offset: 0x001D82F4
	protected void SetAssetObject(UnityEngine.Object obj)
	{
		this._asset = obj;
	}

	// Token: 0x060064DC RID: 25820 RVA: 0x001DA100 File Offset: 0x001D8300
	protected void RemoveReference()
	{
		if (string.IsNullOrEmpty(this._assetId))
		{
			return;
		}
		if (AssetBundleManager.Instance != null)
		{
			AssetBundleManager.Instance.RemoveAssetReference(this._assetId, this);
		}
		this._assetId = string.Empty;
		this._asset = null;
	}

	// Token: 0x060064DD RID: 25821 RVA: 0x001DA154 File Offset: 0x001D8354
	private void OnDestroy()
	{
		this.DestroyReference();
	}

	// Token: 0x060064DE RID: 25822 RVA: 0x001DA15C File Offset: 0x001D835C
	protected virtual void DestroyReference()
	{
		this.RemoveReference();
	}

	// Token: 0x060064DF RID: 25823 RVA: 0x001DA164 File Offset: 0x001D8364
	public virtual void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		this.SetAssetObject(loadedAsset);
		this.DispatchAssetLoaded();
	}

	// Token: 0x060064E0 RID: 25824 RVA: 0x001DA174 File Offset: 0x001D8374
	public virtual void OnAssetFailed(string error)
	{
		this._error = error;
	}

	// Token: 0x060064E1 RID: 25825 RVA: 0x001DA180 File Offset: 0x001D8380
	protected void DispatchAssetLoaded()
	{
		if (this.AssetLoadedEvent != null)
		{
			this.AssetLoadedEvent();
		}
	}

	// Token: 0x040056A2 RID: 22178
	private string _assetId;

	// Token: 0x040056A3 RID: 22179
	private string _error;

	// Token: 0x040056A4 RID: 22180
	private UnityEngine.Object _asset;

	// Token: 0x02000E8C RID: 3724
	// (Invoke) Token: 0x06006FEE RID: 28654
	public delegate void AssetLoadedDelegate();
}
