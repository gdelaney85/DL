using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AA8 RID: 2728
public class InitScreenWorldCellController : CardAssetReferenceComponent
{
	// Token: 0x170008F6 RID: 2294
	// (get) Token: 0x060050A1 RID: 20641 RVA: 0x001718EC File Offset: 0x0016FAEC
	public string IdCampaing
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x060050A2 RID: 20642 RVA: 0x001718F4 File Offset: 0x0016FAF4
	public void InitComingSoon(GAMEMODE gameMode = GAMEMODE.NONE)
	{
		base.SetupCardTexture("card_" + gameMode, "card_coming_soon_locked", true);
		this.loadingSprite.SetActive(false);
		this.Card.color = Color.grey;
		this.title.color = this.Card.color;
		base.gameObject.GetComponent<UIButton>().onClick.Clear();
		base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
		this.unlocked.SetActive(false);
		this.locked.SetActive(false);
		this.locker.SetActive(false);
		if (this.desc != null)
		{
			this.desc.gameObject.SetActive(false);
		}
		if (this.descSaveMe != null)
		{
			this.descSaveMe.gameObject.SetActive(false);
		}
		this.comingSoonText.gameObject.SetActive(true);
		this.comingSoon.SetKey("tid_coming_soon", false);
		if (gameMode != GAMEMODE.NONE)
		{
			this.title.SetKey("tid_initScreen_title_" + gameMode, true);
		}
		this.DisableCrystal();
	}

	// Token: 0x060050A3 RID: 20643 RVA: 0x00171A2C File Offset: 0x0016FC2C
	private bool HasDragonToUnlock()
	{
		return GameData.Instance.HasDragonToUnlockInCampaign(this._campaign) && !UserState.Instance.IsDragonOwned(GameData.Instance.GetDragonToUnlockInCampaign(this._campaign).Id);
	}

	// Token: 0x060050A4 RID: 20644 RVA: 0x00171A74 File Offset: 0x0016FC74
	private void ConfigureFreeEpisodes(CampaignPhaseUserState campaignUserState)
	{
		if (campaignUserState != null)
		{
			this._campaginLocked = campaignUserState.IsLocked;
			if (!campaignUserState.StatusChanged)
			{
				this._campaginLocked = campaignUserState.IsLocked;
				if (this._campaginLocked)
				{
					this.Card.color = Color.grey;
					this.title.color = this.Card.color;
				}
				this.unlocked.SetActive(!this._campaginLocked);
				this.locked.SetActive(this._campaginLocked);
				this.locker.SetActive(this._campaginLocked);
			}
			if (this.HasDragonToUnlock())
			{
				this.locked.SetActive(false);
				this.ContainerDragonToUnlock.SetActive(true);
				this.dragonBookController.SetSkinDragon(this._skinDragon);
			}
		}
		this.SetLabels(campaignUserState);
		if (this._campaginLocked)
		{
			this.DisableCrystal();
		}
		else
		{
			this.SetBadgeCompleted(campaignUserState);
			this.SetBadgePerfect();
			this.SetCrystalLabel();
		}
		this.TintCrystal();
	}

	// Token: 0x060050A5 RID: 20645 RVA: 0x00171B7C File Offset: 0x0016FD7C
	private void ConfigurePremiumEpisode(CampaignPhaseUserState campaignUserState)
	{
		if (campaignUserState != null)
		{
			this._campaginLocked = campaignUserState.IsLocked;
			if (this.premiumLocker != null)
			{
				this.premiumLocker.SetActive(this._campaginLocked);
			}
			if (!campaignUserState.StatusChanged)
			{
				this._campaginLocked = campaignUserState.IsLocked;
				this.locked.SetActive(this._campaginLocked);
			}
			if (this.HasDragonToUnlock())
			{
				this.locked.SetActive(false);
				this.ContainerDragonToUnlock.SetActive(true);
				this.dragonBookController.SetSkinDragon(this._skinDragon);
			}
		}
		this.SetLabels(campaignUserState);
		this.TintCrystal();
	}

	// Token: 0x060050A6 RID: 20646 RVA: 0x00171C28 File Offset: 0x0016FE28
	private void ConfigureComingSoonCard()
	{
		this.title.color = this.Card.color;
		base.gameObject.GetComponent<UIButton>().onClick.Clear();
		base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
		if (this.unlocked != null)
		{
			this.unlocked.SetActive(false);
		}
		if (this.locked != null)
		{
			this.locked.SetActive(false);
		}
		if (this.locker != null)
		{
			this.locker.SetActive(false);
		}
		if (this.premiumLocker != null)
		{
			this.premiumLocker.gameObject.SetActive(false);
		}
		if (this.title != null)
		{
			this.title.gameObject.SetActive(false);
		}
		if (this.desc != null)
		{
			this.desc.gameObject.SetActive(false);
		}
		if (this.descSaveMe != null)
		{
			this.descSaveMe.gameObject.SetActive(false);
		}
		if (this.comingSoonText != null)
		{
			this.comingSoonText.gameObject.SetActive(true);
		}
		if (this.comingSoon != null)
		{
			this.comingSoon.SetKey("tid_coming_soon", false);
		}
		this.SetLabels(null);
		this.DisableCrystal();
	}

	// Token: 0x060050A7 RID: 20647 RVA: 0x00171DA8 File Offset: 0x0016FFA8
	public void Init(GAMEMODE gameMode, string campaignId, CampaignPhaseUserState campaignUserState, InitScreenUIController.SwapCard swapCard, GameObject cardPrefab)
	{
		this.GameMode = gameMode;
		this._id = campaignId;
		this._cardPrefab = cardPrefab;
		this._swapCard = swapCard;
		this._campaignUserState = campaignUserState;
		this._campaign = this.GetCampaignData(campaignId);
		if (this.HasDragonToUnlock())
		{
			this._skinDragon = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(GameData.Instance.GetDragonToUnlockInCampaign(this._campaign).Id, 0);
		}
		string text = this._campaign.CardName;
		string defaultCardName = "card_little_coming_soon";
		if (NodeMapHelper.IsPremiumEpisodeLock(campaignId, campaignUserState) && this._campaign.IsAvailable)
		{
			text = NodeMapHelper.SetupPremiumEpisodeCardName(text);
			defaultCardName = "card_coming_soon_locked";
		}
		else if (!this._campaign.IsAvailable)
		{
			defaultCardName = "card_coming_soon_locked";
		}
		base.SetupCardTexture(text, defaultCardName, true);
		if (this._campaign.IsAvailable)
		{
			if (NodeMapHelper.IsPremiumEpisodeLock(campaignId, campaignUserState))
			{
				this.ConfigurePremiumEpisode(campaignUserState);
			}
			else
			{
				this.ConfigureFreeEpisodes(campaignUserState);
			}
		}
		else
		{
			this.ConfigureComingSoonCard();
		}
		this.TintCrystal();
	}

	// Token: 0x060050A8 RID: 20648 RVA: 0x00171EB8 File Offset: 0x001700B8
	private void TintCrystal()
	{
		if (this.ColorTintCrystal != null)
		{
			this.ColorTintCrystal.TintCrystal(this._campaign.Id);
		}
	}

	// Token: 0x060050A9 RID: 20649 RVA: 0x00171EE4 File Offset: 0x001700E4
	private void SetBadgeCompleted(CampaignPhaseUserState campaignUserState)
	{
		this.BadgeCompletedLevel.gameObject.SetActive(campaignUserState.IsComplete);
	}

	// Token: 0x060050AA RID: 20650 RVA: 0x00171EFC File Offset: 0x001700FC
	private void SetBadgePerfect()
	{
		Dictionary<GameResourcesManager.ResourceType, int> allSpawnResourcesByEpisode = GameData.Instance.GetAllSpawnResourcesByEpisode(this.GameMode, this._campaign.Id);
		int num = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode(this.GameMode, this._campaign.Id);
		int num2 = allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		this.BadgePerfect.gameObject.SetActive(num2 >= num);
	}

	// Token: 0x060050AB RID: 20651 RVA: 0x00171F6C File Offset: 0x0017016C
	private IEnumerator UnlockGameModeAnimation()
	{
		yield return new WaitForSeconds(0.5f);
		float time = 1f;
		base.StartCoroutine(this.ChangeColorFromTo(this.Card, time, Color.grey, Color.white));
		base.StartCoroutine(this.ChangeColorFromTo(this.title, time, Color.grey, Color.white));
		if (this.locker != null)
		{
			base.StartCoroutine(this.ChangeColorFromTo(this.locker.GetComponent<UIWidget>(), time, Color.white, Color.clear));
		}
		yield return new WaitForSeconds(0.5f);
		if (this.WhiteFlare != null)
		{
			this.WhiteFlare.Show(0.16f);
			yield return new WaitForSeconds(0.16f);
		}
		GameObject particle = UnityEngine.Object.Instantiate(Resources.Load("GUI/Particle Item_take_GUI")) as GameObject;
		particle.transform.parent = base.transform;
		particle.transform.ChangeLayerAndChildrens(base.gameObject.layer);
		particle.transform.localPosition = Vector3.zero;
		particle.transform.localScale = Vector3.one;
		particle.transform.localRotation = Quaternion.identity;
		yield return new WaitForSeconds(0.25f);
		if (this.unlocked != null)
		{
			this.unlocked.SetActive(true);
		}
		if (this.locker != null)
		{
			this.locker.SetActive(false);
		}
		yield break;
	}

	// Token: 0x060050AC RID: 20652 RVA: 0x00171F88 File Offset: 0x00170188
	public IEnumerator ChangeColorFromTo(UIWidget uiWidget, float fadeTime, Color colorFrom, Color colorTo)
	{
		float fTimer = 0f;
		fTimer += Time.deltaTime;
		while (fTimer < fadeTime)
		{
			fTimer += Time.deltaTime;
			uiWidget.color = Color.Lerp(colorFrom, colorTo, fTimer / fadeTime);
			yield return null;
		}
		yield break;
	}

	// Token: 0x060050AD RID: 20653 RVA: 0x00171FD8 File Offset: 0x001701D8
	private CampaignPhaseData GetCampaignData(string id)
	{
		GAMEMODE gameMode = this.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			return null;
		}
		return GameData.Instance.GetEpisode(id);
	}

	// Token: 0x060050AE RID: 20654 RVA: 0x00172008 File Offset: 0x00170208
	public void SetUnlock(CampaignPhaseUserState campaignUserState)
	{
		if (campaignUserState != null && this._campaign.IsAvailable)
		{
			this._campaginLocked = campaignUserState.IsLocked;
			if (campaignUserState.StatusChanged)
			{
				this.Card.color = new Color(0.5f, 0.5f, 0.5f);
				this.title.color = this.Card.color;
				if (this.unlocked != null)
				{
					this.unlocked.SetActive(false);
				}
				if (this.locked != null)
				{
					this.locked.SetActive(false);
				}
				if (this.locker != null)
				{
					this.locker.SetActive(true);
				}
				base.StartCoroutine(this.UnlockGameModeAnimation());
			}
		}
	}

	// Token: 0x060050AF RID: 20655 RVA: 0x001720DC File Offset: 0x001702DC
	private bool CheckFirstLevel()
	{
		int num = GameData.Instance.GetGlobalByKey("first_level_tutorial", "0").Value.ToInt(0);
		bool flag = UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value) == num;
		if (flag && TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			GameData.Instance.GameMode = GAMEMODE.EPISODE;
			GameData.Instance.SelectLevelContainerForCurrentGameMode(GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
			string sceneName = GameData.Instance.GetLevelById(num).SceneName;
			NodemapScenesController.Instance.ShowLoading(true);
			base.StartCoroutine(this.OnLoadLevelAsync(sceneName));
			return true;
		}
		return false;
	}

	// Token: 0x060050B0 RID: 20656 RVA: 0x001721A4 File Offset: 0x001703A4
	private IEnumerator OnLoadLevelAsync(string levelName)
	{
		yield return null;
		ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(levelName, true);
		yield break;
	}

	// Token: 0x060050B1 RID: 20657 RVA: 0x001721C8 File Offset: 0x001703C8
	public void setInitGameModeTutorial(GAMEMODE aType, string campaignId)
	{
		this._id = campaignId;
		this.GameMode = aType;
	}

	// Token: 0x060050B2 RID: 20658 RVA: 0x001721D8 File Offset: 0x001703D8
	public void Action()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		if (this.CheckFirstLevel())
		{
			return;
		}
		GAMEMODE gameMode = this.GameMode;
		if (gameMode != GAMEMODE.EPISODE)
		{
			if (this.GameMode != GAMEMODE.NONE)
			{
				NodemapScenesController.Instance.OpenMode(this.GameMode, null);
			}
		}
		else
		{
			SharedDataDragon.Instance.GoToCampaignData = true;
			NodemapScenesController.Instance.EnterNodemap(this._id);
		}
	}

	// Token: 0x060050B3 RID: 20659 RVA: 0x00172254 File Offset: 0x00170454
	public void OpenUnlockPremiumPopup()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		PopUpUnlockEpisode popUpUnlockEpisode = UIController.Instance.Push(POPUP_TYPE.PREMIUM_EPISODES, true) as PopUpUnlockEpisode;
		popUpUnlockEpisode.SetParameters(this._campaign, this._campaignUserState, new Action(this.BuyPremiumCard));
	}

	// Token: 0x060050B4 RID: 20660 RVA: 0x001722A0 File Offset: 0x001704A0
	private void BuyPremiumCard()
	{
		int gems = 0;
		int gold = 0;
		ResourceData[] costPremiumEpisodes = this._campaign.CostPremiumEpisodes;
		if (costPremiumEpisodes != null && costPremiumEpisodes.Length > 0)
		{
			for (int i = 0; i < costPremiumEpisodes.Length; i++)
			{
				if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					gold = costPremiumEpisodes[i].Value;
				}
				else if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					gems = costPremiumEpisodes[i].Value;
				}
			}
		}
		UserState.Instance.CampaignBought(gems, gold, this._campaign.Id, "PremiumEpisodes");
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._cardPrefab);
		gameObject.name = base.gameObject.name;
		gameObject.GetComponent<InitScreenWorldCellController>().Init(this.GameMode, this._campaign.Id, this._campaignUserState, null, null);
		if (this._swapCard != null)
		{
			this._swapCard(gameObject.transform, base.transform);
		}
	}

	// Token: 0x060050B5 RID: 20661 RVA: 0x00172398 File Offset: 0x00170598
	private void SetLabels(CampaignPhaseUserState campaignPhaseUserState)
	{
		if (this._campaign != null)
		{
			this.title.SetKey(this._campaign.Name, true);
			if (this.descSaveMe != null)
			{
				this.descSaveMe.gameObject.SetActive(this._campaginLocked);
			}
			if (!this._campaginLocked)
			{
				return;
			}
			GAMEMODE gameMode = this.GameMode;
			if (gameMode == GAMEMODE.EPISODE)
			{
				if (this.HasDragonToUnlock())
				{
					this.locked.SetActive(false);
					this.ContainerDragonToUnlock.SetActive(true);
					this.SetCompleteLabel(this.descSaveMe, campaignPhaseUserState);
					this.dragonBookController.SetSkinDragon(this._skinDragon);
				}
				else
				{
					this.SetCompleteLabel(this.desc, campaignPhaseUserState);
				}
			}
		}
	}

	// Token: 0x060050B6 RID: 20662 RVA: 0x0017246C File Offset: 0x0017066C
	private void SetCompleteLabel(UILabel label, CampaignPhaseUserState campaignPhaseUserState)
	{
		CampaignPhaseData previousCampaing = GameData.Instance.GetPreviousCampaing(this.GameMode, this._campaign.Id);
		if (previousCampaing != null)
		{
			if (campaignPhaseUserState != null && NodeMapHelper.IsPremiumEpisodeLock(this._campaign.Id, campaignPhaseUserState))
			{
				label.SetKey("tid_lobby_pass_premium_episode", false, new string[]
				{
					previousCampaing.Name
				});
			}
			else
			{
				label.SetKey("tid_lobby_pass_episode", false, new string[]
				{
					previousCampaing.Name
				});
			}
		}
	}

	// Token: 0x060050B7 RID: 20663 RVA: 0x001724F4 File Offset: 0x001706F4
	private void SetCrystalLabel()
	{
		Dictionary<GameResourcesManager.ResourceType, int> allSpawnResourcesByEpisode = GameData.Instance.GetAllSpawnResourcesByEpisode(this.GameMode, this._campaign.Id);
		int num = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode(this.GameMode, this._campaign.Id);
		int num2 = Mathf.Min(allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL], num);
		this.CrystalLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
		{
			num2.ToString(),
			num.ToString()
		});
		if (num2 == num)
		{
			this.collected.SetKey("tid_episode_card_perfect", false);
		}
		else
		{
			this.collected.SetKey("Find", false);
		}
		this.TintCrystal();
	}

	// Token: 0x060050B8 RID: 20664 RVA: 0x001725B0 File Offset: 0x001707B0
	private void DisableCrystal()
	{
		if (this.Crystal != null)
		{
			this.Crystal.SetActive(false);
		}
	}

	// Token: 0x040040C7 RID: 16583
	public GAMEMODE GameMode;

	// Token: 0x040040C8 RID: 16584
	public UILabel title;

	// Token: 0x040040C9 RID: 16585
	public UILabel desc;

	// Token: 0x040040CA RID: 16586
	public UILabel descSaveMe;

	// Token: 0x040040CB RID: 16587
	public UILabel collected;

	// Token: 0x040040CC RID: 16588
	public UITexture comingSoonText;

	// Token: 0x040040CD RID: 16589
	public UILabel comingSoon;

	// Token: 0x040040CE RID: 16590
	public GameObject unlocked;

	// Token: 0x040040CF RID: 16591
	public GameObject locked;

	// Token: 0x040040D0 RID: 16592
	public GameObject locker;

	// Token: 0x040040D1 RID: 16593
	public UIFlare WhiteFlare;

	// Token: 0x040040D2 RID: 16594
	public GameObject Crystal;

	// Token: 0x040040D3 RID: 16595
	public UILabel CrystalLabel;

	// Token: 0x040040D4 RID: 16596
	public GameObject ContainerDragonToUnlock;

	// Token: 0x040040D5 RID: 16597
	public ContainerDragonBookSkin dragonBookController;

	// Token: 0x040040D6 RID: 16598
	public UISprite BadgeCompletedLevel;

	// Token: 0x040040D7 RID: 16599
	public UIWidget BadgePerfect;

	// Token: 0x040040D8 RID: 16600
	public GameObject premiumLocker;

	// Token: 0x040040D9 RID: 16601
	public ColorTintCrystalSprite ColorTintCrystal;

	// Token: 0x040040DA RID: 16602
	private string _id;

	// Token: 0x040040DB RID: 16603
	private CampaignPhaseData _campaign;

	// Token: 0x040040DC RID: 16604
	private CampaignPhaseUserState _campaignUserState;

	// Token: 0x040040DD RID: 16605
	private bool _campaginLocked;

	// Token: 0x040040DE RID: 16606
	private InitScreenUIController.SwapCard _swapCard;

	// Token: 0x040040DF RID: 16607
	private GameObject _cardPrefab;

	// Token: 0x040040E0 RID: 16608
	private SkinsDragon _skinDragon;
}
