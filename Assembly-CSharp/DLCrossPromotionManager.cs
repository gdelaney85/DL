using System;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.CrossPromotion;
using SocialPoint.Events;
using SocialPoint.Network;
using UnityEngine;

// Token: 0x02000D5E RID: 3422
public class DLCrossPromotionManager : CrossPromotionManager
{
	// Token: 0x0600659C RID: 26012 RVA: 0x001DCB48 File Offset: 0x001DAD48
	public DLCrossPromotionManager(MonoBehaviour mono, IAppEvents appEvent, IEventTracker eventTracker) : base(mono)
	{
		base.AppEvents = appEvent;
		this.TrackSystemEvent = new CrossPromotionManager.TrackEventDelegate(eventTracker.TrackSystemEvent);
		this.TrackUrgentSystemEvent = new CrossPromotionManager.TrackEventDelegate(eventTracker.TrackUrgentSystemEvent);
		this.CreateIcon = new CrossPromotionManager.CreateIconDelegate(this.CreateButtonCrossPromo);
		this.CreatePopup = new CrossPromotionManager.CreatePopupDelegate(this.CreatePopupCrossPromo);
	}

	// Token: 0x0600659D RID: 26013 RVA: 0x001DCBB4 File Offset: 0x001DADB4
	public void ParseCrossPromo(Attr data)
	{
		AttrDic asDic = data.AsDic;
		if (asDic.ContainsKey("xpromo"))
		{
			base.Init(asDic.Get("xpromo").AsDic);
		}
	}

	// Token: 0x0600659E RID: 26014 RVA: 0x001DCBF0 File Offset: 0x001DADF0
	private bool CanOpenPopupCrossPromo()
	{
		return !(IGameController.IGCInstance != null) && !(UnityEngine.Object.FindObjectOfType<GUIStart>() != null) && (!(NodemapScenesController.Instance != null) || !NodemapScenesController.Instance.DragonUpgradeIsValid || !NodemapScenesController.Instance.DragonUpgradeScreenUI.isActiveAndEnabled) && (!(NodemapScenesController.Instance != null) || !NodemapScenesController.Instance.ShopIsValid || !NodemapScenesController.Instance.ShopFullScreenUI.isActiveAndEnabled) && (!(NodemapScenesController.Instance != null) || !NodemapScenesController.Instance.GachaIsValid || !NodemapScenesController.Instance.GachaFullScreenUI.isActiveAndEnabled);
	}

	// Token: 0x0600659F RID: 26015 RVA: 0x001DCCC4 File Offset: 0x001DAEC4
	public void StartCrossPromo()
	{
		if (this._firstTime)
		{
			this._firstTime = false;
			GlobalData globalByKey = GameData.Instance.GetGlobalByKey("minimum_node_cross_promo", "0");
			if (globalByKey != null && UserState.Instance.LevelHasBeenCompleted(globalByKey.AsInt) && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
			{
				base.Start();
			}
		}
	}

	// Token: 0x060065A0 RID: 26016 RVA: 0x001DCD2C File Offset: 0x001DAF2C
	public void CreatePopupCrossPromo()
	{
		UIController.Instance.Push(POPUP_TYPE.CROSS_PROMO, true);
	}

	// Token: 0x17000B6C RID: 2924
	// (get) Token: 0x060065A1 RID: 26017 RVA: 0x001DCD3C File Offset: 0x001DAF3C
	private int MinLevelRequired
	{
		get
		{
			return GameData.Instance.GetGlobalSettingsByKeyInt("minimum_node_cross_promo", 4);
		}
	}

	// Token: 0x060065A2 RID: 26018 RVA: 0x001DCD50 File Offset: 0x001DAF50
	public bool ShowCrossPromo()
	{
		return GameData.IsValid && UserState.IsValid && UserState.Instance.LevelHasBeenCompleted(this.MinLevelRequired) && base.CanShowIcon();
	}

	// Token: 0x060065A3 RID: 26019 RVA: 0x001DCD94 File Offset: 0x001DAF94
	public override bool CanOpenPopup()
	{
		return base.CanOpenPopup() && UserState.Instance.LevelHasBeenCompleted(this.MinLevelRequired);
	}

	// Token: 0x060065A4 RID: 26020 RVA: 0x001DCDC0 File Offset: 0x001DAFC0
	public void CreateButtonCrossPromo()
	{
		if (!base.CanShowIcon())
		{
			return;
		}
		InitScreenUIController initScreenUIController = UnityEngine.Object.FindObjectOfType<InitScreenUIController>();
		if (initScreenUIController != null)
		{
			initScreenUIController.ReloadInitScreen();
		}
		NodeMapGUIController nodeMapGUIController = UnityEngine.Object.FindObjectOfType<NodeMapGUIController>();
		if (nodeMapGUIController != null && nodeMapGUIController.CrossPromoButtonContainer.GetComponentInChildren<ICrossPromoButtonController>() == null)
		{
			ICrossPromoButtonController.Create(this, nodeMapGUIController.CrossPromoButtonContainer.transform, true);
			nodeMapGUIController.ShowVideoAdsButtonButton(true);
		}
		GUIMicroChallenge guimicroChallenge = UnityEngine.Object.FindObjectOfType<GUIMicroChallenge>();
		if (guimicroChallenge != null && guimicroChallenge.CrossPromoButtonContainer.GetComponentInChildren<ICrossPromoButtonController>() == null)
		{
			ICrossPromoButtonController.Create(this, guimicroChallenge.CrossPromoButtonContainer.transform, true);
		}
	}

	// Token: 0x060065A5 RID: 26021 RVA: 0x001DCE70 File Offset: 0x001DB070
	public void OnLoginHttpRequest(HttpRequest request)
	{
		if (!request.HasParam("apps_installed"))
		{
			string value = base.InstalledApps();
			request.AddParam("apps_installed", value);
		}
		if (!request.HasParam("apps_checked"))
		{
			string value2 = base.CheckedApps();
			request.AddParam("apps_checked", value2);
		}
	}

	// Token: 0x0400573E RID: 22334
	private bool _firstTime = true;
}
