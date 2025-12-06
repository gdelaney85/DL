using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000D31 RID: 3377
public class PopupUpgradeYourDragon : ViewController
{
	// Token: 0x0600643C RID: 25660 RVA: 0x001D7638 File Offset: 0x001D5838
	public static PopupUpgradeYourDragon Create()
	{
		GameObject original = Resources.Load("Popups/PopupUpgradeYourDragon") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopupUpgradeYourDragon component = gameObject.GetComponent<PopupUpgradeYourDragon>();
		component.Init();
		return component;
	}

	// Token: 0x0600643D RID: 25661 RVA: 0x001D766C File Offset: 0x001D586C
	public override void Init()
	{
		base.Init();
		NodeMapController nodeMapController = SharedDataDragon.Instance.nodeMapController;
		this._currentLevel = nodeMapController.GetClickedLevel();
		LevelData levelById = GameData.Instance.GetLevelById(this._currentLevel);
		this.recommendRequiredLabel.SetKey((!levelById.DragonRequirements.IsStatRequirementMandatory()) ? "Recommended" : "tid_popupplay_required", false);
		if (levelById.DragonRequirements.IsStatRequirementMandatory())
		{
			this.recommendRequiredLabel.color = Color.red;
			this.recommendRequiredLabel.effectColor = Color.white;
			this.recommendRequiredLabel.applyGradient = false;
		}
		this.labelDescription.SetKey(PrototypeHelper.GetPopupDescriptionGivenRequirement(levelById.DragonRequirements), false);
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		this.labelDragonHealth.SetKey("tid_popup_upgrade_your_dragon_stat", false, new string[]
		{
			PrototypeHelper.FormatValueWithPoints((int)PrototypeHelper.GetCurrentValueRequirement(dragonOwnedById, levelById.DragonRequirements))
		});
		this.labelRecommendeHealth.SetKey("tid_popup_upgrade_your_dragon_stat", false, new string[]
		{
			levelById.DragonRequirements.Value.ToString()
		});
		this.labelDragonStat.SetKey(PrototypeHelper.GetYourLabelGivenRequirement(levelById.DragonRequirements), false);
		this.statSprite.gameObject.SetActive(true);
		this.levelDragon.gameObject.SetActive(false);
		this.statSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(levelById.DragonRequirements, dragonOwnedById, false);
		this.statSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
		this.statSprite.width = this.statSprite.atlas.GetSprite(this.statSprite.spriteName).width * this.statSprite.height / this.statSprite.atlas.GetSprite(this.statSprite.spriteName).height;
		this.playButton.SetActive(!levelById.DragonRequirements.IsStatRequirementMandatory());
		this.upgradeButton.SetActive(!levelById.DragonRequirements.IsStatRequirementMandatory());
		this.upgradeCenteredButton.SetActive(levelById.DragonRequirements.IsStatRequirementMandatory());
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpUpgradeYourDragon, true);
	}

	// Token: 0x0600643E RID: 25662 RVA: 0x001D78A8 File Offset: 0x001D5AA8
	public void ClickButtonPlay()
	{
		SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = false;
		if (!UserState.Instance.OnPlayLevel(this._currentLevel))
		{
			return;
		}
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			return;
		}
		this.LoadLevel();
	}

	// Token: 0x0600643F RID: 25663 RVA: 0x001D78FC File Offset: 0x001D5AFC
	private void LoadLevel()
	{
		base.updateColliders(false, null);
		string levelName = GameData.Instance.GetLevelById(this._currentLevel).SceneName;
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
		UserState.Instance.LoadingLevel(this._currentLevel);
		SharedDataDragon.Instance.ShowItemsInSpecificLevel = false;
		ServiceLocator.Instance.SocialPictureReference.ClearTextures();
	}

	// Token: 0x06006440 RID: 25664 RVA: 0x001D79A4 File Offset: 0x001D5BA4
	public void OpenUpgradeDragon()
	{
		UIController.Instance.PopUntil(POPUP_TYPE.BASE);
		SharedDataDragon.Instance.OpenPopupPlayOnBack = true;
		SharedDataDragon.Instance.dragonToUpgrade = UserState.Instance.CurrentDragonID;
		NodemapScenesController.Instance.OpenUpgradeDragon();
		EventTrackerHelper.PopupAction("upgrade");
	}

	// Token: 0x06006441 RID: 25665 RVA: 0x001D79F0 File Offset: 0x001D5BF0
	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
		yield break;
	}

	// Token: 0x06006442 RID: 25666 RVA: 0x001D7A20 File Offset: 0x001D5C20
	public override void ReloadData()
	{
	}

	// Token: 0x06006443 RID: 25667 RVA: 0x001D7A24 File Offset: 0x001D5C24
	public void OnEnable()
	{
	}

	// Token: 0x06006444 RID: 25668 RVA: 0x001D7A28 File Offset: 0x001D5C28
	public override void OnClose()
	{
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		EventTrackerHelper.PopupAction("close");
		base.OnClose();
	}

	// Token: 0x040055F6 RID: 22006
	public GameObject Hearts;

	// Token: 0x040055F7 RID: 22007
	public UILabel labelPlay;

	// Token: 0x040055F8 RID: 22008
	public UILabel labelDragonHealth;

	// Token: 0x040055F9 RID: 22009
	public UILabel labelRecommendeHealth;

	// Token: 0x040055FA RID: 22010
	public UILabel labelDescription;

	// Token: 0x040055FB RID: 22011
	public UILabel labelDragonStat;

	// Token: 0x040055FC RID: 22012
	public UILabel recommendRequiredLabel;

	// Token: 0x040055FD RID: 22013
	public UISprite statSprite;

	// Token: 0x040055FE RID: 22014
	public GameObject playButton;

	// Token: 0x040055FF RID: 22015
	public GameObject upgradeButton;

	// Token: 0x04005600 RID: 22016
	public GameObject upgradeCenteredButton;

	// Token: 0x04005601 RID: 22017
	public UILabel levelDragon;

	// Token: 0x04005602 RID: 22018
	private int _currentLevel;
}
