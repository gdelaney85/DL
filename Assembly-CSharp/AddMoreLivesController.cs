using System;
using UnityEngine;

// Token: 0x02000A4C RID: 2636
public class AddMoreLivesController : MonoBehaviour
{
	// Token: 0x06004DB5 RID: 19893 RVA: 0x0015D21C File Offset: 0x0015B41C
	private void Awake()
	{
		this._videosEnabled = ServiceLocator.Instance.VideoAdMgr.IsEnabled();
		if (this._videosEnabled)
		{
			this.PrepareVideo();
		}
		this.Initialize();
	}

	// Token: 0x06004DB6 RID: 19894 RVA: 0x0015D258 File Offset: 0x0015B458
	public void Initialize()
	{
		this.ShowVideoAd(this._videosEnabled);
		this.ShowFacebookGift();
	}

	// Token: 0x06004DB7 RID: 19895 RVA: 0x0015D26C File Offset: 0x0015B46C
	private void PrepareVideo()
	{
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.UpdateLiveReward();
	}

	// Token: 0x06004DB8 RID: 19896 RVA: 0x0015D298 File Offset: 0x0015B498
	private void ShowVideoAd(bool show)
	{
		bool flag = ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives);
		bool flag2 = show && flag;
		this.VideoAdsEnabled.SetActive(flag2);
		this.VideoAdsDisabled.SetActive(!flag2);
	}

	// Token: 0x06004DB9 RID: 19897 RVA: 0x0015D2E8 File Offset: 0x0015B4E8
	private void LateUpdate()
	{
		this.ShowFacebookGift();
	}

	// Token: 0x06004DBA RID: 19898 RVA: 0x0015D2F0 File Offset: 0x0015B4F0
	private void ShowFacebookGift()
	{
		this.FacebookLivesInfoEnabled.SetActive(!UserState.Instance.GivenFacebookGift);
	}

	// Token: 0x04003CF1 RID: 15601
	public GameObject VideoAdsEnabled;

	// Token: 0x04003CF2 RID: 15602
	public GameObject VideoAdsDisabled;

	// Token: 0x04003CF3 RID: 15603
	public GameObject FacebookLivesInfoEnabled;

	// Token: 0x04003CF4 RID: 15604
	private bool _videosEnabled;
}
