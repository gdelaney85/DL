using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D1C RID: 3356
public class PopUpEffectPlay : ViewController
{
	// Token: 0x0600637F RID: 25471 RVA: 0x001D1A40 File Offset: 0x001CFC40
	public static PopUpEffectPlay Create()
	{
		GameObject original = Resources.Load("Popups/PopupPlay") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectPlay component = gameObject.GetComponent<PopUpEffectPlay>();
		component.Init();
		return component;
	}

	// Token: 0x06006380 RID: 25472 RVA: 0x001D1A74 File Offset: 0x001CFC74
	public override bool CanBeClosed()
	{
		return this.buttonClose.gameObject.activeSelf;
	}

	// Token: 0x06006381 RID: 25473 RVA: 0x001D1A88 File Offset: 0x001CFC88
	public override void Init()
	{
		base.Init();
		if (NodeMapHelper.IsFirstSessionEpisodes())
		{
			this.buttonClose.gameObject.SetActive(false);
			if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
			{
				UserState.Instance.AddLives(1, true);
			}
		}
		EventDelegate item = new EventDelegate(delegate()
		{
			NodemapScenesController.Instance.commonElementsObj.DragonBookSelector.Open(null);
		});
		this.changeDragonButton.onWaitPress.Add(item);
		NodeMapController nodeMapController = SharedDataDragon.Instance.nodeMapController;
		if (nodeMapController != null)
		{
			this._currentLevel = nodeMapController.GetClickedLevel();
			this._levelData = GameData.Instance.GetLevelById(this._currentLevel);
			NodeMapHelper.OverrideCurrentLevel = -1;
			CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
			if (currentCampaign != null)
			{
				currentCampaign.LoadingLevel(GameData.Instance.GetLevelById(this._currentLevel), false);
			}
			this.SetDifficultyInfo();
			if (this._levelData != null)
			{
				this._dragonRequirements = this._levelData.DragonRequirements;
				this.SetCollectableInfo();
				this.SetRequirementsInfo();
				this.LoadDragon();
				this.LoadRequirementInfo();
				if (this._currentLevel > 0)
				{
					this.GetLevelAndGoalsTooltip();
				}
				else if (this._currentLevel == -2 || this._currentLevel == -1)
				{
					this.UpdateToComingSoon(true);
				}
			}
			if (NodeMapHelper.IsRewardRoom(this._currentLevel) || NodeMapHelper.IsRequiredToSpendKeys(this._currentLevel))
			{
				this.SetRequiredKeysInfo();
			}
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
			{
				this.SendFunnel();
			}
			this.SendEvent(string.Empty);
			TutorialManager.Instance.NodeOpened = this._currentLevel;
			TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.PLAY_NODE_MAP, null);
			if (TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.DRAGON_UPGRADE, new TutorialManager.CallBackEndTutorial(this.ShowPopUpPlay)))
			{
				this.buttonClose.gameObject.SetActive(true);
			}
		}
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpPlay, true);
	}

	// Token: 0x06006382 RID: 25474 RVA: 0x001D1C98 File Offset: 0x001CFE98
	public void BuyDragonAtShop()
	{
		this.SendEvent(GameData.Instance.GetDragonById(this._dragonId).Name);
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		SharedDataDragon.Instance.OpenPopupPlayOnBack = true;
		SharedDataDragon.Instance.ShouldCenterDragon = true;
		SharedDataDragon.Instance.CenterDragonId = this._dragonId;
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGONS;
		NodemapScenesController.Instance.OpenShop();
	}

	// Token: 0x06006383 RID: 25475 RVA: 0x001D1D08 File Offset: 0x001CFF08
	private void OnSelectDragonEvent(object sender, OnSelectDragon e)
	{
		this.SelectCurrentDragon(e.Id);
		this.ReloadInfo(e.Id);
	}

	// Token: 0x06006384 RID: 25476 RVA: 0x001D1D30 File Offset: 0x001CFF30
	private void SelectCurrentDragon(int dragonId)
	{
		if (dragonId != -1)
		{
			for (int i = 0; i < this.skillDragons.Count; i++)
			{
				this.skillDragons[i].SelectDragon(dragonId == this.skillDragons[i].dragonID);
			}
		}
	}

	// Token: 0x06006385 RID: 25477 RVA: 0x001D1D88 File Offset: 0x001CFF88
	private void CreateSkillDragonButtons()
	{
		this.DestroySkillDragonsButtons();
		List<DragonData> dragonsBySpecialSkill = GameData.Instance.GetDragonsBySpecialSkill(this._levelData, 3);
		for (int i = 0; i < dragonsBySpecialSkill.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.gridSkilledDragons.gameObject, Resources.Load(ResourcesFolderPathHelper.GetFullPath(ResourcesFilesConsts.CONTAINER_DRAGON_BUTTON, ResourcesFolderPathHelper.UI)) as GameObject);
			ContainerSkinDragonController component = gameObject.GetComponent<ContainerSkinDragonController>();
			if (component != null)
			{
				component.OnSelectDragon += this.OnSelectDragonEvent;
				component.setInfo(dragonsBySpecialSkill[i].Id);
				this.skillDragons.Add(component);
			}
		}
		this.gridSkilledDragons.Reposition();
	}

	// Token: 0x06006386 RID: 25478 RVA: 0x001D1E3C File Offset: 0x001D003C
	private int SelectFirstRequiredSkillDragon()
	{
		int num = -1;
		ContainerSkinDragonController x2 = this.skillDragons.Find((ContainerSkinDragonController x) => x.dragonID == this._dragonId);
		if (x2 != null)
		{
			this.SelectCurrentDragon(this._dragonId);
			return this._dragonId;
		}
		if (this.skillDragons.Count > 0)
		{
			num = this.skillDragons[0].dragonID;
		}
		for (int i = 0; i < this.skillDragons.Count; i++)
		{
			if (UserState.Instance.IsDragonOwned(this.skillDragons[i].dragonID))
			{
				num = this.skillDragons[i].dragonID;
				break;
			}
		}
		this.SelectCurrentDragon(num);
		return num;
	}

	// Token: 0x06006387 RID: 25479 RVA: 0x001D1F00 File Offset: 0x001D0100
	private void DestroySkillDragonsButtons()
	{
		for (int i = 0; i < this.skillDragons.Count; i++)
		{
			this.skillDragons[i].OnSelectDragon -= this.OnSelectDragonEvent;
			NGUITools.Destroy(this.skillDragons[i].gameObject);
		}
		this.skillDragons.Clear();
	}

	// Token: 0x06006388 RID: 25480 RVA: 0x001D1F68 File Offset: 0x001D0168
	private void ShowPopUpPlay()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlay(UserState.Instance.CurrentLevel);
		UIController.Instance.HideTopBlockScreen();
		UIController.Instance.LockCamera(true, false);
	}

	// Token: 0x06006389 RID: 25481 RVA: 0x001D1FA4 File Offset: 0x001D01A4
	private void SetInfoToObj(GameObject obj, int maxItems, int amountItems)
	{
		UILabel componentInChildren = obj.GetComponentInChildren<UILabel>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = (maxItems > 0);
			componentInChildren.SetText(amountItems + "/" + maxItems, false);
		}
	}

	// Token: 0x0600638A RID: 25482 RVA: 0x001D1FEC File Offset: 0x001D01EC
	private void StartRemarkingRequirements()
	{
		this.remarkSprite.fillAmount = 0f;
		this._canRemark = true;
	}

	// Token: 0x0600638B RID: 25483 RVA: 0x001D2008 File Offset: 0x001D0208
	private void ShowNormalRequirements(bool showTick, bool showX, bool showProhibited, bool showRemark)
	{
		this.tickSprite.enabled = showTick;
		this.xSprite.enabled = showX;
		this.prohibitedSprite.enabled = showProhibited;
		if (showRemark)
		{
			if (base.gameObject.activeSelf)
			{
				this.StartRemarkingRequirements();
			}
		}
		else
		{
			this.remarkSprite.fillAmount = 0f;
		}
	}

	// Token: 0x0600638C RID: 25484 RVA: 0x001D206C File Offset: 0x001D026C
	private void SetValuesDragonRequirement(bool isOwned, bool overrideDragon = false, int dragonOverrideId = -1)
	{
		float maxHealth;
		float maxAttack;
		if (overrideDragon)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(dragonOverrideId);
			maxHealth = dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
			maxAttack = dragonById.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById.StartLevel);
		}
		else if (isOwned)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(this._dragonId);
			maxHealth = dragonOwnedById.MaxHealth();
			maxAttack = dragonOwnedById.AttackDamage();
		}
		else
		{
			DragonData dragonById2 = GameData.Instance.GetDragonById(this._dragonId);
			maxHealth = dragonById2.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById2.StartLevel);
			maxAttack = dragonById2.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById2.StartLevel);
		}
		this.dragonHealthLabel.SetText(maxHealth.ToString(), false);
		this.normalStatObj.SetActive(true);
		this.collectablesObj.SetActive(true);
		this.dragonStatObj.SetActive(true);
		if (this._dragonRequirements.IsDragonRequirement() || overrideDragon)
		{
			this.changeDragonButton.gameObject.SetActive(false);
			this.recommendationDragonLabel.SetKey("tid_popup_play_dragon_level", false, new string[]
			{
				(!overrideDragon) ? GameData.Instance.GetDragonById(this._dragonId).Name : GameData.Instance.GetDragonById(dragonOverrideId).Name
			});
		}
		else if (this._dragonRequirements.IsSkillRequirement())
		{
			this.changeDragonButton.gameObject.SetActive(false);
			this.recommendationDragonLabel.SetKey("tid_popup_play_dragon_skill", false, new string[]
			{
				"tid_dragon_skill_name_" + this._dragonRequirements.SkillBasedLevel.ToString()
			});
		}
		else
		{
			this.changeDragonButton.gameObject.SetActive(true);
		}
		this.recommendationLabel.SetKey(PrototypeHelper.GetDescriptionNameGivenRequirement(this._dragonRequirements), false, new string[]
		{
			this._dragonRequirements.Value.ToString()
		});
		this.recommendRequiredLabel.SetKey((!this._dragonRequirements.IsStatRequirementMandatory()) ? "Recommended" : "tid_popupplay_required", false);
		this.heartSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(maxHealth, maxAttack, this._dragonRequirements, overrideDragon);
		this.heartSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
		this.heartSprite.width = this.heartSprite.atlas.GetSprite(this.heartSprite.spriteName).width * this.heartSprite.height / this.heartSprite.atlas.GetSprite(this.heartSprite.spriteName).height;
		if (overrideDragon || this._dragonRequirements.IsStatRequirementMandatory())
		{
			this.recommendRequiredLabel.color = new Color(0.8627451f, 0f, 0f);
			this.recommendRequiredLabel.effectColor = Color.white;
			this.recommendRequiredLabel.applyGradient = false;
		}
		if (overrideDragon || PrototypeHelper.DoesDragonComplishRequirement(maxHealth, maxAttack, this._dragonRequirements))
		{
			this.showPopupNeedUpgrade = false;
			this.ShowNormalRequirements(true, false, false, false);
		}
		else
		{
			this.showPopupNeedUpgrade = true;
			this.ShowNormalRequirements(false, this._dragonRequirements.IsStatRequirementMandatory(), !this._dragonRequirements.IsStatRequirementMandatory(), true);
		}
	}

	// Token: 0x0600638D RID: 25485 RVA: 0x001D23B4 File Offset: 0x001D05B4
	private void SetValuesRequiredStat()
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(this._dragonId);
		this.dragonHealthLabel.SetText(dragonOwnedById.MaxHealth().ToString(), false);
		this.normalStatObj.SetActive(true);
		this.collectablesObj.SetActive(true);
		this.dragonStatObj.SetActive(false);
		this.recommendationLabel.SetKey(PrototypeHelper.GetDescriptionNameGivenRequirement(this._dragonRequirements), false, new string[]
		{
			this._dragonRequirements.Value.ToString()
		});
		this.heartSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(this._dragonRequirements, UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID), false);
		this.heartSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
		this.heartSprite.width = this.heartSprite.atlas.GetSprite(this.heartSprite.spriteName).width * this.heartSprite.height / this.heartSprite.atlas.GetSprite(this.heartSprite.spriteName).height;
		this.showPopupNeedUpgrade = !PrototypeHelper.DoesDragonComplishRequirement(UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID), this._dragonRequirements);
		this.tickSprite.enabled = !this.showPopupNeedUpgrade;
		this.xSprite.enabled = (this.showPopupNeedUpgrade && this._dragonRequirements.IsStatRequirementMandatory());
		this.prohibitedSprite.enabled = (this.showPopupNeedUpgrade && !this._dragonRequirements.IsStatRequirementMandatory());
		this.recommendRequiredLabel.SetKey((!this._dragonRequirements.IsStatRequirementMandatory()) ? "Recommended" : "tid_popupplay_required", false);
		if (this._dragonRequirements.IsStatRequirementMandatory())
		{
			this.recommendRequiredLabel.color = new Color(0.8627451f, 0f, 0f);
			this.recommendRequiredLabel.effectColor = Color.white;
			this.recommendRequiredLabel.applyGradient = false;
		}
		if (this.showPopupNeedUpgrade)
		{
			this.recommendationLabel.color = new Color(0.8627451f, 0f, 0f);
			if (base.gameObject.activeSelf)
			{
				this.StartRemarkingRequirements();
			}
		}
		else
		{
			this.recommendationLabel.color = new Color(0.23529412f, 0.23529412f, 0.23529412f);
			this.remarkSprite.fillAmount = 0f;
		}
	}

	// Token: 0x0600638E RID: 25486 RVA: 0x001D2644 File Offset: 0x001D0844
	private void LoadRequirementInfo()
	{
		bool flag = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(this._dragonId));
		int dragonOverrideId = 0;
		this.showDragonBuyPopup = false;
		if (OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref dragonOverrideId))
		{
			this.SetValuesDragonRequirement(flag, true, dragonOverrideId);
		}
		else if (this._dragonRequirements.IsSkillRequirement() || this._dragonRequirements.IsDragonRequirement())
		{
			this.buyDragonButton.gameObject.SetActive(!flag);
			this.showDragonBuyPopup = !flag;
			this.SetValuesDragonRequirement(flag, false, -1);
		}
		else if (this._dragonRequirements.IsStatRequirement())
		{
			this.SetValuesRequiredStat();
		}
	}

	// Token: 0x0600638F RID: 25487 RVA: 0x001D26FC File Offset: 0x001D08FC
	private void Update()
	{
		this.ShowRemarkIfNeeded();
	}

	// Token: 0x06006390 RID: 25488 RVA: 0x001D2704 File Offset: 0x001D0904
	private void ShowRemarkIfNeeded()
	{
		if (this.remarkSprite != null && this._canRemark)
		{
			this.remarkSprite.fillAmount += Time.deltaTime / 1f;
			this._canRemark &= (this.remarkSprite.fillAmount < 1f);
		}
	}

	// Token: 0x06006391 RID: 25489 RVA: 0x001D276C File Offset: 0x001D096C
	private void SetDifficultyInfo()
	{
		switch (GameData.Instance.GameplayElementsValues.GetLevelDifficulty(GameData.Instance.GameMode, this._currentLevel))
		{
		case GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.EASY:
			this.DifficultyLabel.SetKey("tid_popupplay_difficulty_low", false);
			this.DifficultyLabel.color = new Color(0.09803922f, 0.6862745f, 0f);
			break;
		case GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.MEDIUM:
			this.DifficultyLabel.SetKey("tid_popupplay_difficulty_normal", false);
			this.DifficultyLabel.color = Color.grey;
			break;
		case GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.HARD:
			this.DifficultyLabel.SetKey("tid_popupplay_difficulty_hard", false);
			this.DifficultyLabel.color = new Color(0.8627451f, 0f, 0f);
			break;
		}
		this.DifficultyWidget.gameObject.SetActive(true);
	}

	// Token: 0x06006392 RID: 25490 RVA: 0x001D2854 File Offset: 0x001D0A54
	private void SetRequirementsInfo()
	{
		if (this._dragonId == -1)
		{
			this._dragonId = UserState.Instance.CurrentDragonID;
		}
		if (this._levelData.DragonRequirements.IsDragonRequirement())
		{
			this._dragonId = this._dragonRequirements.IdDragon;
		}
		else if (this._levelData.DragonRequirements.IsSkillRequirement())
		{
			this.CreateSkillDragonButtons();
			this._dragonId = this.SelectFirstRequiredSkillDragon();
			this.stripObject.gameObject.SetActive(true);
			this.stripObject.height = (int)(((float)this.skillDragons.Count + 1.3f) * this.gridSkilledDragons.cellHeight);
		}
	}

	// Token: 0x06006393 RID: 25491 RVA: 0x001D290C File Offset: 0x001D0B0C
	private void SetCollectableInfo()
	{
		int allSpawnResourcesInLevelByTypeAndLevelId = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, this._currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId2 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, this._currentLevel);
		int allSpawnResourcesInLevelByTypeAndLevelId3 = GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, this._currentLevel);
		if (allSpawnResourcesInLevelByTypeAndLevelId > 0)
		{
			this.SetInfoToObj(this.amountGems, allSpawnResourcesInLevelByTypeAndLevelId, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, this._currentLevel));
		}
		else
		{
			NGUITools.Destroy(this.amountGems);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId2 > 0)
		{
			this.SetInfoToObj(this.amountRedCrystal, allSpawnResourcesInLevelByTypeAndLevelId2, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, this._currentLevel));
		}
		else
		{
			NGUITools.Destroy(this.amountRedCrystal);
		}
		if (allSpawnResourcesInLevelByTypeAndLevelId3 > 0)
		{
			this.SetInfoToObj(this.amountKey, allSpawnResourcesInLevelByTypeAndLevelId3, UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, this._currentLevel));
		}
		else
		{
			NGUITools.Destroy(this.amountKey);
		}
		this.GridCollectableItems.Reposition();
		this.collectablesObj.SetActive(allSpawnResourcesInLevelByTypeAndLevelId2 > 0 || allSpawnResourcesInLevelByTypeAndLevelId3 > 0);
	}

	// Token: 0x06006394 RID: 25492 RVA: 0x001D2A18 File Offset: 0x001D0C18
	private bool HaveDragonUnlock(DragonData dD)
	{
		return UserState.Instance.OwnsDragon(dD) && UserState.Instance.CurrentDragonID == dD.Id;
	}

	// Token: 0x06006395 RID: 25493 RVA: 0x001D2A4C File Offset: 0x001D0C4C
	private void SetRequiredKeysInfo()
	{
		this.containerRequirementPopUpKeys.gameObject.SetActive(true);
		this.containerRequirementPopUpWorld.gameObject.SetActive(false);
		this.containerRequirementPopUpKeys.GetComponent<PopUpPlayKeyContainerController>().Init(this._currentLevel);
	}

	// Token: 0x06006396 RID: 25494 RVA: 0x001D2A94 File Offset: 0x001D0C94
	private void GetLevelAndGoalsTooltip()
	{
		if (this._currentLevel >= 0 && this._levelData != null)
		{
			if (this._levelData.IsNormalNode)
			{
				this.levelTitleLabel.SetKey("tid_nodeinfo_level__title", false, new string[]
				{
					this._levelData.lvlworld.ToString(),
					this._levelData.NodeId.ToString(),
					this._levelData.Name
				});
			}
			else
			{
				this.levelTitleLabel.SetKey("tid_nodeinfo_level_type__extra", false, new string[]
				{
					this._levelData.Name
				});
			}
			if (this._dragonRequirements.IsSkillRequirement())
			{
				this.TextureGoal.gameObject.SetActive(false);
				this.GoalSkill.gameObject.SetActive(true);
				this.TextureGoalSkill.mainTexture = (Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(this._dragonId).IconName) as Texture);
			}
			else
			{
				this.TextureGoal.gameObject.SetActive(this._levelData.LevelGameType != LevelData.GameType.NONE && this._levelData.LevelGameType != LevelData.GameType.REWARD);
				this.SpriteReward.SetActive(this._levelData.LevelGameType == LevelData.GameType.REWARD);
				this.GoalSkill.SetActive(false);
				switch (this._levelData.LevelGameType)
				{
				case LevelData.GameType.NORMAL:
					this.TextureGoal.mainTexture = (Resources.Load("GameTypes/ic-goal-3d") as Texture);
					break;
				case LevelData.GameType.LATERAL:
					this.TextureGoal.mainTexture = (Resources.Load("GameTypes/ic-goal-2d") as Texture);
					break;
				case LevelData.GameType.RACE:
					this.TextureGoal.mainTexture = (Resources.Load("GameTypes/ic-goal-flag") as Texture);
					break;
				case LevelData.GameType.BONUS:
					this.TextureGoal.mainTexture = (Resources.Load("GameTypes/ic-goal-bonus") as Texture);
					break;
				case LevelData.GameType.AUTOSCROLL:
					this.TextureGoal.mainTexture = (Resources.Load("GameTypes/ic-autoscroll") as Texture);
					break;
				case LevelData.GameType.BOSS:
					this.TextureGoal.mainTexture = (Resources.Load("GameTypes/ic-boss") as Texture);
					break;
				case LevelData.GameType.MULTIPLAYER_GRINDING:
					this.TextureGoal.mainTexture = (Resources.Load("GameTypes/ic-podium") as Texture);
					break;
				}
			}
		}
	}

	// Token: 0x06006397 RID: 25495 RVA: 0x001D2D28 File Offset: 0x001D0F28
	private void UpdateToComingSoon(bool showMultiplayerText)
	{
		if (showMultiplayerText)
		{
			this.levelTitleLabel.SetKey("LevelM", false);
		}
		else
		{
			this.levelTitleLabel.SetKey("Coming", false);
		}
		this.labelPlay.SetKey("Coming", false);
		this.labelPlay.transform.parent.GetComponent<UISprite>().color = Color.grey;
		this.labelPlay.color = Color.grey;
		this.labelPlay.transform.parent.transform.parent.GetComponent<UIButton>().isEnabled = false;
		this.changeDragonButton.gameObject.SetActive(false);
	}

	// Token: 0x06006398 RID: 25496 RVA: 0x001D2DD8 File Offset: 0x001D0FD8
	private void ClickButtonPlay()
	{
		this.showPopupNeedUpgrade &= (GameData.Instance.GetRewardRoomByLevel(this._currentLevel) == null);
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(null);
			return;
		}
		if (this.showDragonBuyPopup || this.showPopupNeedUpgrade)
		{
			EventTrackerHelper.OpenStatPopup(this._dragonId, 0, this._dragonRequirements.StatRequirement.ToString(), PrototypeHelper.GetCurrentValueRequirement(this._dragonId, this._dragonRequirements), (int)this._dragonRequirements.Value);
		}
		if (this.showDragonBuyPopup)
		{
			PopupGoBuyDragon popupGoBuyDragon = (PopupGoBuyDragon)UIController.Instance.Push(POPUP_TYPE.GO_BUY_DRAGON, true);
			popupGoBuyDragon.SetDragon(this._dragonId);
			return;
		}
		if (this.showPopupNeedUpgrade)
		{
			UIController.Instance.Push(POPUP_TYPE.UPGRADE_YOUR_DRAGON, true);
			return;
		}
		if (!UserState.Instance.OnPlayLevel(this._currentLevel))
		{
			return;
		}
		this.SendEvent("Play");
		this.LoadLevel();
	}

	// Token: 0x06006399 RID: 25497 RVA: 0x001D2EF4 File Offset: 0x001D10F4
	public void onclickPlay()
	{
		if (NodeMapHelper.IsRequiredToSpendKeys(this._currentLevel))
		{
			this.UnlockLevel();
		}
		else
		{
			this.SendFunnelClickPlay();
			this.ClickButtonPlay();
		}
	}

	// Token: 0x0600639A RID: 25498 RVA: 0x001D2F20 File Offset: 0x001D1120
	private void LoadLevel()
	{
		base.updateColliders(false, null);
		string levelName = GameData.Instance.GetLevelById(this._currentLevel).SceneName;
		UserState.Instance.LoadingLevel(this._currentLevel);
		this.SendFunnelOpenLoading();
		SharedDataDragon.Instance.ShowItemsInSpecificLevel = false;
		ServiceLocator.Instance.SocialPictureReference.ClearTextures();
		if (GameData.Instance.HeartSpentOnFail)
		{
			TransitionScreenController.GoToScene(levelName, true);
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.StartLoseHeartAnimation(this.labelPlay.transform, delegate
			{
				TransitionScreenController.GoToScene(levelName, true);
			});
		}
	}

	// Token: 0x0600639B RID: 25499 RVA: 0x001D2FCC File Offset: 0x001D11CC
	public void ReloadInfo(int newDragonId)
	{
		this._dragonId = newDragonId;
		this._reload = true;
		this._canRemark = false;
		this.LoadDragon();
		this.LoadRequirementInfo();
	}

	// Token: 0x0600639C RID: 25500 RVA: 0x001D2FF0 File Offset: 0x001D11F0
	public void OnEnable()
	{
		if (this._reload)
		{
			this.Init();
		}
	}

	// Token: 0x0600639D RID: 25501 RVA: 0x001D3004 File Offset: 0x001D1204
	private void LoadDragon()
	{
		if (UserState.Instance.IsDragonOwned(this._dragonId))
		{
			UserState.Instance.ChangeDragon(this._dragonId, false);
			if (SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
			}
		}
		int num = -1;
		if (this._prevdragonId != this._dragonId || OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num))
		{
			if (num != -1)
			{
				this._dragonId = num;
			}
			this.containerDragon.ReloadDragon(this._dragonId, (!UserState.Instance.IsDragonOwned(this._dragonId)) ? 0 : UserState.Instance.GetCurrentSelectedSkin(), "GUILevel5", 130f, 121f, true);
			this.levelBadge.gameObject.SetActive(!this._dragonRequirements.IsSkillRequirement());
			this.levelBadge.SetLevel(this._dragonId);
			this._prevdragonId = this._dragonId;
		}
	}

	// Token: 0x0600639E RID: 25502 RVA: 0x001D3114 File Offset: 0x001D1314
	private void UnlockLevel()
	{
		if (UserState.Instance.Keys >= GameData.Instance.GetLevelById(this._currentLevel).KeysRequired)
		{
			PopUpPlayKeyContainerController pPKCC = this.containerRequirementPopUpKeys.GetComponent<PopUpPlayKeyContainerController>();
			CoreoUnlockKeys coreoUnlockKeys = base.gameObject.AddComponent<CoreoUnlockKeys>();
			coreoUnlockKeys.key = pPKCC.KeyPrefab;
			coreoUnlockKeys.flare = this.flare;
			coreoUnlockKeys.CallbackEnd = delegate()
			{
				pPKCC.Unlock();
			};
			MasterAudio.PlaySoundAndForget("LVLElementalDoor", 1f, null, 0f, null);
			if (GameData.Instance.GetRewardRoomByLevel(this._currentLevel) != null)
			{
				this.showPopupNeedUpgrade = false;
				coreoUnlockKeys.ContainerAppear = pPKCC.GiftPrefab;
				coreoUnlockKeys.ContainerDisappear = pPKCC.KeyPrefab;
			}
			else
			{
				coreoUnlockKeys.ContainerAppear = this.containerRequirementPopUpWorld.gameObject;
				coreoUnlockKeys.ContainerDisappear = this.containerRequirementPopUpKeys.gameObject;
			}
			UserState.Instance.UnlockLevelWithKeys(this._currentLevel);
			if (SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.ReloadNode(this._currentLevel);
			}
		}
	}

	// Token: 0x0600639F RID: 25503 RVA: 0x001D3254 File Offset: 0x001D1454
	public override void OnClose()
	{
		if (NodeMapHelper.IsFirstSessionEpisodes() && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			return;
		}
		this.SendEvent("Close");
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		base.OnClose();
	}

	// Token: 0x060063A0 RID: 25504 RVA: 0x001D32A8 File Offset: 0x001D14A8
	private void SendFunnel()
	{
		switch (this._currentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpInfoLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpInfoLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpInfoLevel4);
			break;
		}
	}

	// Token: 0x060063A1 RID: 25505 RVA: 0x001D3318 File Offset: 0x001D1518
	private void SendFunnelClickPlay()
	{
		switch (this._currentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventClickPlayLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventClickPlayLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventClickPlayLevel4);
			break;
		}
	}

	// Token: 0x060063A2 RID: 25506 RVA: 0x001D3388 File Offset: 0x001D1588
	private void SendFunnelOpenLoading()
	{
		switch (this._currentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLoadingScreenLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLoadingScreenLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLoadingScreenLevel4);
			break;
		}
	}

	// Token: 0x060063A3 RID: 25507 RVA: 0x001D33F8 File Offset: 0x001D15F8
	private void SendEvent(string closeAction)
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		LevelData levelById = GameData.Instance.GetLevelById(this._currentLevel);
		float value = levelById.DragonRequirements.Value;
		int requiredDragon = -1;
		string stat = levelById.DragonRequirements.StatRequirement.ToString();
		bool mandatoryLife = levelById.DragonRequirements.IsStatRequirementMandatory();
		float num = 0f;
		if (levelById.DragonRequirements.IsDragonRequirement())
		{
			num = dragonOwnedById.MaxHealth();
			requiredDragon = levelById.DragonRequirements.IdDragon;
		}
		else
		{
			foreach (KeyValuePair<int, DragonUserState> keyValuePair in UserState.Instance.GetDragonsOwned)
			{
				if (keyValuePair.Value.MaxHealth() > num)
				{
					num = keyValuePair.Value.MaxHealth();
				}
			}
		}
		if (string.IsNullOrEmpty(closeAction))
		{
			EventTrackerHelper.OpenPopupStart(value, num, requiredDragon, stat, mandatoryLife, levelById.Name, (long)levelById.Id, levelById.lvlworld, levelById.NodeId, GameData.Instance.GameModeString, levelById.CampaignId);
		}
		else
		{
			EventTrackerHelper.ClosePopupPlay(value, num, requiredDragon, stat, mandatoryLife, levelById.Name, (long)levelById.Id, levelById.lvlworld, levelById.NodeId, GameData.Instance.GameModeString, levelById.CampaignId, closeAction);
		}
	}

	// Token: 0x04005513 RID: 21779
	private const int MAX_NUMER_OF_DRAGONS_WITH_SAME_SKILL = 3;

	// Token: 0x04005514 RID: 21780
	private const float REMARK_TIME = 1f;

	// Token: 0x04005515 RID: 21781
	public UIWidget containerRequirementPopUpWorld;

	// Token: 0x04005516 RID: 21782
	public UIWidget containerRequirementPopUpKeys;

	// Token: 0x04005517 RID: 21783
	public UI3DDragonLoader containerDragon;

	// Token: 0x04005518 RID: 21784
	public LevelBadgeController levelBadge;

	// Token: 0x04005519 RID: 21785
	public UIButton buttonClose;

	// Token: 0x0400551A RID: 21786
	public UILabel labelPlay;

	// Token: 0x0400551B RID: 21787
	public UILabel levelTitleLabel;

	// Token: 0x0400551C RID: 21788
	public UILabel recommendationLabel;

	// Token: 0x0400551D RID: 21789
	public UILabel recommendationDragonLabel;

	// Token: 0x0400551E RID: 21790
	public UILabel dragonHealthLabel;

	// Token: 0x0400551F RID: 21791
	public UILabel recommendRequiredLabel;

	// Token: 0x04005520 RID: 21792
	public UISprite heartSprite;

	// Token: 0x04005521 RID: 21793
	public UISprite tickSprite;

	// Token: 0x04005522 RID: 21794
	public UISprite xSprite;

	// Token: 0x04005523 RID: 21795
	public UISprite prohibitedSprite;

	// Token: 0x04005524 RID: 21796
	public UISprite remarkSprite;

	// Token: 0x04005525 RID: 21797
	public UILabel labelKeyObtained;

	// Token: 0x04005526 RID: 21798
	public UISprite collectablesBack;

	// Token: 0x04005527 RID: 21799
	public UIButton changeDragonButton;

	// Token: 0x04005528 RID: 21800
	public UIButton buyDragonButton;

	// Token: 0x04005529 RID: 21801
	public GameObject amountRedCrystal;

	// Token: 0x0400552A RID: 21802
	public GameObject amountKey;

	// Token: 0x0400552B RID: 21803
	public GameObject amountGems;

	// Token: 0x0400552C RID: 21804
	public GameObject auxPoint1;

	// Token: 0x0400552D RID: 21805
	public GameObject auxPoint2;

	// Token: 0x0400552E RID: 21806
	public UIFlare flare;

	// Token: 0x0400552F RID: 21807
	public UITexture TextureGoal;

	// Token: 0x04005530 RID: 21808
	public GameObject SpriteReward;

	// Token: 0x04005531 RID: 21809
	public UIGrid GridCollectableItems;

	// Token: 0x04005532 RID: 21810
	public GameObject DifficultyWidget;

	// Token: 0x04005533 RID: 21811
	public UILabel DifficultyLabel;

	// Token: 0x04005534 RID: 21812
	public GameObject normalStatObj;

	// Token: 0x04005535 RID: 21813
	public GameObject collectablesObj;

	// Token: 0x04005536 RID: 21814
	public GameObject dragonStatObj;

	// Token: 0x04005537 RID: 21815
	public UIGrid gridSkilledDragons;

	// Token: 0x04005538 RID: 21816
	public UISprite stripObject;

	// Token: 0x04005539 RID: 21817
	public GameObject GoalSkill;

	// Token: 0x0400553A RID: 21818
	public UITexture TextureGoalSkill;

	// Token: 0x0400553B RID: 21819
	private bool _reload;

	// Token: 0x0400553C RID: 21820
	private int _currentLevel;

	// Token: 0x0400553D RID: 21821
	private LevelData _levelData;

	// Token: 0x0400553E RID: 21822
	private DragonRequirements _dragonRequirements;

	// Token: 0x0400553F RID: 21823
	private int _prevdragonId = -1;

	// Token: 0x04005540 RID: 21824
	private int _dragonId = -1;

	// Token: 0x04005541 RID: 21825
	private List<ContainerSkinDragonController> skillDragons = new List<ContainerSkinDragonController>();

	// Token: 0x04005542 RID: 21826
	private bool showPopupNeedUpgrade;

	// Token: 0x04005543 RID: 21827
	private bool showDragonBuyPopup;

	// Token: 0x04005544 RID: 21828
	private bool _canRemark;
}
