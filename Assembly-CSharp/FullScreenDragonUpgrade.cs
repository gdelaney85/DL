using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000CE9 RID: 3305
public class FullScreenDragonUpgrade : ScreenController
{
	// Token: 0x06006188 RID: 24968 RVA: 0x001C5A10 File Offset: 0x001C3C10
	public static FullScreenDragonUpgrade Create()
	{
		GameObject original = Resources.Load("Popups/PopupDragonUpgrade") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		FullScreenDragonUpgrade component = gameObject.GetComponent<FullScreenDragonUpgrade>();
		component.Init();
		return component;
	}

	// Token: 0x06006189 RID: 24969 RVA: 0x001C5A44 File Offset: 0x001C3C44
	public override void Init()
	{
		if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			UIController.Instance.HideTopBlockScreen();
		}
		base.Init();
	}

	// Token: 0x0600618A RID: 24970 RVA: 0x001C5A74 File Offset: 0x001C3C74
	private void OnEnable()
	{
		this._globalSpeedUp = GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false);
		this._firstTime = true;
		this.dragonCardFlipper.ForceShow(ShownObj.A);
		this.statsCardFlipper.ForceShow(ShownObj.A);
		this.containerButtons.SetActive(true);
		this._isInit = true;
		this.ReloadData();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
	}

	// Token: 0x0600618B RID: 24971 RVA: 0x001C5AE4 File Offset: 0x001C3CE4
	public void UpdateStats()
	{
		this.HealthStat.SetInfo(this._dragonData.Id);
		this.AttackDMGStat.SetInfo(this._dragonData.Id);
	}

	// Token: 0x0600618C RID: 24972 RVA: 0x001C5B20 File Offset: 0x001C3D20
	private bool CheckIfIpad()
	{
		float num = 0.75f;
		float num2 = (float)Screen.height / (float)Screen.width;
		return num == num2;
	}

	// Token: 0x0600618D RID: 24973 RVA: 0x001C5B48 File Offset: 0x001C3D48
	public override void ReloadData()
	{
		this.fbc = this.DragonExpBar.transform.parent.GetComponent<FillBarController>();
		bool flag = this._dragonId != SharedDataDragon.Instance.dragonToUpgrade;
		this._dragonId = SharedDataDragon.Instance.dragonToUpgrade;
		this._dragonData = GameData.Instance.GetDragonById(this._dragonId);
		this._dragonUser = UserState.Instance.GetDragonOwnedById(this._dragonId);
		if (flag)
		{
			this.fbc.Reset();
		}
		this.bUC.ReloadButton(this._dragonId);
		this.UpdateStats();
		this.ReloadInfo();
		this.reloadUpgradeCoolDown(true);
		if (flag || this._dragon3D == null)
		{
			this.ShowDragon();
		}
		else
		{
			this.ChangeSkin();
		}
		this.ShowSpecialAttack();
		this.UpdateBar();
		this.UpdateStarsDragon(this._changeDragon || this._isInit);
		this._isInit = false;
		this._changeDragon = false;
	}

	// Token: 0x0600618E RID: 24974 RVA: 0x001C5C54 File Offset: 0x001C3E54
	private void UpdateBar()
	{
		float num = (float)this._dragonUser.GetCurrentLevelExperience() / (float)this._dragonUser.GetNextLevelExperience();
		num = ((!this._dragonUser.MaxLevel) ? num : 1f);
		this.fbc.SetStartSize(num, "GUILevel3");
		if (this._dragonUser.MaxLevel)
		{
			this.expLabel.gameObject.SetActive(true);
			this.expLabel.SetKey("MaxLevel", false);
		}
		else
		{
			this.expLabel.gameObject.SetActive(true);
			this.expLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._dragonUser.GetCurrentLevelExperience()) + " XP", false);
		}
	}

	// Token: 0x0600618F RID: 24975 RVA: 0x001C5D18 File Offset: 0x001C3F18
	private void SwitchStar(int capStar, UISprite sprite)
	{
		switch (capStar)
		{
		case 0:
			sprite.spriteName = "ic-star_bronze";
			break;
		case 1:
			sprite.spriteName = "ic-star_silver";
			break;
		case 2:
			sprite.spriteName = "ic-rate";
			break;
		}
	}

	// Token: 0x06006190 RID: 24976 RVA: 0x001C5D70 File Offset: 0x001C3F70
	private void UpdateStarsDragon(bool updateStars = false)
	{
		if (updateStars)
		{
			foreach (Transform transform in this.starDragonGrid.GetChildList())
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
			}
			int num = Mathf.Min(8, this._dragonUser.CapEvolution);
			int capStar = num / 3;
			int num2 = num % 3;
			GameObject prefab = Resources.Load("StarDragonEffect") as GameObject;
			GameObject prefab2 = Resources.Load("StarDragon") as GameObject;
			for (int i = 0; i <= num2; i++)
			{
				GameObject gameObject;
				if (i == num2 && this._appearEffectStarDragon)
				{
					gameObject = NGUITools.AddChild(this.starDragonGrid.gameObject, prefab);
					this._appearEffectStarDragon = false;
				}
				else
				{
					gameObject = NGUITools.AddChild(this.starDragonGrid.gameObject, prefab2);
				}
				this.SwitchStar(capStar, gameObject.GetComponent<UISprite>());
			}
			this.starDragonGrid.Reposition();
		}
	}

	// Token: 0x06006191 RID: 24977 RVA: 0x001C5EA0 File Offset: 0x001C40A0
	public void SetButtonAndUpgradeInfoToStats()
	{
		this.HealthStat.SetButtonAndAmountInfo();
		this.AttackDMGStat.SetButtonAndAmountInfo();
	}

	// Token: 0x06006192 RID: 24978 RVA: 0x001C5EB8 File Offset: 0x001C40B8
	public void ShowSpecialAttack()
	{
		this.specialAttackIcon.spriteName = this._dragonData.SpecialAttackIcon;
		this.specialAttackBackIcon.spriteName = this.specialAttackIcon.spriteName;
		this.attackName.SetKey(this._dragonData.SpecialAttackName, false);
		this.attackDescription.SetKey(this._dragonData.SpecialAttackDescription, false);
	}

	// Token: 0x06006193 RID: 24979 RVA: 0x001C5F20 File Offset: 0x001C4120
	public void ShowDragon()
	{
		this.InitLoading();
		if (this._dragon3D != null)
		{
			UnityEngine.Object.DestroyImmediate(this._dragon3D);
		}
		if (this._podium != null)
		{
			UnityEngine.Object.DestroyImmediate(this._podium);
		}
		if (this._particle != null)
		{
			UnityEngine.Object.DestroyImmediate(this._particle);
		}
		this._dragon3D = (UnityEngine.Object.Instantiate(ResourcesEx.Load(this._dragonData.PrefabGUIName)) as GameObject);
		this._dragon3D.transform.parent = this.containerDragon.transform;
		this._dragon3D.transform.localPosition = Vector3.zero;
		this._dragon3D.transform.localScale = Vector3.one * 130f;
		this._dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * 121f);
		this._dragon3D.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
		this.zoomRotate = this._dragon3D.AddComponent<ZoomRotateObject>();
		this.SetupLoadingDragon();
		this._particle = (UnityEngine.Object.Instantiate(Resources.Load("PFX_PodiumDragonBook")) as GameObject);
		this._particle.transform.parent = this.containerDragon.transform;
		this._particle.transform.localPosition = Vector3.zero;
		this._particle.transform.localPosition += Vector3.forward * 350f;
		this._particle.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
	}

	// Token: 0x06006194 RID: 24980 RVA: 0x001C60DC File Offset: 0x001C42DC
	public void ChangeSkin()
	{
		SkinEffect component = this._dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(this._dragonId, UserState.Instance.GetSelectedSkin(this._dragonId), 1);
		}
	}

	// Token: 0x06006195 RID: 24981 RVA: 0x001C6128 File Offset: 0x001C4328
	private void SetAnimationLevelUpgrade()
	{
		this.PlayAnimation();
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UP, this._dragon3D.transform.position + Vector3.up * 0.2f + Vector3.back, Quaternion.identity, -1);
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		this._particles.Add(gameObject);
	}

	// Token: 0x06006196 RID: 24982 RVA: 0x001C61A0 File Offset: 0x001C43A0
	private void PlayAnimation()
	{
		if (this._dragon3D != null)
		{
			Animator componentInChildren = this._dragon3D.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTrigger("LevelUp");
			}
		}
	}

	// Token: 0x06006197 RID: 24983 RVA: 0x001C61E4 File Offset: 0x001C43E4
	private void UpdateUpgradeDragon(int previousExpDragon, int previousMaxExpDragon, int previousLevel)
	{
		this.SetButtonAndUpgradeInfoToStats();
		if (this._dragonUser.MaxLevel)
		{
			this.expLabel.gameObject.SetActive(true);
			this.expLabel.SetKey("MaxLevel", false);
		}
		else
		{
			this.expLabel.gameObject.SetActive(true);
			float value = (float)this._dragonUser.GetCurrentLevelExperience();
			if (this._dragonUser.Level - previousLevel == 0)
			{
				this.expLabel.SetText(PrototypeHelper.FormatValueWithPoints(value) + " XP", false);
			}
			else
			{
				this.expLabel.SetText(PrototypeHelper.FormatValueWithPoints(previousMaxExpDragon) + " XP", false);
			}
		}
		float startValue = (float)previousExpDragon / (float)previousMaxExpDragon;
		float endValue = (float)this._dragonUser.GetCurrentLevelExperience() / (float)this._dragonUser.GetNextLevelExperience();
		this.diffLevels = this._dragonUser.Level - previousLevel;
		if (this._particleUpgradeBar)
		{
			UnityEngine.Object.DestroyImmediate(this._particleUpgradeBar);
			this._particleUpgradeBar = null;
		}
		if (this.diffLevels > 0)
		{
			this.HealthStat.SetUpgradeLabel(this._dragonUser.MaxHealth());
			this.AttackDMGStat.SetUpgradeLabel(this._dragonUser.AttackDamage());
			this.levelLabel.SetText(GameData.Instance.GetDragonLevel(this._dragonId).ToString(), false);
			this.levelLabel.transform.parent.GetComponent<LevelBadgeController>().Bounce();
			this.levelMaxLabel.SetText("/ " + GameData.Instance.GetMaxLevel(this._dragonId).ToString(), false);
			if (GameData.Instance.MaxTierDragonEvolution(this._dragonId))
			{
				this.maxLevelLabel.SetKey("tid_dragon_cap_level_up_more_dragons_text", false);
				this.bUC.ReloadButton(this._dragonId);
			}
		}
		this.fbc.FinishFullBar = GameData.Instance.MaxTierDragonEvolution(this._dragonId);
		this.fbc.SetSize(startValue, endValue, this.diffLevels, delegate
		{
			this.OnEndUpdateExperience();
		}, delegate
		{
			this.OnLevelReachedAction();
		});
		this.fbc.SetMarkBarTime(0f);
		this.reloadButtonInfo();
	}

	// Token: 0x06006198 RID: 24984 RVA: 0x001C6428 File Offset: 0x001C4628
	private void OnEndUpdateExperience()
	{
		if (this._particleUpgradeBar)
		{
			UnityEngine.Object.Destroy(this._particleUpgradeBar);
			this._particleUpgradeBar = null;
		}
		this.ReloadInfo();
		if (this._firstTime)
		{
			this._firstTime = false;
			return;
		}
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE, this.fbc.transform.position, Quaternion.identity, -1);
		gameObject.transform.ChangeLayerAndChildrens(this.fbc.gameObject.layer);
		UnityEngine.Object.Destroy(gameObject, 3f);
	}

	// Token: 0x06006199 RID: 24985 RVA: 0x001C64BC File Offset: 0x001C46BC
	private void OnLevelReachedAction()
	{
		this.diffLevels--;
		if (this.diffLevels > 0)
		{
			int expNeededForLevel = GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(this._dragonUser.Level - this.diffLevels);
			this.expLabel.SetText(PrototypeHelper.FormatValueWithPoints(expNeededForLevel) + " XP", false);
		}
		else
		{
			float value = (float)this._dragonUser.GetCurrentLevelExperience();
			this.MakeEffectUpgradeDragon();
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE, this.buttonUpgrade.transform.position, Quaternion.identity, -1);
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			this._particles.Add(gameObject);
			this.expLabel.SetText(PrototypeHelper.FormatValueWithPoints(value) + " XP", false);
		}
		if (this._dragonUser.MaxLevel)
		{
			this.expLabel.gameObject.SetActive(true);
			this.expLabel.SetKey("MaxLevel", false);
		}
		MasterAudio.PlaySoundAndForget("ANDragonLevelUp", 1f, null, 0f, null);
		this.showDragonLevel();
		this.ReloadInfo();
	}

	// Token: 0x0600619A RID: 24986 RVA: 0x001C65F8 File Offset: 0x001C47F8
	public void PressBoostButton()
	{
		UIController.Instance.Push(POPUP_TYPE.BOOST_STAT, true);
	}

	// Token: 0x0600619B RID: 24987 RVA: 0x001C6608 File Offset: 0x001C4808
	public void showDragonSkill()
	{
		this.skillIcon.mainTexture = (Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(this._dragonId).IconName) as Texture);
		this.skillBackIcon.mainTexture = this.skillIcon.mainTexture;
		this.skillName.SetKey("tid_dragon_skill_name_" + GameData.Instance.GetSpecialSkillByDragonId(this._dragonId).Name, false);
		this.skillDescription.SetKey("tid_dragon_skill_desc_" + GameData.Instance.GetSpecialSkillByDragonId(this._dragonId).Name, false);
	}

	// Token: 0x0600619C RID: 24988 RVA: 0x001C66B8 File Offset: 0x001C48B8
	public void showDragonLevel()
	{
		this.levelLabel.SetText((GameData.Instance.GetDragonLevel(this._dragonId) - this.diffLevels).ToString(), false);
		this.levelMaxLabel.SetText("/ " + GameData.Instance.GetMaxLevel(this._dragonId).ToString(), false);
		if (GameData.Instance.MaxTierDragonEvolution(this._dragonId))
		{
			this.maxLevelLabel.SetKey("tid_dragon_cap_level_up_more_dragons_text", false);
			this.bUC.ReloadButton(this._dragonId);
		}
	}

	// Token: 0x0600619D RID: 24989 RVA: 0x001C6758 File Offset: 0x001C4958
	public void OpenSkins()
	{
		NodemapScenesController.Instance.commonElementsObj.DragonBookSelector.OpenSkins(this.zoomRotate);
	}

	// Token: 0x0600619E RID: 24990 RVA: 0x001C6774 File Offset: 0x001C4974
	private IEnumerator OnClosePopUp(GameObject blockedToScreen)
	{
		yield return new WaitForSeconds(1f);
		UnityEngine.Object.DestroyImmediate(blockedToScreen);
		this.OnClose();
		yield break;
	}

	// Token: 0x0600619F RID: 24991 RVA: 0x001C67A0 File Offset: 0x001C49A0
	private void ShowEvolveDragonInfo()
	{
		this.bUC.ReloadButton(this._dragonId);
		this.UpdateEvolvingDragonByTime();
	}

	// Token: 0x060061A0 RID: 24992 RVA: 0x001C67BC File Offset: 0x001C49BC
	private void LateUpdate()
	{
		if (this._globalSpeedUp)
		{
			this.UpdateEvolvingDragonByTime();
		}
	}

	// Token: 0x060061A1 RID: 24993 RVA: 0x001C67D0 File Offset: 0x001C49D0
	private void UpdateWithoutSpeedUp()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		int costByDragon = GameData.Instance.GetCostByDragon(this._dragonId);
		this._usedSpeedUp = false;
		this.FeedDragon(costByDragon, GameResourcesManager.ResourceType.GEMS);
		int dragonEvolveTS = UserState.Instance.GetDragonEvolveTS(this._dragonId);
		int time = dragonEvolveTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		this.StartDragonEvolutionAnimation(time, costByDragon);
	}

	// Token: 0x060061A2 RID: 24994 RVA: 0x001C6830 File Offset: 0x001C4A30
	private void UpdateWithSpeedUp()
	{
		if (UserState.Instance.IsDragonEvolving(this._dragonId))
		{
			int dragonEvolveTS = UserState.Instance.GetDragonEvolveTS(this._dragonId);
			int num = dragonEvolveTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
			this.LabelEvolveTimer.gameObject.SetActive(dragonEvolveTS > DragonCapData.DefaultEvolutionTime);
			if (num > DragonCapData.DefaultEvolutionTime)
			{
				this.LabelEvolveTimer.SetText(PrototypeHelper.FormatTimeHourMinSec((float)num), false);
				this.bUC.ReloadGemsInfo(this._dragonId);
			}
			if (num <= DragonCapData.DefaultEvolutionTime)
			{
				this.StartDragonEvolutionAnimation(num, 0);
			}
		}
		else
		{
			this.LabelEvolveTimer.gameObject.SetActive(false);
		}
	}

	// Token: 0x060061A3 RID: 24995 RVA: 0x001C68E4 File Offset: 0x001C4AE4
	private void UpdateEvolvingDragonByTime()
	{
		if (this._globalSpeedUp)
		{
			this.UpdateWithSpeedUp();
		}
		else
		{
			this.UpdateWithoutSpeedUp();
		}
	}

	// Token: 0x060061A4 RID: 24996 RVA: 0x001C6904 File Offset: 0x001C4B04
	private void StartDragonEvolutionAnimation(int time = 0, int gems = 0)
	{
		EventTrackerHelper.PopupUpgradeEvolveEnd(this._usedSpeedUp, time, gems, this._dragonData.Id, this._dragonData.Name, this._dragonUser.Level, this._dragonUser.SelectedSkin, string.Empty, string.Empty, string.Empty);
		UserState.Instance.EvolveDragon(this._dragonId, (!this._globalSpeedUp) ? gems : GameData.Instance.GetGemsCostForSpeedUp(this._dragonId));
		this._usedSpeedUp = false;
		this.LabelEvolveTimer.gameObject.SetActive(false);
		this.bUC.ReloadButton(this._dragonId);
		this.UpdateBar();
		this.reloadButtonInfo();
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.confeti);
		this._confeti.Add(gameObject);
		gameObject.gameObject.SetActive(true);
		gameObject.transform.parent = this.confeti.transform.parent;
		gameObject.transform.localPosition = Vector3.zero;
		this._appearEffectStarDragon = true;
		this.UpdateStarsDragon(true);
		this.SetAnimationLevelUpgrade();
	}

	// Token: 0x060061A5 RID: 24997 RVA: 0x001C6A24 File Offset: 0x001C4C24
	public void UpgradeDragon()
	{
		this.buttonUpgrade.isEnabled = false;
		int coins = Mathf.CeilToInt((float)this._dragonUser.GetNextLevelExperience() / 2f);
		if (UserState.Instance.IsDragonEvolving(this._dragonId) && this._globalSpeedUp)
		{
			int gemsCostForSpeedUp = GameData.Instance.GetGemsCostForSpeedUp(this._dragonId);
			if (UserState.Instance.Gems < gemsCostForSpeedUp)
			{
				int num = gemsCostForSpeedUp - UserState.Instance.Gems;
				if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EVOLVE_SPEED_UP))
				{
					UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
					PopupFlashOffer.Instance.GemsMissing = gemsCostForSpeedUp - UserState.Instance.Gems;
					PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EVOLVE_SPEED_UP;
				}
				else if (SharedDataDragon.Instance.CanRecommendFacebookConnect() && num <= GameData.Instance.GetFacebookGift().gemsAmount())
				{
					UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
				}
				else
				{
					NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.EVOLVE_SPEED_UP, gemsCostForSpeedUp);
				}
			}
			else
			{
				this._usedSpeedUp = true;
				this.FeedDragon(gemsCostForSpeedUp, GameResourcesManager.ResourceType.GEMS);
				int dragonEvolveTS = UserState.Instance.GetDragonEvolveTS(this._dragonId);
				int time = dragonEvolveTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
				this.StartDragonEvolutionAnimation(time, gemsCostForSpeedUp);
			}
		}
		else if (GameData.Instance.MaxTierDragonEvolution(this._dragonId) && this._globalSpeedUp)
		{
			this.bUC.ReloadButton(this._dragonId);
			PopUpEffectDragonCap popUpEffectDragonCap = UIController.Instance.Push(POPUP_TYPE.CAP_DRAGON, true) as PopUpEffectDragonCap;
			popUpEffectDragonCap.SetDragonId(this._dragonId);
			popUpEffectDragonCap.SetCallbackEvolution(new Action(this.UpdateEvolvingDragonByTime));
		}
		else if (GameData.Instance.MaxTierDragonEvolution(this._dragonId))
		{
			int costByDragon = GameData.Instance.GetCostByDragon(this._dragonId);
			if (UserState.Instance.Gems < costByDragon)
			{
				int num2 = costByDragon - UserState.Instance.Gems;
				if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EVOLVE_SPEED_UP))
				{
					UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER, true);
					PopupFlashOffer.Instance.GemsMissing = costByDragon - UserState.Instance.Gems;
					PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EVOLVE_SPEED_UP;
				}
				else if (SharedDataDragon.Instance.CanRecommendFacebookConnect() && num2 <= GameData.Instance.GetFacebookGift().gemsAmount())
				{
					UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
				}
				else
				{
					NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.EVOLVE_SPEED_UP, costByDragon);
				}
			}
			else
			{
				TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
				this.bUC.ReloadButton(this._dragonId);
				PopUpEffectDragonCap popUpEffectDragonCap2 = UIController.Instance.Push(POPUP_TYPE.CAP_DRAGON, true) as PopUpEffectDragonCap;
				popUpEffectDragonCap2.SetDragonId(this._dragonId);
				popUpEffectDragonCap2.SetCallbackEvolution(new Action(this.UpdateEvolvingDragonByTime));
			}
		}
		else if (UserState.Instance.Coins < coins)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.LEVEL_UP, coins);
		}
		else
		{
			this.dragonCardFlipper.AddFinishCallback(delegate
			{
				this.BuyUpgradeDragon(coins);
			});
			this.statsCardFlipper.FlipTo(ShownObj.A);
			this.dragonCardFlipper.FlipTo(ShownObj.A);
		}
		this.buttonUpgrade.isEnabled = true;
	}

	// Token: 0x060061A6 RID: 24998 RVA: 0x001C6D9C File Offset: 0x001C4F9C
	private void BuyUpgradeDragon(int coins)
	{
		this.dragonCardFlipper.RemoveCallback();
		int currentLevelExperience = this._dragonUser.GetCurrentLevelExperience();
		int nextLevelExperience = this._dragonUser.GetNextLevelExperience();
		int level = this._dragonUser.Level;
		UserState.Instance.AddExperienceToDragon(this._dragonData.Id, false, true, Mathf.CeilToInt((float)this._dragonUser.GetNextLevelExperience() / 2f), "g", coins.ToString(), coins);
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		UserState.Instance.RemoveCoins(coins, true, "Dragon_Upgrade", this._dragonData.Name);
		this.reloadUpgradeCoolDown(false);
		this.FeedDragon(coins, GameResourcesManager.ResourceType.GOLD);
		this.UpdateUpgradeDragon(currentLevelExperience, nextLevelExperience, level);
		MasterAudio.PlaySoundAndForget("EFBuyCoins", 1f, null, 0f, null);
	}

	// Token: 0x060061A7 RID: 24999 RVA: 0x001C6E74 File Offset: 0x001C5074
	private void FeedDragon(int coins, GameResourcesManager.ResourceType type)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE_COINS, Vector3.zero + Vector3.forward, Quaternion.identity, this.buttonParentTransform.GetComponentInChildren<UIPanel>().transform, LayerMask.NameToLayer("GUILevel3"));
		gameObject.transform.localScale = Vector3.one;
		UILabel componentInChildren = gameObject.GetComponentInChildren<UILabel>();
		if (componentInChildren != null)
		{
			componentInChildren.SetText("-" + PrototypeHelper.FormatValueWithPoints(coins), false);
		}
		UISprite componentInChildren2 = gameObject.GetComponentInChildren<UISprite>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.spriteName = GameResourcesManager.GetIconResource(type, 0);
		}
		UnityEngine.Object.Destroy(gameObject, 1f);
	}

	// Token: 0x060061A8 RID: 25000 RVA: 0x001C6F24 File Offset: 0x001C5124
	private void MakeEffectUpgradeDragon()
	{
		this.SetAnimationLevelUpgrade();
	}

	// Token: 0x060061A9 RID: 25001 RVA: 0x001C6F2C File Offset: 0x001C512C
	private void ReloadInfo()
	{
		this._dragonData = GameData.Instance.GetDragonById(this._dragonId);
		this.dragonNameLabel.SetKey(this._dragonData.Name, false);
		this.showDragonLevel();
		this.showDragonSkill();
		this.reloadButtonInfo();
	}

	// Token: 0x060061AA RID: 25002 RVA: 0x001C6F78 File Offset: 0x001C5178
	private void reloadUpgradeCoolDown(bool forceInstantBar)
	{
		if (forceInstantBar)
		{
			Vector3 localScale = this.DragonExpBar.transform.localScale;
			this.DragonExpBar.transform.localScale = localScale;
		}
	}

	// Token: 0x060061AB RID: 25003 RVA: 0x001C6FB0 File Offset: 0x001C51B0
	private void reloadButtonInfo()
	{
		if (UserState.Instance.IsDragonEvolving(this._dragonId))
		{
			this.buttonUpgrade.gameObject.SetActive(true);
			int num = GameData.Instance.NextMaxLevelDragonEvolution(this._dragonId);
			this.maxLevelLabel.SetKey("tid_dragon_upgrade_evolving", false, new string[]
			{
				this._dragonData.Name,
				num.ToString()
			});
		}
		else if (UserState.Instance.IsMaxLevel(this._dragonId))
		{
			this.buttonUpgrade.gameObject.SetActive(false);
			if (!GameData.Instance.MaxTierDragonEvolution(this._dragonId))
			{
				this.maxLevelLabel.SetKey("tid_max_level_reached", false);
			}
			this.fbc.SetStartSize(1f, "GUILevel3");
		}
		else
		{
			this.buttonUpgrade.gameObject.SetActive(true);
			this.buttonUpgradeLabel.SetText(PrototypeHelper.FormatValueWithPoints(Mathf.CeilToInt((float)this._dragonUser.GetNextLevelExperience() / 2f)), false);
			if (!GameData.Instance.MaxTierDragonEvolution(this._dragonId))
			{
				this.maxLevelLabel.SetKey("tid_max_level_x", false, new string[]
				{
					GameData.Instance.GetMaxLevel(this._dragonUser.Id).ToString()
				});
			}
		}
	}

	// Token: 0x060061AC RID: 25004 RVA: 0x001C7114 File Offset: 0x001C5314
	public void ClosePopupButton()
	{
		UIController.Instance.UnlockCamera(true);
		this.OnClose();
	}

	// Token: 0x060061AD RID: 25005 RVA: 0x001C7128 File Offset: 0x001C5328
	private void OnDisable()
	{
		for (int i = 0; i < this._confeti.Count; i++)
		{
			if (this._confeti[i] != null)
			{
				UnityEngine.Object.Destroy(this._confeti[i]);
			}
		}
		for (int j = 0; j < this._particles.Count; j++)
		{
			if (this._particles[j] != null)
			{
				ParticleSystem[] componentsInChildren = this._particles[j].GetComponentsInChildren<ParticleSystem>();
				ParticleManager.Instance.StopParticles(componentsInChildren, true);
			}
		}
		base.OnClose();
	}

	// Token: 0x060061AE RID: 25006 RVA: 0x001C71D0 File Offset: 0x001C53D0
	private void OnDestroy()
	{
		if (this._dragon3D)
		{
			UnityEngine.Object.DestroyImmediate(this._dragon3D);
		}
		if (this._podium)
		{
			UnityEngine.Object.DestroyImmediate(this._podium);
		}
		if (this._particle)
		{
			UnityEngine.Object.DestroyImmediate(this._particle);
		}
	}

	// Token: 0x060061AF RID: 25007 RVA: 0x001C7230 File Offset: 0x001C5430
	private void InitLoading()
	{
		this._isPrefabLoaded = false;
		this._isSkinLoaded = false;
		this.EnableLoading(true);
	}

	// Token: 0x060061B0 RID: 25008 RVA: 0x001C7248 File Offset: 0x001C5448
	private void PrefabLoaded()
	{
		this._isPrefabLoaded = true;
		this.EvaluateLoading();
	}

	// Token: 0x060061B1 RID: 25009 RVA: 0x001C7258 File Offset: 0x001C5458
	private void SkinLoaded()
	{
		this._isSkinLoaded = true;
		this.EvaluateLoading();
	}

	// Token: 0x060061B2 RID: 25010 RVA: 0x001C7268 File Offset: 0x001C5468
	private void EvaluateLoading()
	{
		if (this._isPrefabLoaded && this._isSkinLoaded)
		{
			this.EnableLoading(false);
		}
	}

	// Token: 0x060061B3 RID: 25011 RVA: 0x001C7288 File Offset: 0x001C5488
	private void EnableLoading(bool enable)
	{
		if (this.LoadingSprite != null)
		{
			this.LoadingSprite.SetActive(enable);
		}
	}

	// Token: 0x060061B4 RID: 25012 RVA: 0x001C72A8 File Offset: 0x001C54A8
	private void SetupLoadingDragon()
	{
		if (this._dragon3D != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(this._dragon3D.transform);
			if (componentInChildrenRecursive != null)
			{
				if (componentInChildrenRecursive.IsAssetLoaded)
				{
					this._isPrefabLoaded = true;
					this.EvaluateLoading();
				}
				else
				{
					componentInChildrenRecursive.AssetLoadedEvent += this.PrefabLoaded;
				}
			}
			SkinEffect component = this._dragon3D.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				if (component.IsAssetLoaded)
				{
					this._isSkinLoaded = true;
					this.EvaluateLoading();
				}
				else
				{
					component.AssetLoadedEvent += this.SkinLoaded;
				}
			}
		}
	}

	// Token: 0x060061B5 RID: 25013 RVA: 0x001C7360 File Offset: 0x001C5560
	public void UpChangeDragon()
	{
		int num = GameData.Instance.GetShopOrder(this._dragonId);
		num++;
		num %= GameData.Instance.GetDragonCount();
		int idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(num);
		while (!UserState.Instance.GetDragonsOwned.ContainsKey(idDragonByShopOrder))
		{
			num++;
			num %= GameData.Instance.GetDragonCount();
			idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(num);
		}
		this.ChangeDragon(idDragonByShopOrder);
	}

	// Token: 0x060061B6 RID: 25014 RVA: 0x001C73DC File Offset: 0x001C55DC
	public void DownChangeDragon()
	{
		int num = GameData.Instance.GetShopOrder(this._dragonId);
		num--;
		if (num < 0)
		{
			num = GameData.Instance.GetDragonCount() - 1;
		}
		int idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(num);
		while (!UserState.Instance.GetDragonsOwned.ContainsKey(idDragonByShopOrder))
		{
			num--;
			if (num < 0)
			{
				num = GameData.Instance.GetDragonCount() - 1;
			}
			idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(num);
		}
		this.ChangeDragon(idDragonByShopOrder);
	}

	// Token: 0x060061B7 RID: 25015 RVA: 0x001C7464 File Offset: 0x001C5664
	private void ChangeDragon(int dragonId)
	{
		this._changeDragon = true;
		this.HealthStat.Reset();
		this.AttackDMGStat.Reset();
		SharedDataDragon.Instance.dragonToUpgrade = dragonId;
		NodemapScenesController.Instance.OpenUpgradeDragon();
	}

	// Token: 0x060061B8 RID: 25016 RVA: 0x001C74A4 File Offset: 0x001C56A4
	public override void OnBack()
	{
		NodemapScenesController.Instance.InitScreenUI.OnBack();
	}

	// Token: 0x04005344 RID: 21316
	private const float kTimeProgressBar = 0.175f;

	// Token: 0x04005345 RID: 21317
	public UITexture skillIcon;

	// Token: 0x04005346 RID: 21318
	public UISprite specialAttackIcon;

	// Token: 0x04005347 RID: 21319
	public UpgradeStatController HealthStat;

	// Token: 0x04005348 RID: 21320
	public UpgradeStatController AttackDMGStat;

	// Token: 0x04005349 RID: 21321
	public UILabel levelLabel;

	// Token: 0x0400534A RID: 21322
	public UILabel levelMaxLabel;

	// Token: 0x0400534B RID: 21323
	public UILabel dragonNameLabel;

	// Token: 0x0400534C RID: 21324
	public UILabel maxLevelLabel;

	// Token: 0x0400534D RID: 21325
	public UIButton buttonUpgrade;

	// Token: 0x0400534E RID: 21326
	public UILabel buttonUpgradeLabel;

	// Token: 0x0400534F RID: 21327
	public UILabel buttonUpgradeXPLabel;

	// Token: 0x04005350 RID: 21328
	public UISprite DragonExpBar;

	// Token: 0x04005351 RID: 21329
	public GameObject dragonElement;

	// Token: 0x04005352 RID: 21330
	public GameObject containerDragon;

	// Token: 0x04005353 RID: 21331
	public GameObject LoadingSprite;

	// Token: 0x04005354 RID: 21332
	public Transform buttonParentTransform;

	// Token: 0x04005355 RID: 21333
	public GameObject containerButtons;

	// Token: 0x04005356 RID: 21334
	public UILabel expLabel;

	// Token: 0x04005357 RID: 21335
	public UILabel LabelEvolveTimer;

	// Token: 0x04005358 RID: 21336
	private int _dragonId;

	// Token: 0x04005359 RID: 21337
	private DragonData _dragonData;

	// Token: 0x0400535A RID: 21338
	private DragonUserState _dragonUser;

	// Token: 0x0400535B RID: 21339
	private GameObject _dragon3D;

	// Token: 0x0400535C RID: 21340
	private bool _isPrefabLoaded;

	// Token: 0x0400535D RID: 21341
	private bool _isSkinLoaded;

	// Token: 0x0400535E RID: 21342
	private GameObject _particleUpgradeBar;

	// Token: 0x0400535F RID: 21343
	private GameObject _podium;

	// Token: 0x04005360 RID: 21344
	private GameObject _particle;

	// Token: 0x04005361 RID: 21345
	private bool _firstTime = true;

	// Token: 0x04005362 RID: 21346
	private List<GameObject> _particles = new List<GameObject>();

	// Token: 0x04005363 RID: 21347
	private FillBarController fbc;

	// Token: 0x04005364 RID: 21348
	private ZoomRotateObject zoomRotate;

	// Token: 0x04005365 RID: 21349
	private bool _appearEffectStarDragon;

	// Token: 0x04005366 RID: 21350
	private List<GameObject> _confeti = new List<GameObject>();

	// Token: 0x04005367 RID: 21351
	private int diffLevels;

	// Token: 0x04005368 RID: 21352
	private bool _changeDragon;

	// Token: 0x04005369 RID: 21353
	private bool _usedSpeedUp;

	// Token: 0x0400536A RID: 21354
	private bool _globalSpeedUp;

	// Token: 0x0400536B RID: 21355
	public CardFlipperController dragonCardFlipper;

	// Token: 0x0400536C RID: 21356
	public CardFlipperController statsCardFlipper;

	// Token: 0x0400536D RID: 21357
	public UISprite specialAttackBackIcon;

	// Token: 0x0400536E RID: 21358
	public UILabel attackName;

	// Token: 0x0400536F RID: 21359
	public UILabel attackDescription;

	// Token: 0x04005370 RID: 21360
	public UITexture skillBackIcon;

	// Token: 0x04005371 RID: 21361
	public UILabel skillName;

	// Token: 0x04005372 RID: 21362
	public UILabel skillDescription;

	// Token: 0x04005373 RID: 21363
	public ButtonUpgradeController bUC;

	// Token: 0x04005374 RID: 21364
	public GameObject confeti;

	// Token: 0x04005375 RID: 21365
	public UIGrid starDragonGrid;

	// Token: 0x04005376 RID: 21366
	private bool _isInit;
}
