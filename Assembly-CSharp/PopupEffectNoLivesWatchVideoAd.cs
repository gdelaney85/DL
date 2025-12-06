using System;
using UnityEngine;

// Token: 0x02000D2B RID: 3371
public class PopupEffectNoLivesWatchVideoAd : ViewController
{
	// Token: 0x060063FB RID: 25595 RVA: 0x001D5440 File Offset: 0x001D3640
	public static PopupEffectNoLivesWatchVideoAd Create()
	{
		GameObject original = Resources.Load("Popups/PopupNoLivesWatchVideoAd") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupEffectNoLivesWatchVideoAd component = gameObject.GetComponent<PopupEffectNoLivesWatchVideoAd>();
		component.Init();
		return component;
	}

	// Token: 0x060063FC RID: 25596 RVA: 0x001D5474 File Offset: 0x001D3674
	public void SetOnCloseDelegate(PopupEffectNoLivesWatchVideoAd.OnCloseDelegate closeDelegate)
	{
		this._onCloseDelegate = closeDelegate;
	}

	// Token: 0x060063FD RID: 25597 RVA: 0x001D5480 File Offset: 0x001D3680
	public void OnOpenVideoAd()
	{
		this._openedVideo = true;
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			this.ShowVideoAd();
		}
		else
		{
			this.ShowPrepareVideoAd();
		}
	}

	// Token: 0x060063FE RID: 25598 RVA: 0x001D54BC File Offset: 0x001D36BC
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoLive("LivesPlus");
		this.OnClose();
	}

	// Token: 0x060063FF RID: 25599 RVA: 0x001D54D8 File Offset: 0x001D36D8
	private void ShowPrepareVideoAd()
	{
		if (this.loadingSprite != null)
		{
			this.loadingSprite.SetActive(true);
		}
		if (this.watchVideo != null)
		{
			this.watchVideo.isEnabled = false;
		}
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x06006400 RID: 25600 RVA: 0x001D554C File Offset: 0x001D374C
	public override void OnClose()
	{
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		base.OnClose();
		if (this._onCloseDelegate != null)
		{
			this._onCloseDelegate(this._openedVideo);
		}
	}

	// Token: 0x040055A0 RID: 21920
	public UIButton watchVideo;

	// Token: 0x040055A1 RID: 21921
	public GameObject loadingSprite;

	// Token: 0x040055A2 RID: 21922
	private PopupEffectNoLivesWatchVideoAd.OnCloseDelegate _onCloseDelegate;

	// Token: 0x040055A3 RID: 21923
	public bool _openedVideo;

	// Token: 0x02000EA2 RID: 3746
	// (Invoke) Token: 0x06007046 RID: 28742
	public delegate void OnCloseDelegate(bool openedVideo);
}
