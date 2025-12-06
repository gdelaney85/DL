using System;
using UnityEngine;

// Token: 0x02000D54 RID: 3412
public class PrefabReferenceComponent : AssetReferenceComponent
{
	// Token: 0x140000AA RID: 170
	// (add) Token: 0x06006544 RID: 25924 RVA: 0x001DB704 File Offset: 0x001D9904
	// (remove) Token: 0x06006545 RID: 25925 RVA: 0x001DB720 File Offset: 0x001D9920
	public event PrefabReferenceComponent.PrefabInstantiateDelegate PrefabInstantiateEvent;

	// Token: 0x140000AB RID: 171
	// (add) Token: 0x06006546 RID: 25926 RVA: 0x001DB73C File Offset: 0x001D993C
	// (remove) Token: 0x06006547 RID: 25927 RVA: 0x001DB758 File Offset: 0x001D9958
	public event AssetReferenceComponent.AssetLoadedDelegate AssetDependentEvent;

	// Token: 0x17000B66 RID: 2918
	// (get) Token: 0x06006548 RID: 25928 RVA: 0x001DB774 File Offset: 0x001D9974
	public bool IsDefaultPrefabLoaded
	{
		get
		{
			return this._defaultPrefabLoaded;
		}
	}

	// Token: 0x17000B67 RID: 2919
	// (get) Token: 0x06006549 RID: 25929 RVA: 0x001DB77C File Offset: 0x001D997C
	public bool IsAssetReadyAndCached
	{
		get
		{
			return this._isDownloadedDragonGameBundle && base.IsAssetLoaded;
		}
	}

	// Token: 0x0600654A RID: 25930 RVA: 0x001DB794 File Offset: 0x001D9994
	private void Awake()
	{
		this.LoadPrefab();
	}

	// Token: 0x0600654B RID: 25931 RVA: 0x001DB79C File Offset: 0x001D999C
	private string GetPrefabName()
	{
		if (!string.IsNullOrEmpty(this.prefabName))
		{
			if (string.IsNullOrEmpty(this.defaultPrefabName))
			{
				this._defaultPrefabLoaded = false;
				return this.prefabName;
			}
			if (AssetBundleManager.Instance.IsAssetReady(this.prefabName))
			{
				this._defaultPrefabLoaded = false;
				return this.prefabName;
			}
			this._defaultPrefabLoaded = true;
			return this.defaultPrefabName;
		}
		else
		{
			if (!string.IsNullOrEmpty(this.defaultPrefabName))
			{
				this._defaultPrefabLoaded = true;
				return this.defaultPrefabName;
			}
			Debug.LogError("PrefabReferenceComponent : missing prefab and default prefab");
			return null;
		}
	}

	// Token: 0x0600654C RID: 25932 RVA: 0x001DB834 File Offset: 0x001D9A34
	private void LoadPrefab()
	{
		if (!string.IsNullOrEmpty(this.prefabDependent))
		{
			this._prefabDependentAssetBundleName = DownloadManager.Instance.AddBundleSuffix(this.prefabDependent);
		}
		this._isDownloadedDragonGameBundle = (string.IsNullOrEmpty(this._prefabDependentAssetBundleName) || DownloadManager.Instance.IsAssetCached(this._prefabDependentAssetBundleName));
		string text = this.GetPrefabName();
		if (!string.IsNullOrEmpty(text))
		{
			UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(text, false, 5);
			if (assetOrDownload != null)
			{
				this.InstantiatePrefab(assetOrDownload);
			}
		}
		if (!this._isDownloadedDragonGameBundle && DownloadManager.IsValid)
		{
			DownloadManager.Instance.RegisterDownloadAndNotify(this._prefabDependentAssetBundleName, base.gameObject, new Action(this.TryLoadAssetDependentEvent));
		}
	}

	// Token: 0x0600654D RID: 25933 RVA: 0x001DB8F8 File Offset: 0x001D9AF8
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.SetAssetObject(loadedAsset);
		if (loadedAsset != null)
		{
			this.InstantiatePrefab(loadedAsset);
		}
		base.DispatchAssetLoaded();
	}

	// Token: 0x0600654E RID: 25934 RVA: 0x001DB928 File Offset: 0x001D9B28
	private void InstantiatePrefab(UnityEngine.Object loadedAsset)
	{
		this._prefabClone = (UnityEngine.Object.Instantiate(loadedAsset) as GameObject);
		this._prefabClone.transform.parent = base.transform;
		this._prefabClone.transform.ChangeLayerAndChildrens(base.gameObject.layer);
		this._prefabClone.transform.localPosition = Vector3.zero;
		this._prefabClone.transform.localScale = Vector3.one;
		this._prefabClone.transform.localRotation = Quaternion.identity;
		this.PreparePrefab();
		if (this.PrefabInstantiateEvent != null)
		{
			this.PrefabInstantiateEvent();
		}
		this.TryLoadAssetDependentEvent();
	}

	// Token: 0x0600654F RID: 25935 RVA: 0x001DB9D8 File Offset: 0x001D9BD8
	private void TryLoadAssetDependentEvent()
	{
		this._isDownloadedDragonGameBundle = true;
		if (this.AssetDependentEvent != null && this.IsAssetReadyAndCached)
		{
			this.AssetDependentEvent();
			this.AssetDependentEvent = null;
		}
	}

	// Token: 0x06006550 RID: 25936 RVA: 0x001DBA0C File Offset: 0x001D9C0C
	protected virtual void PreparePrefab()
	{
	}

	// Token: 0x06006551 RID: 25937 RVA: 0x001DBA10 File Offset: 0x001D9C10
	private void OnDisable()
	{
		if (DownloadManager.IsValid)
		{
			DownloadManager.Instance.UnregisterDownloadAndNotify(base.gameObject);
		}
	}

	// Token: 0x040056D4 RID: 22228
	public string prefabDependent;

	// Token: 0x040056D5 RID: 22229
	public string prefabName;

	// Token: 0x040056D6 RID: 22230
	public string defaultPrefabName;

	// Token: 0x040056D7 RID: 22231
	private bool _defaultPrefabLoaded;

	// Token: 0x040056D8 RID: 22232
	private bool _isDownloadedDragonGameBundle;

	// Token: 0x040056D9 RID: 22233
	protected GameObject _prefabClone;

	// Token: 0x040056DA RID: 22234
	private string _prefabDependentAssetBundleName = string.Empty;

	// Token: 0x02000EA5 RID: 3749
	// (Invoke) Token: 0x06007052 RID: 28754
	public delegate void PrefabInstantiateDelegate();
}
