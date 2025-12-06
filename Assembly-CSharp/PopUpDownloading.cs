using System;
using UnityEngine;

// Token: 0x02000D07 RID: 3335
public class PopUpDownloading : ViewController
{
	// Token: 0x060062A9 RID: 25257 RVA: 0x001CD108 File Offset: 0x001CB308
	public static PopUpDownloading Create()
	{
		GameObject original = Resources.Load("Popups/PopupDownloading") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpDownloading component = gameObject.GetComponent<PopUpDownloading>();
		component.Init();
		return component;
	}

	// Token: 0x060062AA RID: 25258 RVA: 0x001CD13C File Offset: 0x001CB33C
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x060062AB RID: 25259 RVA: 0x001CD144 File Offset: 0x001CB344
	public void SetAssetDownloaded(string asset)
	{
		this.popupType = PopUpDownloading.TypePopupDownload.Nodemap;
		this.nameAsset = asset;
		this.assetToDownload = DownloadManager.Instance.AddBundleSuffix(asset);
	}

	// Token: 0x060062AC RID: 25260 RVA: 0x001CD168 File Offset: 0x001CB368
	private void Update()
	{
		if (this.popupType == PopUpDownloading.TypePopupDownload.Level)
		{
			if (this.ProgressBar != null)
			{
				this.ProgressBar.GetComponent<UIProgressBar>().value = Mathf.Clamp01(ServiceLocator.Instance.LoadingManager.DownloadProgress());
			}
			if (ServiceLocator.Instance.LoadingManager.HasCurrentDownloadSucceed())
			{
				this.OnClose();
				if (ServiceLocator.Instance.LoadingManager.ShowPopupPlayAfterDownload)
				{
					SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlay(UserState.Instance.CurrentLevel);
				}
			}
			if (ServiceLocator.Instance.LoadingManager.HasCurrentDownloadFailed())
			{
				this.OnClose();
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED, true);
			}
		}
		else
		{
			if (this.ProgressBar != null)
			{
				this.ProgressBar.GetComponent<UIProgressBar>().value = Mathf.Clamp01(DownloadManager.Instance.ProgressOfBundles(new string[]
				{
					this.assetToDownload
				}));
			}
			if (TextureReferenceController.Instance.GetCachedTexture(this.nameAsset) != null)
			{
				this.OnClose();
			}
			if (DownloadManager.Instance.GetError(this.assetToDownload) != null)
			{
				this.OnClose();
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED, true);
			}
		}
	}

	// Token: 0x060062AD RID: 25261 RVA: 0x001CD2B0 File Offset: 0x001CB4B0
	public override void OnClose()
	{
		if (this.popupType == PopUpDownloading.TypePopupDownload.Nodemap)
		{
			TextureReferenceController.Instance.RemoveCallbacks();
		}
		base.OnClose();
	}

	// Token: 0x04005432 RID: 21554
	private PopUpDownloading.TypePopupDownload popupType;

	// Token: 0x04005433 RID: 21555
	public GameObject ProgressBar;

	// Token: 0x04005434 RID: 21556
	private string assetToDownload;

	// Token: 0x04005435 RID: 21557
	private string nameAsset;

	// Token: 0x02000D08 RID: 3336
	public enum TypePopupDownload
	{
		// Token: 0x04005437 RID: 21559
		Level,
		// Token: 0x04005438 RID: 21560
		Nodemap
	}
}
