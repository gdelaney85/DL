using System;
using UnityEngine;

// Token: 0x02000D30 RID: 3376
public class PopupRevive : ViewController
{
	// Token: 0x0600642A RID: 25642 RVA: 0x001D70B8 File Offset: 0x001D52B8
	public static PopupRevive Create()
	{
		GameObject original = Resources.Load("Popups/PopUpRevive") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupRevive component = gameObject.GetComponent<PopupRevive>();
		component.Init();
		return component;
	}

	// Token: 0x0600642B RID: 25643 RVA: 0x001D70EC File Offset: 0x001D52EC
	public override bool CanBeClosed()
	{
		return false;
	}

	// Token: 0x0600642C RID: 25644 RVA: 0x001D70F0 File Offset: 0x001D52F0
	public override void Init()
	{
		base.Init();
		bool flag = GameData.Instance.GetViralityGlobalByKey("enable_share_reward_fasttrack", "false").AsBool && UserState.Instance.MicroSeriesReviveShareAvailable && GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES;
		this.shareElements.SetActive(flag);
		if (flag)
		{
			this.backSprite.height = this.heightWithShare;
		}
	}

	// Token: 0x0600642D RID: 25645 RVA: 0x001D7168 File Offset: 0x001D5368
	private void SetGemsInLevel(int gems)
	{
		if (IGameController.IGCInstance.IsMicroLevel())
		{
			SharedDataDragon.Instance.GemsUsedInReviveFastTrack = gems;
		}
		else
		{
			IGameController.IGCInstance.ReviveGems = gems;
		}
	}

	// Token: 0x0600642E RID: 25646 RVA: 0x001D71A0 File Offset: 0x001D53A0
	private int GetGemsInLevel()
	{
		if (IGameController.IGCInstance.IsMicroLevel())
		{
			return SharedDataDragon.Instance.GemsUsedInReviveFastTrack;
		}
		return IGameController.IGCInstance.ReviveGems;
	}

	// Token: 0x0600642F RID: 25647 RVA: 0x001D71D4 File Offset: 0x001D53D4
	private void OnEnable()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = false;
		IGameController.IGCInstance.JoystickControllerRef.DeactivateCurrentJoystick(true);
		if (GameData.Instance.GetGlobalSettingsByKeyBool("show_close_button_revive_popup", false))
		{
			this.containerClose.gameObject.SetActive(true);
		}
		UIController.Instance.RegisterBackButtonToUIController();
		UIController.Instance.ShowBlockScreen(false);
		int gemsRevive = (int)GameData.Instance.GetGlobalSettingsByKey("revive_in_gems", (float)this._gemsRevive);
		if (this.GetGemsInLevel() == 0)
		{
			this._gemsRevive = gemsRevive;
			this.SetGemsInLevel(this._gemsRevive);
		}
		else
		{
			this._gemsRevive = this.GetGemsInLevel();
		}
		this._maxTimeToRevive = GameData.Instance.GetGlobalSettingsByKey("max_time_revive", this._maxTimeToRevive);
		this.labelGems.SetText(PrototypeHelper.FormatValueWithPoints(this._gemsRevive), false);
		this.labelGemsUserState.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems), false);
		this._timeToRevive = 0f;
	}

	// Token: 0x06006430 RID: 25648 RVA: 0x001D72D8 File Offset: 0x001D54D8
	private void Start()
	{
		if (!InAppPurchaseHelper.IAPLoaded() && this._gemsRevive > UserState.Instance.Gems)
		{
			this.EndCounter();
			return;
		}
	}

	// Token: 0x06006431 RID: 25649 RVA: 0x001D730C File Offset: 0x001D550C
	public void SetCallbacks(Action callbackActionTimer, Action callbackPressContinue)
	{
		this._callbackEnd = callbackActionTimer;
		this._callbackActionContinue = callbackPressContinue;
	}

	// Token: 0x06006432 RID: 25650 RVA: 0x001D731C File Offset: 0x001D551C
	public void Pause(bool enable)
	{
		this._paused = enable;
	}

	// Token: 0x06006433 RID: 25651 RVA: 0x001D7328 File Offset: 0x001D5528
	private void Update()
	{
		if (this._end || this._paused)
		{
			return;
		}
		this._timeToRevive += Time.deltaTime;
		this.radialSprite.fillAmount = 1f - this._timeToRevive / this._maxTimeToRevive;
		if (this._timeToRevive >= this._maxTimeToRevive)
		{
			this._end = true;
			this.EndCounter();
		}
	}

	// Token: 0x06006434 RID: 25652 RVA: 0x001D739C File Offset: 0x001D559C
	public void ShareRevive()
	{
		this._paused = true;
		int num = UserState.Instance.MicroSeriesMaxCoinsPerSession + UserState.Instance.GetCurrentMicroSerie().CoinsCollected + GameController.instance.GetCoins();
		int num2 = UserState.Instance.MicroSeriesMaxCoins;
		bool flag = num > num2;
		if (flag)
		{
			num2 = num;
		}
		GUIMicroChallenge.Instance.ShareScreenShot(new Action(this.OnShareReviveFinished), new Action(this.OnShareFailReviveFinished), num, num2, flag);
	}

	// Token: 0x06006435 RID: 25653 RVA: 0x001D7414 File Offset: 0x001D5614
	private void OnShareFailReviveFinished()
	{
		this._paused = false;
	}

	// Token: 0x06006436 RID: 25654 RVA: 0x001D7420 File Offset: 0x001D5620
	private void OnShareReviveFinished()
	{
		this._paused = false;
		this._end = true;
		UserState.Instance.MicroSeriesReviveShareAvailable = false;
		UserState.Instance.SaveState(true);
		this.OnContinue(false);
	}

	// Token: 0x06006437 RID: 25655 RVA: 0x001D7458 File Offset: 0x001D5658
	private void EndCounter()
	{
		if (this._callbackEnd != null)
		{
			this._callbackEnd();
		}
		this.OnClose();
	}

	// Token: 0x06006438 RID: 25656 RVA: 0x001D747C File Offset: 0x001D567C
	private void OnContinue(bool removeGems)
	{
		IGameController.IGCInstance.JoystickControllerRef.ActivateCurrentJoystick(true);
		int checkpoint = 0;
		FunnelController funnelController = UnityEngine.Object.FindObjectOfType<FunnelController>();
		if (funnelController)
		{
			checkpoint = funnelController.FunnelCheckpointRaw;
		}
		if (removeGems)
		{
			UserState.Instance.Revive(checkpoint, this._gemsRevive);
			int num = (int)GameData.Instance.GetGlobalSettingsByKey("multiply_revive_gems", (float)this._gemsRevive);
			this.SetGemsInLevel(this.GetGemsInLevel() * num);
		}
		if (this._callbackActionContinue != null)
		{
			this._callbackActionContinue();
		}
		else if (this._callbackEnd != null)
		{
			this._callbackEnd();
		}
		if (GUIMain.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(GUIMain.Instance.Pause), true);
		}
		this.OnClose();
	}

	// Token: 0x06006439 RID: 25657 RVA: 0x001D7558 File Offset: 0x001D5758
	public void OnPressContinue()
	{
		if (this._gemsRevive <= UserState.Instance.Gems)
		{
			this._end = true;
			this.OnContinue(true);
		}
		else if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.REVIVE))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
			PopupFlashOffer.Instance.GemsMissing = this._gemsRevive - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.REVIVE;
		}
		else if (InAppPurchaseHelper.IAPLoaded())
		{
			UIController.Instance.Push(POPUP_TYPE.INGAME_SHOP, true);
		}
	}

	// Token: 0x0600643A RID: 25658 RVA: 0x001D75F4 File Offset: 0x001D57F4
	public override void OnClose()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = true;
		if (!this._end && this._callbackEnd != null)
		{
			this._callbackEnd();
		}
		base.OnClose();
	}

	// Token: 0x040055E8 RID: 21992
	private float _maxTimeToRevive = 5f;

	// Token: 0x040055E9 RID: 21993
	private float _timeToRevive;

	// Token: 0x040055EA RID: 21994
	private bool _end;

	// Token: 0x040055EB RID: 21995
	private bool _paused;

	// Token: 0x040055EC RID: 21996
	private Action _callbackEnd;

	// Token: 0x040055ED RID: 21997
	private Action _callbackActionContinue;

	// Token: 0x040055EE RID: 21998
	private int _gemsRevive = 5;

	// Token: 0x040055EF RID: 21999
	private int heightWithShare = 318;

	// Token: 0x040055F0 RID: 22000
	public UILabel labelGemsUserState;

	// Token: 0x040055F1 RID: 22001
	public UILabel labelGems;

	// Token: 0x040055F2 RID: 22002
	public UITexture radialSprite;

	// Token: 0x040055F3 RID: 22003
	public UIWidget containerClose;

	// Token: 0x040055F4 RID: 22004
	public UIWidget backSprite;

	// Token: 0x040055F5 RID: 22005
	public GameObject shareElements;
}
