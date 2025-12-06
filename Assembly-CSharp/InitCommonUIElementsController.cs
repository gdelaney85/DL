using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A9F RID: 2719
public class InitCommonUIElementsController : MonoBehaviour
{
	// Token: 0x06005039 RID: 20537 RVA: 0x0016DF78 File Offset: 0x0016C178
	public void EnableTopBarShopButtons(bool enable)
	{
		if (enable)
		{
			this.buttonShopCoins.state = UIButtonColor.State.Normal;
			this.buttonShopGems.state = UIButtonColor.State.Normal;
			this.buttonShopLives.state = UIButtonColor.State.Normal;
		}
		else
		{
			this.buttonShopCoins.state = UIButtonColor.State.Disabled;
			this.buttonShopGems.state = UIButtonColor.State.Disabled;
			this.buttonShopLives.state = UIButtonColor.State.Disabled;
		}
	}

	// Token: 0x0600503A RID: 20538 RVA: 0x0016DFD8 File Offset: 0x0016C1D8
	public void ShowTopBar(bool show, bool BackButton = true, bool showGems = true, bool showCoins = true, bool ShowHearts = true)
	{
		this.HeartsWidget.gameObject.SetActive(!GameData.Instance.IsInfiniteLivesEnabled() && ShowHearts);
		this.topObjects.SetActive(show);
		this.GemsWidget.gameObject.SetActive(showGems);
		this.CoinsWidget.gameObject.SetActive(showCoins);
		this.backButton.SetActive(BackButton);
	}

	// Token: 0x0600503B RID: 20539 RVA: 0x0016E044 File Offset: 0x0016C244
	public void EnableDragonSettings()
	{
		if (this.dragonSettings == null)
		{
			return;
		}
		this.dragonLandLogo.mainTexture = (Resources.Load("ic-app-logo") as Texture);
		this.dragonSettings.mainTexture = (Resources.Load("ds_fire_dragon_upgrade_popup") as Texture);
		this.dragonSettings.transform.GetChild(0).GetComponent<UITexture>().mainTexture = (Resources.Load("gr-hand") as Texture);
	}

	// Token: 0x0600503C RID: 20540 RVA: 0x0016E0C4 File Offset: 0x0016C2C4
	public void DisableDragonSettings()
	{
		if (this.dragonSettings == null)
		{
			return;
		}
		if (this.dragonSettings.mainTexture != null)
		{
			Resources.UnloadAsset(this.dragonSettings.mainTexture);
			this.dragonSettings.mainTexture = null;
		}
		UITexture component = this.dragonSettings.transform.GetChild(0).GetComponent<UITexture>();
		if (component.mainTexture != null)
		{
			Resources.UnloadAsset(component.mainTexture);
			component.mainTexture = null;
		}
		if (this.dragonLandLogo.mainTexture != null)
		{
			Resources.UnloadAsset(this.dragonLandLogo.mainTexture);
			this.dragonLandLogo.mainTexture = null;
		}
	}

	// Token: 0x0600503D RID: 20541 RVA: 0x0016E184 File Offset: 0x0016C384
	public void SetElementsGivenType()
	{
		this.backButton.SetActive(NodemapScenesController.currentScreen != TYPE_UI_SCREEN.LOBBY);
		this.bottomObjects.SetActive(NodemapScenesController.currentScreen != TYPE_UI_SCREEN.SHOP && NodemapScenesController.currentScreen != TYPE_UI_SCREEN.UPGRADE_DRAGON && NodemapScenesController.currentScreen != TYPE_UI_SCREEN.GACHA_MAIN && NodemapScenesController.currentScreen != TYPE_UI_SCREEN.MULTIPLAYER && NodemapScenesController.currentScreen != TYPE_UI_SCREEN.RANKING);
		this.ShowTopBar(NodemapScenesController.currentScreen != TYPE_UI_SCREEN.RANKING, NodemapScenesController.currentScreen != TYPE_UI_SCREEN.LOBBY && NodemapScenesController.currentScreen != TYPE_UI_SCREEN.MULTIPLAYER, NodemapScenesController.currentScreen != TYPE_UI_SCREEN.MULTIPLAYER, NodemapScenesController.currentScreen != TYPE_UI_SCREEN.MULTIPLAYER, NodemapScenesController.currentScreen != TYPE_UI_SCREEN.RANKING);
		this.sideBar.SetActive(NodemapScenesController.currentScreen == TYPE_UI_SCREEN.LOBBY || NodemapScenesController.currentScreen == TYPE_UI_SCREEN.EPISODE || NodemapScenesController.currentScreen == TYPE_UI_SCREEN.LEGENDARY || NodemapScenesController.currentScreen == TYPE_UI_SCREEN.PLAY_SET);
	}

	// Token: 0x0600503E RID: 20542 RVA: 0x0016E270 File Offset: 0x0016C470
	private void Awake()
	{
		ProxyPadController.Instance.PadControlManager.EnableTouchesPad(false);
		this.ShowTopBar(true, false, true, true, true);
	}

	// Token: 0x0600503F RID: 20543 RVA: 0x0016E298 File Offset: 0x0016C498
	private void Update_UpdateGUI()
	{
		if (this.updateGui)
		{
			this.CoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Coins), false);
			this.GemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems), false);
			this.OfferBadge.SetActive(GameData.Instance.IsShopOfferActive() || GameData.Instance.IsFlashOfferActive());
			this.ShopIcon.SetActive(!GameData.Instance.IsShopOfferActive() && !GameData.Instance.IsFlashOfferActive());
			if (GameData.Instance.IsShopOfferActive() || GameData.Instance.IsFlashOfferActive())
			{
				int num = (!GameData.Instance.IsShopOfferActive()) ? GameData.Instance.OfferManager.GetRemainingTime() : GameData.Instance.ShopIAPManager.GetRemainingTime();
				this.timeOffer.SetText(PrototypeHelper.FormatTimeHourMinSec((float)num), false);
			}
		}
	}

	// Token: 0x06005040 RID: 20544 RVA: 0x0016E39C File Offset: 0x0016C59C
	public void UpdateMessageNumberInSidePanel(int number)
	{
		this.PanelBadgeObject.SetActive(number > 0);
		this.MessageCenterMessagesLabel.SetText(number.ToString(), false);
	}

	// Token: 0x06005041 RID: 20545 RVA: 0x0016E3CC File Offset: 0x0016C5CC
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
		}
		this.Update_UpdateGUI();
	}

	// Token: 0x06005042 RID: 20546 RVA: 0x0016E3E0 File Offset: 0x0016C5E0
	private bool CanPressButtonBack()
	{
		return !SharedDataDragon.Instance.HasMoveOn && TutorialManager.Instance.CanPressButton();
	}

	// Token: 0x06005043 RID: 20547 RVA: 0x0016E400 File Offset: 0x0016C600
	public void OnBack()
	{
		if (!this.CanPressButtonBack())
		{
			return;
		}
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.BACK);
		NodemapScenesController.Instance.OnBack(null);
	}

	// Token: 0x06005044 RID: 20548 RVA: 0x0016E430 File Offset: 0x0016C630
	private void OnEnable()
	{
		this.gatchaButton.GetComponent<ButtonInitController>().Reload(UserState.Instance.FreeGachaIsUnlocked);
	}

	// Token: 0x06005045 RID: 20549 RVA: 0x0016E44C File Offset: 0x0016C64C
	public void OpenShopGems()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.ShopType = SHOP_KIND.IAP_GEMS;
			NodemapScenesController.Instance.OpenShop();
		}
	}

	// Token: 0x06005046 RID: 20550 RVA: 0x0016E484 File Offset: 0x0016C684
	public void OpenShopGold()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.ShopType = SHOP_KIND.IAP_GOLD;
			NodemapScenesController.Instance.OpenShop();
		}
	}

	// Token: 0x06005047 RID: 20551 RVA: 0x0016E4BC File Offset: 0x0016C6BC
	public void OpenShopHearths()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			if (UserState.Instance.HasNoLives)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(null);
			}
			else
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ClickMoreLives();
			}
		}
	}

	// Token: 0x06005048 RID: 20552 RVA: 0x0016E510 File Offset: 0x0016C710
	public void OpenShopDragons()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SHOP_KIND shopType = SHOP_KIND.DRAGONS;
			if (GameData.Instance.IsGemsIAPOfferActive() || (GameData.Instance.IsFlashOfferActive() && GameData.Instance.OfferManager.EnterDirectlyShop))
			{
				shopType = SHOP_KIND.IAP_GEMS;
			}
			else if (GameData.Instance.IsGoldIAPOfferActive())
			{
				shopType = SHOP_KIND.IAP_GOLD;
			}
			SharedDataDragon.Instance.ShopType = shopType;
			NodemapScenesController.Instance.OpenShop();
		}
	}

	// Token: 0x06005049 RID: 20553 RVA: 0x0016E594 File Offset: 0x0016C794
	public void OpenShopCrystals(GameResourcesManager.ResourceType resource = GameResourcesManager.ResourceType.BLUE_CRYSTAL)
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.CenterShopOnCrystal(resource);
			NodemapScenesController.Instance.OpenShop();
		}
	}

	// Token: 0x0600504A RID: 20554 RVA: 0x0016E5CC File Offset: 0x0016C7CC
	public void OpenNotEnough(NodeMapPopUpController.PopupOpen popup, OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.ShopType = SHOP_KIND.NONE;
			if (popup != NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS)
			{
				if (popup == NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS)
				{
					PopUpEffectNotEnoughItems popUpEffectNotEnoughItems = (PopUpEffectNotEnoughItems)UIController.Instance.Push(POPUP_TYPE.NOT_ENOUGH, true);
					popUpEffectNotEnoughItems.Trigger = triggeredBy;
					popUpEffectNotEnoughItems.ResourcesMissing = resourcesNeeded - UserState.Instance.Gems;
				}
			}
			else
			{
				PopUpEffectNotEnoughGold popUpEffectNotEnoughGold = (PopUpEffectNotEnoughGold)UIController.Instance.Push(POPUP_TYPE.NOT_ENOUGH_GOLD, true);
				popUpEffectNotEnoughGold.Trigger = triggeredBy;
				popUpEffectNotEnoughGold.ResourcesMissing = resourcesNeeded - UserState.Instance.Coins;
			}
		}
	}

	// Token: 0x0600504B RID: 20555 RVA: 0x0016E670 File Offset: 0x0016C870
	public void OpenGachaButton()
	{
		this.OpenGachaMain("lobby");
	}

	// Token: 0x0600504C RID: 20556 RVA: 0x0016E680 File Offset: 0x0016C880
	public void OpenGachaMain(string source)
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked = true;
			NodemapScenesController.Instance.OpenGachaScene(source);
		}
	}

	// Token: 0x0600504D RID: 20557 RVA: 0x0016E6BC File Offset: 0x0016C8BC
	public void StartLoseHeartAnimation(Transform targetPos, Action callback = null)
	{
		UIController.Instance.ShowTopBlockScreen();
		MasterAudio.PlaySoundAndForget("UILifeUsed", 1f, null, 0f, null);
		base.StartCoroutine(this.LoseHeartAnimation(targetPos, callback));
	}

	// Token: 0x0600504E RID: 20558 RVA: 0x0016E700 File Offset: 0x0016C900
	private IEnumerator LoseHeartAnimation(Transform targetPos, Action callback)
	{
		if (!GameData.Instance.IsInfiniteLivesEnabled())
		{
			this.EnableTopBarShopButtons(false);
			this.PanelTopResources.transform.parent.ChangeLayerAndChildrens(DLUIController.GUILayer6);
			GameObject movingLife = this.HeartLivesTime.GetHeartsForFade();
			TweenAlpha.Begin(movingLife, this._timeToFadeHeartPlusAnimation, 1f);
			yield return new WaitForSeconds(this._timeToFadeHeartPlusAnimation);
			float _timeTowait = (this._timeToMoveHeartAnimationWhileScaling <= 0f) ? 0f : Mathf.Min(this._timeToMoveHeartAnimationWhileScaling, this._timeToMoveHeartAnimation);
			iTween.ScaleTo(movingLife, iTween.Hash(new object[]
			{
				"scale",
				Vector3.one * 3f,
				"time",
				this._timeToMoveHeartAnimation * 0.5f,
				"easetype",
				"linear",
				"looptype",
				"pingPong"
			}));
			yield return new WaitForSeconds(_timeTowait);
			float _finalTimetoMove = this._timeToMoveHeartAnimation - _timeTowait;
			Vector3 position = targetPos.position;
			position.z = movingLife.transform.position.z;
			iTween.MoveTo(movingLife, iTween.Hash(new object[]
			{
				"position",
				position,
				"time",
				_finalTimetoMove,
				"islocal",
				false,
				"easetype",
				"linear"
			}));
			yield return new WaitForSeconds(_finalTimetoMove);
			TweenAlpha.Begin(movingLife, 0.2f, 0f);
			if (this.particleToExplodeHeart != null)
			{
				GameObject particle = UnityEngine.Object.Instantiate(this.particleToExplodeHeart) as GameObject;
				particle.transform.parent = movingLife.transform;
				particle.transform.ChangeLayerAndChildrens(targetPos.gameObject.layer);
				particle.transform.localPosition = new Vector3(0f, 0f, -50f);
				particle.transform.localScale = Vector3.one;
				particle.transform.localRotation = Quaternion.identity;
				yield return new WaitForSeconds(0.25f);
			}
			this.HeartLivesTime.ReleaseHeartsForFade();
		}
		if (callback != null)
		{
			callback();
		}
		yield return null;
		ServiceLocator.Instance.LoadingManager.AllowSceneActivation();
		yield break;
	}

	// Token: 0x04004016 RID: 16406
	public GameObject topObjects;

	// Token: 0x04004017 RID: 16407
	public GameObject bottomObjects;

	// Token: 0x04004018 RID: 16408
	public GameObject backButton;

	// Token: 0x04004019 RID: 16409
	public GameObject sideBar;

	// Token: 0x0400401A RID: 16410
	public UILabel CoinsLabel;

	// Token: 0x0400401B RID: 16411
	public UILabel GemsLabel;

	// Token: 0x0400401C RID: 16412
	public CrystalButtonAnimationController crbac;

	// Token: 0x0400401D RID: 16413
	public HeartLivesTime HeartLivesTime;

	// Token: 0x0400401E RID: 16414
	public bool updateGui = true;

	// Token: 0x0400401F RID: 16415
	public DragonBookBottomSelector DragonBookSelector;

	// Token: 0x04004020 RID: 16416
	public UIPanel PanelTopResources;

	// Token: 0x04004021 RID: 16417
	public UIButton buttonShopCoins;

	// Token: 0x04004022 RID: 16418
	public UIButton buttonShopGems;

	// Token: 0x04004023 RID: 16419
	public UIButton buttonShopLives;

	// Token: 0x04004024 RID: 16420
	public UILabel MessageCenterMessagesLabel;

	// Token: 0x04004025 RID: 16421
	public UIWidget GemsWidget;

	// Token: 0x04004026 RID: 16422
	public UIWidget CoinsWidget;

	// Token: 0x04004027 RID: 16423
	public UIWidget HeartsWidget;

	// Token: 0x04004028 RID: 16424
	public UIButton gatchaButton;

	// Token: 0x04004029 RID: 16425
	public UITexture dragonSettings;

	// Token: 0x0400402A RID: 16426
	public UITexture dragonLandLogo;

	// Token: 0x0400402B RID: 16427
	public ShowSettingsController settings;

	// Token: 0x0400402C RID: 16428
	public GameObject OfferBadge;

	// Token: 0x0400402D RID: 16429
	public UILabel timeOffer;

	// Token: 0x0400402E RID: 16430
	public GameObject ShopIcon;

	// Token: 0x0400402F RID: 16431
	public GameObject PanelBadgeObject;

	// Token: 0x04004030 RID: 16432
	private float _timeToFadeHeartPlusAnimation = 0.15f;

	// Token: 0x04004031 RID: 16433
	private float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	// Token: 0x04004032 RID: 16434
	private float _timeToMoveHeartAnimation = 0.5f;

	// Token: 0x04004033 RID: 16435
	public UnityEngine.Object particleToExplodeHeart;
}
