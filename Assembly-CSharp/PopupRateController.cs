using System;
using UnityEngine;

// Token: 0x02000ABB RID: 2747
public class PopupRateController : ViewController
{
	// Token: 0x0600514D RID: 20813 RVA: 0x00176204 File Offset: 0x00174404
	public static PopupRateController Create()
	{
		GameObject original = Resources.Load("Popups/PopupRate") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupRateController component = gameObject.GetComponent<PopupRateController>();
		component.Init();
		return component;
	}

	// Token: 0x0600514E RID: 20814 RVA: 0x00176238 File Offset: 0x00174438
	public void SetMode(PopupRateController.Mode mode)
	{
		if (mode != PopupRateController.Mode.Normal)
		{
			if (mode == PopupRateController.Mode.HavingFun)
			{
				this.setState(PopupRateController.State.Question);
			}
		}
		else
		{
			this.setState(PopupRateController.State.Rate);
			UserState.Instance.RateApp("PopupOpen", false, false);
		}
		this._mode = mode;
	}

	// Token: 0x0600514F RID: 20815 RVA: 0x0017628C File Offset: 0x0017448C
	public void setState(PopupRateController.State state)
	{
		bool flag = state == PopupRateController.State.Support;
		bool active = state == PopupRateController.State.Rate;
		bool active2 = state == PopupRateController.State.Question;
		this.rateButton.SetRecursiveActive(active);
		this.supportButton.SetRecursiveActive(flag);
		this.yesButton.SetRecursiveActive(active2);
		this.noButton.SetRecursiveActive(active2);
		this.tryLoadMainTexture(!flag, ref this.happyDragonBodyUITexture, "ds_fire_dragon_upgrade_popup");
		this.tryLoadMainTexture(!flag, ref this.happyDragonHandUITexture, "gr-hand");
		this.tryLoadMainTexture(flag, ref this.supportDragonUITexture, "dl_oops_dragon");
		this.happyDragonBodyUITexture.gameObject.SetRecursiveActive(!flag);
		this.havingFunLabel.gameObject.SetRecursiveActive(!flag);
		this.rateHeaderLabel.gameObject.SetRecursiveActive(!flag);
		this.supportDragonUITexture.gameObject.SetRecursiveActive(flag);
		this.supportLabel.gameObject.SetRecursiveActive(flag);
		this.supportHeaderLabel.gameObject.SetRecursiveActive(flag);
		this._state = state;
	}

	// Token: 0x06005150 RID: 20816 RVA: 0x0017638C File Offset: 0x0017458C
	public void OnRate()
	{
		DLUtils.LaunchAppStore(GlobalAppData.VersionURL);
		PopupRateController.Mode mode = this._mode;
		if (mode != PopupRateController.Mode.Normal)
		{
			if (mode == PopupRateController.Mode.HavingFun)
			{
				this._trackCloseAction = "Rate";
				UserState.Instance.OnPlayerHavingFunAndRated();
			}
		}
		else
		{
			UserState.Instance.RateApp("OpenPlatformStore", true, true);
		}
		this.OnClose();
	}

	// Token: 0x06005151 RID: 20817 RVA: 0x001763F4 File Offset: 0x001745F4
	public void RateLater()
	{
		if (this._mode == PopupRateController.Mode.Normal)
		{
			UserState.Instance.RateApp("PopupClose", true, false);
		}
		this.OnClose();
	}

	// Token: 0x06005152 RID: 20818 RVA: 0x0017641C File Offset: 0x0017461C
	public void OnSupport()
	{
		this._trackCloseAction = "Support";
		this.OnClose();
	}

	// Token: 0x06005153 RID: 20819 RVA: 0x00176430 File Offset: 0x00174630
	public override void OnClose()
	{
		SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		if (NodemapScenesController.Instance != null && !NodemapScenesController.Instance.commonElementsObj.settings.isActive)
		{
			this.tryUnloadMainTexture(ref this.happyDragonBodyUITexture);
			this.tryUnloadMainTexture(ref this.happyDragonHandUITexture);
			this.tryUnloadMainTexture(ref this.supportDragonUITexture);
		}
		if (this._mode == PopupRateController.Mode.HavingFun)
		{
			if (this._state == PopupRateController.State.Support)
			{
				UserState.Instance.OnPlayerNotHavingFun();
			}
			EventTrackerHelper.HavingFun(this._trackHavingFunAction, this._trackCloseAction);
		}
		UserState.Instance.OnRatePopupShown();
		base.OnClose();
	}

	// Token: 0x06005154 RID: 20820 RVA: 0x001764D8 File Offset: 0x001746D8
	public void OnYes()
	{
		this.setState(PopupRateController.State.Rate);
		this._trackHavingFunAction = "Yes";
	}

	// Token: 0x06005155 RID: 20821 RVA: 0x001764EC File Offset: 0x001746EC
	public void OnNo()
	{
		this.setState(PopupRateController.State.Support);
		this._trackHavingFunAction = "No";
	}

	// Token: 0x06005156 RID: 20822 RVA: 0x00176500 File Offset: 0x00174700
	private void tryLoadMainTexture(bool load, ref UITexture uiTexture, string texturePath)
	{
		if (!load || uiTexture.mainTexture != null)
		{
			return;
		}
		uiTexture.mainTexture = (Resources.Load(texturePath) as Texture);
	}

	// Token: 0x06005157 RID: 20823 RVA: 0x00176530 File Offset: 0x00174730
	private void tryUnloadMainTexture(ref UITexture uiTexture)
	{
		if (uiTexture != null)
		{
			Resources.UnloadAsset(uiTexture.mainTexture);
			uiTexture.mainTexture = null;
		}
	}

	// Token: 0x040041A2 RID: 16802
	private PopupRateController.Mode _mode;

	// Token: 0x040041A3 RID: 16803
	private PopupRateController.State _state;

	// Token: 0x040041A4 RID: 16804
	public UITexture happyDragonBodyUITexture;

	// Token: 0x040041A5 RID: 16805
	public UITexture happyDragonHandUITexture;

	// Token: 0x040041A6 RID: 16806
	public UITexture supportDragonUITexture;

	// Token: 0x040041A7 RID: 16807
	public UILabel supportLabel;

	// Token: 0x040041A8 RID: 16808
	public UILabel havingFunLabel;

	// Token: 0x040041A9 RID: 16809
	public UILabel rateHeaderLabel;

	// Token: 0x040041AA RID: 16810
	public UILabel supportHeaderLabel;

	// Token: 0x040041AB RID: 16811
	public GameObject yesButton;

	// Token: 0x040041AC RID: 16812
	public GameObject noButton;

	// Token: 0x040041AD RID: 16813
	public GameObject rateButton;

	// Token: 0x040041AE RID: 16814
	public GameObject supportButton;

	// Token: 0x040041AF RID: 16815
	private string _trackCloseAction = "PopupClose";

	// Token: 0x040041B0 RID: 16816
	private string _trackHavingFunAction = "Unknown";

	// Token: 0x02000ABC RID: 2748
	public enum Mode
	{
		// Token: 0x040041B2 RID: 16818
		Null,
		// Token: 0x040041B3 RID: 16819
		Normal,
		// Token: 0x040041B4 RID: 16820
		HavingFun
	}

	// Token: 0x02000ABD RID: 2749
	public enum State
	{
		// Token: 0x040041B6 RID: 16822
		Rate,
		// Token: 0x040041B7 RID: 16823
		Support,
		// Token: 0x040041B8 RID: 16824
		Question
	}
}
