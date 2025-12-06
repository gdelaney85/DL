using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D22 RID: 3362
public class PopUpUnlockEpisode : ViewController
{
	// Token: 0x060063CA RID: 25546 RVA: 0x001D3DD0 File Offset: 0x001D1FD0
	public static PopUpUnlockEpisode Create()
	{
		GameObject original = Resources.Load("Popups/PopupUnlockEpisode") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpUnlockEpisode component = gameObject.GetComponent<PopUpUnlockEpisode>();
		component.Init();
		return component;
	}

	// Token: 0x060063CB RID: 25547 RVA: 0x001D3E04 File Offset: 0x001D2004
	public void SetParameters(CampaignPhaseData campaign, CampaignPhaseUserState campaignUserState, Action callbackUnlock)
	{
		this._campaignPhase = campaign;
		this._campaignUserState = campaignUserState;
		this._callbackUnlock = callbackUnlock;
	}

	// Token: 0x060063CC RID: 25548 RVA: 0x001D3E1C File Offset: 0x001D201C
	private void Start()
	{
		this.title.SetKey("tid_unlock_popup_premium_episode", false, new string[]
		{
			this._campaignPhase.Name
		});
		this.titleCard.SetKey(this._campaignPhase.Name, true);
		this.titleEnvelop.SetKey(this._campaignPhase.Name, true);
		string[] infoPremiumEpisodes = this._campaignPhase.InfoPremiumEpisodes;
		for (int i = 0; i < infoPremiumEpisodes.Length; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.gridInfo.gameObject, this.RowInfo.gameObject);
			gameObject.SetActive(true);
			gameObject.GetComponentInChildren<UILabel>().SetKey(infoPremiumEpisodes[i], false);
		}
		float num = 3f / (float)infoPremiumEpisodes.Length;
		if (num < 1f)
		{
			int num2 = (int)(num * this.gridInfo.cellHeight);
			this.gridInfo.cellHeight = (float)num2;
		}
		this.gridInfo.Reposition();
		ResourceData[] costPremiumEpisodes = this._campaignPhase.CostPremiumEpisodes;
		this.CalculateNeededResources();
		int num3 = 0;
		int num4 = 0;
		if (costPremiumEpisodes != null && costPremiumEpisodes.Length > 0)
		{
			for (int j = 0; j < costPremiumEpisodes.Length; j++)
			{
				if (costPremiumEpisodes[j].TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					this.coinLabel.SetText(PrototypeHelper.FormatValueWithPoints(costPremiumEpisodes[j].Value), false);
					num3 = costPremiumEpisodes[j].Value;
					if (costPremiumEpisodes.Length < 2)
					{
						this.widgetGems.gameObject.SetActive(false);
						this.widgetCoin.transform.localPosition = Vector3.zero;
					}
				}
				else if (costPremiumEpisodes[j].TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					this.gemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(costPremiumEpisodes[j].Value), false);
					num4 = costPremiumEpisodes[j].Value;
					if (costPremiumEpisodes.Length < 2)
					{
						this.widgetCoin.gameObject.SetActive(false);
						this.widgetGems.transform.localPosition = Vector3.zero;
					}
				}
			}
		}
		else
		{
			this.widgetCoin.gameObject.SetActive(false);
			this.widgetGems.gameObject.SetActive(false);
		}
		this.cardLock.InitCards(this._campaignUserState, this._campaignPhase.Id, true);
		this.cardUnlocked.InitCards(this._campaignUserState, this._campaignPhase.Id, false);
		DragonData dragonToUnlockInCampaign = GameData.Instance.GetDragonToUnlockInCampaign(this._campaignPhase);
		if (GameData.Instance.HasDragonToUnlockInCampaign(this._campaignPhase) && !UserState.Instance.IsDragonOwned(dragonToUnlockInCampaign.Id))
		{
			this.labelSaveMe.gameObject.SetActive(true);
			this.cardLock.Card.transform.localScale = this.cardLock.Card.transform.localScale * 0.8f;
			this.cardLock.Card.bottomAnchor.Set(this.cardLock.Card.bottomAnchor.target, this.cardLock.Card.bottomAnchor.relative, 86f);
			this.cardLock.Card.leftAnchor.Set(this.cardLock.Card.leftAnchor.target, this.cardLock.Card.leftAnchor.relative, -37f);
			this.cardLock.Card.rightAnchor.Set(this.cardLock.Card.rightAnchor.target, this.cardLock.Card.rightAnchor.relative, -55f);
			this.cardUnlocked.Card.transform.localScale = this.cardUnlocked.Card.transform.localScale * 0.8f;
			this.cardUnlocked.Card.bottomAnchor.Set(this.cardUnlocked.Card.bottomAnchor.target, this.cardUnlocked.Card.bottomAnchor.relative, 131f);
			this.unlockedDragonShadow.gameObject.SetActive(true);
			this.dragonLoader.ReloadDragon(dragonToUnlockInCampaign.Id, 0, "GUILevel4", 85f, 145f, false);
		}
		else
		{
			this.labelSaveMe.gameObject.SetActive(false);
		}
		if (NodeMapHelper.IsPremiumEpisodeReadyToBuy(this._campaignPhase.Id, this._campaignUserState))
		{
			this.ReadyToBuy();
		}
		else
		{
			this.LockEpisode();
		}
		EventTrackerHelper.OpenPopupBuyEpisode(this._campaignPhase.Id, NodeMapHelper.IsPremiumEpisodeReadyForTheUser(this._campaignPhase.Id, this._campaignUserState), num3, num4, num3 > 0 && num4 > 0);
	}

	// Token: 0x060063CD RID: 25549 RVA: 0x001D42FC File Offset: 0x001D24FC
	private void ReadyToBuy()
	{
		this.widgetUnlockEpisode.gameObject.SetActive(false);
	}

	// Token: 0x060063CE RID: 25550 RVA: 0x001D4310 File Offset: 0x001D2510
	private void LockEpisode()
	{
		string name = GameData.Instance.GetPreviousCampaing(GAMEMODE.EPISODE, this._campaignPhase.Id).Name;
		this.labelUnlockEpisode.SetKey("tid_lobby_pass_premium_episode", false, new string[]
		{
			name
		});
		this.buttonUnlockEpisode.enabled = false;
		this.buttonUnlockEpisode.GetComponent<Collider>().enabled = false;
		this.buttonUnlockEpisode.GetComponent<UIWidget>().alpha = 0.6f;
		UILabel uilabel = this.coinLabel;
		bool flag = false;
		this.unlockLabelButton.applyGradient = flag;
		flag = flag;
		this.gemsLabel.applyGradient = flag;
		uilabel.applyGradient = flag;
		UIWidget uiwidget = this.coinLabel;
		Color color = new Color(0.4754f, 0.4754f, 0.4754f);
		this.unlockLabelButton.color = color;
		color = color;
		this.gemsLabel.color = color;
		uiwidget.color = color;
		UILabel uilabel2 = this.coinLabel;
		color = Color.white;
		this.unlockLabelButton.effectColor = color;
		color = color;
		this.gemsLabel.effectColor = color;
		uilabel2.effectColor = color;
		this.background.spriteName = "fr-potionsGray";
	}

	// Token: 0x060063CF RID: 25551 RVA: 0x001D4428 File Offset: 0x001D2628
	private void CalculateNeededResources()
	{
		this.needGems = false;
		this.needGold = false;
		ResourceData[] costPremiumEpisodes = this._campaignPhase.CostPremiumEpisodes;
		if (costPremiumEpisodes != null && costPremiumEpisodes.Length > 0)
		{
			for (int i = 0; i < costPremiumEpisodes.Length; i++)
			{
				if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					this.needGold = true;
					this.costGold = costPremiumEpisodes[i].Value;
				}
				else if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					this.needGems = true;
					this.costGems = costPremiumEpisodes[i].Value;
				}
			}
		}
	}

	// Token: 0x060063D0 RID: 25552 RVA: 0x001D44BC File Offset: 0x001D26BC
	public void Unlock()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		if (this.needGems && UserState.Instance.Gems < this.costGems && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EPISODE_BUY))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
			PopupFlashOffer.Instance.GemsMissing = this.costGems - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EPISODE_BUY;
		}
		else if (this.needGems && UserState.Instance.Gems < this.costGems)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.EPISODE_BUY, this.costGems);
		}
		else if (this.needGold && UserState.Instance.Coins < this.costGold)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.EPISODE_BUY, this.costGold);
		}
		else
		{
			this.EpisodeBought();
		}
	}

	// Token: 0x060063D1 RID: 25553 RVA: 0x001D45C4 File Offset: 0x001D27C4
	public void EpisodeBought()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		MasterAudio.PlaySoundAndForget("UIUnlockBoss", 1f, null, 0f, null);
		if (this._callbackUnlock != null)
		{
			this._callbackUnlock();
		}
		base.OnClose();
	}

	// Token: 0x060063D2 RID: 25554 RVA: 0x001D4628 File Offset: 0x001D2828
	public override void OnClose()
	{
		base.OnClose();
		if (this.needGems && UserState.Instance.Gems < this.costGems)
		{
			if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EPISODE_BUY_CLOSE))
			{
				UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
				PopupFlashOffer.Instance.GemsMissing = this.costGems - UserState.Instance.Gems;
				PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EPISODE_BUY_CLOSE;
			}
			else if (SharedDataDragon.Instance.CanRecommendFacebookConnect())
			{
				UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
			}
		}
	}

	// Token: 0x04005556 RID: 21846
	private const float kDefaultRowsInfo = 3f;

	// Token: 0x04005557 RID: 21847
	private const float kColorGray = 0.4754f;

	// Token: 0x04005558 RID: 21848
	private const float kScaleDragon = 85f;

	// Token: 0x04005559 RID: 21849
	private const float kScaleCards = 0.8f;

	// Token: 0x0400555A RID: 21850
	private const float kDragonRotation = 145f;

	// Token: 0x0400555B RID: 21851
	private const int kCardLockBottomAnchorWithDragon = 86;

	// Token: 0x0400555C RID: 21852
	private const int kCardLockLeftAnchorWithDragon = -37;

	// Token: 0x0400555D RID: 21853
	private const int kCardLockRightAnchorWithDragon = -55;

	// Token: 0x0400555E RID: 21854
	private const int kCardUnlockedBottomAnchorWithDragon = 131;

	// Token: 0x0400555F RID: 21855
	public UILabel title;

	// Token: 0x04005560 RID: 21856
	public UILabel titleCard;

	// Token: 0x04005561 RID: 21857
	public UILabel titleEnvelop;

	// Token: 0x04005562 RID: 21858
	public UILabel labelSaveMe;

	// Token: 0x04005563 RID: 21859
	public UILabel coinLabel;

	// Token: 0x04005564 RID: 21860
	public UILabel gemsLabel;

	// Token: 0x04005565 RID: 21861
	public UILabel unlockLabelButton;

	// Token: 0x04005566 RID: 21862
	public UIWidget widgetCoin;

	// Token: 0x04005567 RID: 21863
	public UIWidget widgetGems;

	// Token: 0x04005568 RID: 21864
	public UIGrid gridUnlock;

	// Token: 0x04005569 RID: 21865
	public UIGrid gridInfo;

	// Token: 0x0400556A RID: 21866
	public GameObject CenterContainer;

	// Token: 0x0400556B RID: 21867
	public UIWidget RowInfo;

	// Token: 0x0400556C RID: 21868
	public UIWidget widgetUnlockEpisode;

	// Token: 0x0400556D RID: 21869
	public UILabel labelUnlockEpisode;

	// Token: 0x0400556E RID: 21870
	public UISprite background;

	// Token: 0x0400556F RID: 21871
	public UIFlare Flare;

	// Token: 0x04005570 RID: 21872
	public ContainerCardsPopupPremium cardLock;

	// Token: 0x04005571 RID: 21873
	public ContainerCardsPopupPremium cardUnlocked;

	// Token: 0x04005572 RID: 21874
	public UIButton buttonUnlockEpisode;

	// Token: 0x04005573 RID: 21875
	public Transform unlockedDragonPos;

	// Token: 0x04005574 RID: 21876
	public UISprite unlockedDragonShadow;

	// Token: 0x04005575 RID: 21877
	public UITexture loadingObject;

	// Token: 0x04005576 RID: 21878
	public UI3DDragonLoader dragonLoader;

	// Token: 0x04005577 RID: 21879
	private Action _callbackUnlock;

	// Token: 0x04005578 RID: 21880
	private CampaignPhaseData _campaignPhase;

	// Token: 0x04005579 RID: 21881
	private CampaignPhaseUserState _campaignUserState;

	// Token: 0x0400557A RID: 21882
	private bool needGold;

	// Token: 0x0400557B RID: 21883
	private bool needGems;

	// Token: 0x0400557C RID: 21884
	private int costGems;

	// Token: 0x0400557D RID: 21885
	private int costGold;
}
