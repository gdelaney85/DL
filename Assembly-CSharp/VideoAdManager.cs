using System;
using System.Collections.Generic;
using FyberPlugin;
using UnityEngine;

// Token: 0x02000DC8 RID: 3528
public class VideoAdManager : MonoBehaviour
{
	// Token: 0x17000C31 RID: 3121
	// (get) Token: 0x06006BC2 RID: 27586 RVA: 0x001FAA94 File Offset: 0x001F8C94
	// (set) Token: 0x06006BC3 RID: 27587 RVA: 0x001FAA9C File Offset: 0x001F8C9C
	public bool IsSDKLoaded { get; protected set; }

	// Token: 0x06006BC4 RID: 27588 RVA: 0x001FAAA8 File Offset: 0x001F8CA8
	private void OnApplicationPause(bool pauseStatus)
	{
		if (!this._enabled)
		{
			return;
		}
		this.was_paused = true;
		FyberAdColonyFix.AndroidPause();
	}

	// Token: 0x06006BC5 RID: 27589 RVA: 0x001FAAC4 File Offset: 0x001F8CC4
	private void Update()
	{
		if (!this._enabled)
		{
			return;
		}
		if (this.was_paused)
		{
			this.was_paused = false;
			FyberAdColonyFix.AndroidResume();
		}
	}

	// Token: 0x06006BC6 RID: 27590 RVA: 0x001FAAEC File Offset: 0x001F8CEC
	public virtual void Init(bool notifyUser, bool userVirtualCurrency, bool enable, string appId, string userId, string securityToken)
	{
		this._notifyUser = notifyUser;
		this._useVirtualCurrency = userVirtualCurrency;
		this._enabled = enable;
		if (this._enabled)
		{
			Fyber.With(appId).WithUserId(userId).WithSecurityToken(securityToken).Start();
			FyberAdColonyFix.AndroidInitializePlugin();
			FyberCallback.AdAvailable += this.OnAdAvailable;
			FyberCallback.AdNotAvailable += this.OnAdNotAvailable;
			FyberCallback.RequestFail += this.OnRequestFail;
			FyberCallback.AdStarted += this.OnAdStarted;
			FyberCallback.AdFinished += this.OnAdFinished;
			FyberCallback.VirtualCurrencySuccess += this.OnCurrencyResponse;
			FyberCallback.VirtualCurrencyError += this.OnCurrencyErrorResponse;
		}
		this.IsSDKLoaded = true;
	}

	// Token: 0x06006BC7 RID: 27591 RVA: 0x001FABB8 File Offset: 0x001F8DB8
	public void RegisterOnAdAvailable(Action action)
	{
		this._rewardVideoAdAvailable = action;
	}

	// Token: 0x06006BC8 RID: 27592 RVA: 0x001FABC4 File Offset: 0x001F8DC4
	public void UnregisterOnAdAvailable(Action action)
	{
		if (this._rewardVideoAdAvailable == action)
		{
			this._rewardVideoAdAvailable = null;
		}
	}

	// Token: 0x06006BC9 RID: 27593 RVA: 0x001FABE0 File Offset: 0x001F8DE0
	public void RegisterOnOfferWallAvailable(Action action)
	{
		this._offerWallAvailable = action;
	}

	// Token: 0x06006BCA RID: 27594 RVA: 0x001FABEC File Offset: 0x001F8DEC
	public void UnRegisterOnOfferWallAvailable(Action action)
	{
		if (this._offerWallAvailable == action)
		{
			this._offerWallAvailable = null;
		}
	}

	// Token: 0x06006BCB RID: 27595 RVA: 0x001FAC08 File Offset: 0x001F8E08
	private void OnAdAvailable(Ad ad)
	{
		this.AdAvailable(ad);
	}

	// Token: 0x06006BCC RID: 27596 RVA: 0x001FAC14 File Offset: 0x001F8E14
	protected virtual void AdAvailable(Ad ad)
	{
		AdFormat adFormat = ad.AdFormat;
		if (adFormat != AdFormat.OFFER_WALL)
		{
			if (adFormat == AdFormat.REWARDED_VIDEO)
			{
				this._rewardedVideoAd = ad;
				if (this._rewardVideoAdAvailable != null)
				{
					this._rewardVideoAdAvailable();
					this._rewardVideoAdAvailable = null;
				}
			}
		}
		else
		{
			this._offerWallAd = ad;
			if (this._offerWallAvailable != null)
			{
				this._offerWallAvailable();
				this._offerWallAvailable = null;
			}
		}
	}

	// Token: 0x06006BCD RID: 27597 RVA: 0x001FAC8C File Offset: 0x001F8E8C
	private void OnAdNotAvailable(AdFormat adFormat)
	{
		this.AdNotAvailable(adFormat);
	}

	// Token: 0x06006BCE RID: 27598 RVA: 0x001FAC98 File Offset: 0x001F8E98
	protected virtual void AdNotAvailable(AdFormat adFormat)
	{
		if (adFormat != AdFormat.OFFER_WALL)
		{
			if (adFormat == AdFormat.REWARDED_VIDEO)
			{
				this.ResetRewardedVideo();
			}
		}
		else
		{
			this.ResetOfferWall();
		}
	}

	// Token: 0x06006BCF RID: 27599 RVA: 0x001FACD0 File Offset: 0x001F8ED0
	private void OnAdStarted(Ad ad)
	{
		this.AdStarted(ad);
	}

	// Token: 0x06006BD0 RID: 27600 RVA: 0x001FACDC File Offset: 0x001F8EDC
	protected virtual void AdStarted(Ad ad)
	{
		AdFormat adFormat = ad.AdFormat;
		if (adFormat != AdFormat.REWARDED_VIDEO)
		{
		}
	}

	// Token: 0x06006BD1 RID: 27601 RVA: 0x001FAD04 File Offset: 0x001F8F04
	private void OnAdFinished(AdResult result)
	{
		this.AdFinished(result);
	}

	// Token: 0x06006BD2 RID: 27602 RVA: 0x001FAD10 File Offset: 0x001F8F10
	protected virtual void AdFinished(AdResult result)
	{
		AdFormat adFormat = result.AdFormat;
		if (adFormat != AdFormat.REWARDED_VIDEO)
		{
		}
	}

	// Token: 0x06006BD3 RID: 27603 RVA: 0x001FAD38 File Offset: 0x001F8F38
	private void OnCurrencyResponse(VirtualCurrencyResponse response)
	{
		this.CurrencyResponse(response);
	}

	// Token: 0x06006BD4 RID: 27604 RVA: 0x001FAD44 File Offset: 0x001F8F44
	protected virtual void CurrencyResponse(VirtualCurrencyResponse response)
	{
	}

	// Token: 0x06006BD5 RID: 27605 RVA: 0x001FAD48 File Offset: 0x001F8F48
	private void OnCurrencyErrorResponse(VirtualCurrencyErrorResponse errorResponse)
	{
		this.CurrencyErrorResponse(errorResponse);
	}

	// Token: 0x06006BD6 RID: 27606 RVA: 0x001FAD54 File Offset: 0x001F8F54
	protected virtual void CurrencyErrorResponse(VirtualCurrencyErrorResponse errorResponse)
	{
	}

	// Token: 0x06006BD7 RID: 27607 RVA: 0x001FAD58 File Offset: 0x001F8F58
	private void OnRequestFail(RequestError error)
	{
		this.RequestFail(error);
	}

	// Token: 0x06006BD8 RID: 27608 RVA: 0x001FAD64 File Offset: 0x001F8F64
	protected virtual void RequestFail(RequestError error)
	{
		this.ResetRewardedVideo();
	}

	// Token: 0x06006BD9 RID: 27609 RVA: 0x001FAD6C File Offset: 0x001F8F6C
	private void ResetRewardedVideo()
	{
		this._rewardedVideoAd = null;
		this._rewardedVideoRequested = false;
	}

	// Token: 0x06006BDA RID: 27610 RVA: 0x001FAD7C File Offset: 0x001F8F7C
	private void ResetOfferWall()
	{
		this._offerWallAd = null;
		this._offerWallRequested = false;
	}

	// Token: 0x06006BDB RID: 27611 RVA: 0x001FAD8C File Offset: 0x001F8F8C
	public void RequestRewardedVideo()
	{
		if (!this._enabled)
		{
			return;
		}
		if (this._rewardedVideoRequested)
		{
			return;
		}
		if (this._useVirtualCurrency)
		{
			VirtualCurrencyRequester requester = VirtualCurrencyRequester.Create();
			RewardedVideoRequester.Create().NotifyUserOnCompletion(this._notifyUser).WithVirtualCurrencyRequester(requester).Request();
		}
		else
		{
			RewardedVideoRequester.Create().NotifyUserOnCompletion(this._notifyUser).Request();
		}
		this._rewardedVideoRequested = true;
	}

	// Token: 0x06006BDC RID: 27612 RVA: 0x001FAE00 File Offset: 0x001F9000
	public void RequestOfferWall()
	{
		if (!this._enabled)
		{
			return;
		}
		if (this._offerWallRequested)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("pub0", "offerwall");
		dictionary.Add("pub1", GlobalAppData.ShortVersion);
		OfferWallRequester.Create().CloseOnRedirect(true).AddParameters(dictionary).Request();
		this._offerWallRequested = true;
	}

	// Token: 0x06006BDD RID: 27613 RVA: 0x001FAE68 File Offset: 0x001F9068
	public virtual void ShowRewardedVideo()
	{
		if (this._rewardedVideoAd != null)
		{
			this._rewardedVideoAd.Start();
			this.ResetRewardedVideo();
		}
	}

	// Token: 0x06006BDE RID: 27614 RVA: 0x001FAE88 File Offset: 0x001F9088
	public virtual void ShowWallOffer()
	{
		if (this._offerWallAd != null)
		{
			this._offerWallAd.Start();
			this.ResetOfferWall();
		}
	}

	// Token: 0x06006BDF RID: 27615 RVA: 0x001FAEA8 File Offset: 0x001F90A8
	public bool IsRewardedVideoAvailable()
	{
		return this._rewardedVideoAd != null;
	}

	// Token: 0x06006BE0 RID: 27616 RVA: 0x001FAEB8 File Offset: 0x001F90B8
	public bool IsOfferWallAvailable()
	{
		return this._offerWallAd != null;
	}

	// Token: 0x06006BE1 RID: 27617 RVA: 0x001FAEC8 File Offset: 0x001F90C8
	public bool IsEnabled()
	{
		return this._enabled;
	}

	// Token: 0x06006BE2 RID: 27618 RVA: 0x001FAED0 File Offset: 0x001F90D0
	public bool RewardVideoFinished(AdResult result)
	{
		return result.AdFormat == AdFormat.REWARDED_VIDEO && result.Status == AdStatus.OK && "CLOSE_FINISHED" == result.Message;
	}

	// Token: 0x04005ACE RID: 23246
	private const string CloseFinished = "CLOSE_FINISHED";

	// Token: 0x04005ACF RID: 23247
	private const string CloseAborted = "CLOSE_ABORTED";

	// Token: 0x04005AD0 RID: 23248
	private const string CloseError = "ERROR";

	// Token: 0x04005AD1 RID: 23249
	private const string Param1Key = "pub0";

	// Token: 0x04005AD2 RID: 23250
	private const string Param2Key = "pub1";

	// Token: 0x04005AD3 RID: 23251
	private const string ProviderInfo = "offerwall";

	// Token: 0x04005AD4 RID: 23252
	private bool _enabled;

	// Token: 0x04005AD5 RID: 23253
	private bool _notifyUser;

	// Token: 0x04005AD6 RID: 23254
	private bool _useVirtualCurrency;

	// Token: 0x04005AD7 RID: 23255
	private bool _rewardedVideoRequested;

	// Token: 0x04005AD8 RID: 23256
	private bool _offerWallRequested;

	// Token: 0x04005AD9 RID: 23257
	private Ad _rewardedVideoAd;

	// Token: 0x04005ADA RID: 23258
	private Ad _offerWallAd;

	// Token: 0x04005ADB RID: 23259
	private Action _rewardVideoAdAvailable;

	// Token: 0x04005ADC RID: 23260
	private Action _offerWallAvailable;

	// Token: 0x04005ADD RID: 23261
	private bool was_paused = true;
}
