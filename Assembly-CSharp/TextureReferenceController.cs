using System;
using UnityEngine;

// Token: 0x02000AED RID: 2797
public class TextureReferenceController : AssetReferenceComponent
{
	// Token: 0x17000914 RID: 2324
	// (get) Token: 0x060052C3 RID: 21187 RVA: 0x0017DE80 File Offset: 0x0017C080
	public static TextureReferenceController Instance
	{
		get
		{
			if (TextureReferenceController._instance == null)
			{
				TextureReferenceController._instance = UIController.Instance.GetComponent<TextureReferenceController>();
			}
			return TextureReferenceController._instance;
		}
	}

	// Token: 0x17000915 RID: 2325
	// (get) Token: 0x060052C4 RID: 21188 RVA: 0x0017DEB4 File Offset: 0x0017C0B4
	public static bool IsValid
	{
		get
		{
			return TextureReferenceController._instance != null;
		}
	}

	// Token: 0x060052C5 RID: 21189 RVA: 0x0017DEC4 File Offset: 0x0017C0C4
	public void DownloadTexture(string id, Action startCallback = null, Action finishCallback = null)
	{
		this._startCallback = startCallback;
		this._finishCallback = finishCallback;
		this._id = id;
		this.DownloadAsset();
	}

	// Token: 0x060052C6 RID: 21190 RVA: 0x0017DEE4 File Offset: 0x0017C0E4
	private void DownloadAsset()
	{
		if (DownloadManager.Instance.IsInBundle(this._id))
		{
			UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(this._id, true, 1);
			if (assetOrDownload != null)
			{
				this.textObj.mainTexture = (assetOrDownload as Texture);
				if (this._finishCallback != null)
				{
					this._finishCallback();
				}
			}
			else if (this._startCallback != null)
			{
				this._startCallback();
			}
		}
		else if (this._finishCallback != null)
		{
			this._finishCallback();
		}
	}

	// Token: 0x060052C7 RID: 21191 RVA: 0x0017DF80 File Offset: 0x0017C180
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			this.textObj.mainTexture = (loadedAsset as Texture);
			if (this._finishCallback != null)
			{
				this._finishCallback();
			}
		}
	}

	// Token: 0x060052C8 RID: 21192 RVA: 0x0017DFC8 File Offset: 0x0017C1C8
	public void RemoveCallbacks()
	{
		this._startCallback = null;
		this._finishCallback = null;
	}

	// Token: 0x060052C9 RID: 21193 RVA: 0x0017DFD8 File Offset: 0x0017C1D8
	public Texture GetCachedTexture(string id)
	{
		if (this.textObj.mainTexture != null && id == this.textObj.mainTexture.name)
		{
			return this.textObj.mainTexture;
		}
		return null;
	}

	// Token: 0x060052CA RID: 21194 RVA: 0x0017E024 File Offset: 0x0017C224
	public void RemoveTexture()
	{
		if (this.textObj.mainTexture != null)
		{
			this.textObj.mainTexture = null;
		}
		base.RemoveReference();
	}

	// Token: 0x0400436B RID: 17259
	public UITexture textObj;

	// Token: 0x0400436C RID: 17260
	private static TextureReferenceController _instance;

	// Token: 0x0400436D RID: 17261
	private Action _finishCallback;

	// Token: 0x0400436E RID: 17262
	private Action _startCallback;

	// Token: 0x0400436F RID: 17263
	private string _id = string.Empty;
}
