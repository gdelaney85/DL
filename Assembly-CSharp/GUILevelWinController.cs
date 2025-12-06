using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A7D RID: 2685
public class GUILevelWinController : MonoBehaviour
{
	// Token: 0x06004EEC RID: 20204 RVA: 0x00165848 File Offset: 0x00163A48
	private void Start()
	{
		MasterAudio.PlaySoundAndForget("LVLSuccess", 1f, null, 0f, null);
	}

	// Token: 0x06004EED RID: 20205 RVA: 0x00165874 File Offset: 0x00163A74
	private void OnEnable()
	{
		this.cellPrefab.SetActive(false);
		if (!this.ScreenLoaded)
		{
			this._heartsGameObject.SetActive(!GameData.Instance.IsInfiniteLivesEnabled());
			this.background.mainTexture = EndLevelInfo.Instance.GetEndTexture(false);
			GameObject.Find("GUITutorial").Destroy();
			this.GetRewardData();
			this.TotalCoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._rewardsData.PlayerCoins), false);
			this.TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems), false);
			bool asBool = GameData.Instance.GetGlobalByKey("use_share_feature", "0").AsBool;
			this.shareButton.gameObject.SetActive(asBool);
			this.nextButton.gameObject.SetActive(asBool);
			this.nextButtonCentered.gameObject.SetActive(!asBool);
			try
			{
				this.PrepareAndShowWinScreen();
			}
			catch
			{
				Camera camera = UnityEngine.Object.FindObjectOfType<Camera>();
				camera.gameObject.tag = "MainCamera";
				camera.gameObject.AddComponent<AudioListener>();
				this.PrepareAndShowWinScreen();
			}
			if (this.fake)
			{
				this.ScreenLoaded = true;
				return;
			}
			this.ShowRequiredCollectableItemsForLevel();
			this.collectableField.SetActive(this.rewardsGrid.GetChildList().Count > 0);
			this.SendFunnels();
			CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
			if (currentCampaign != null)
			{
				TextureReferenceController.Instance.DownloadTexture(DownloadManager.Instance.GetDefinititionImage(currentCampaign.Image), null, null);
			}
		}
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kEndWinScreen);
		this.SetShareButton();
		this.ScreenLoaded = true;
	}

	// Token: 0x06004EEE RID: 20206 RVA: 0x00165A44 File Offset: 0x00163C44
	private void SetShareButton()
	{
		bool asBool = GameData.Instance.GetViralityGlobalByKey("enable_share_reward_end_node", "false").AsBool;
		this.doubleCoinShare.SetActive(asBool);
		this.singleShare.SetActive(!asBool);
		this.doubleCoinShareBadge.SetActive(false);
		this._shareCoinMultiplier = GameData.Instance.GetViralityGlobalByKey("share_reward_multiplier", "2").AsInt;
		StringBuilder stringBuilder = new StringBuilder("x");
		stringBuilder = stringBuilder.Append(this._shareCoinMultiplier.ToString());
		this.amountShareLabel.SetText(stringBuilder.ToString(), false);
		this.amountShareBadgeLabel.SetText(stringBuilder.ToString(), false);
	}

	// Token: 0x06004EEF RID: 20207 RVA: 0x00165AF4 File Offset: 0x00163CF4
	private void SendFunnels()
	{
		switch (UserState.Instance.CurrentLevel)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel1);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventResultsScreenLevel4);
			break;
		}
	}

	// Token: 0x06004EF0 RID: 20208 RVA: 0x00165B80 File Offset: 0x00163D80
	private void GetRewardData()
	{
		if (this.fake && EndLevelInfo.Instance.GameMode == null)
		{
			EndLevelInfo.Instance.GameMode = new IGameMode();
		}
		if (UserState.Instance != null && EndLevelInfo.Instance != null)
		{
			this._rewardsData = new RewardsData
			{
				LevelCompletionTime = EndLevelInfo.Instance.TimeLevel,
				PlayerCoins = UserState.Instance.Coins,
				CoinsCollectedInLevel = EndLevelInfo.Instance.Coins
			};
		}
		else
		{
			this._rewardsData = new RewardsData();
		}
	}

	// Token: 0x06004EF1 RID: 20209 RVA: 0x00165C20 File Offset: 0x00163E20
	private void SendFunnelNextClicked()
	{
		switch (UserState.Instance.CurrentLevel)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel1Complete);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel2Complete);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel3Complete);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventLevel4Complete);
			break;
		}
	}

	// Token: 0x06004EF2 RID: 20210 RVA: 0x00165CAC File Offset: 0x00163EAC
	private void LoadScreen()
	{
		UIController.Instance.ShowTopBlockScreen();
		int levelId = -1;
		LevelData levelById = GameData.Instance.GetLevelById(GAMEMODE.EPISODE, UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			levelId = levelById.LvlNext;
		}
		string empty = string.Empty;
		if (GameData.Instance.ShowCinematicScene(GameData.Instance.CurrentEpisodeId, levelId, ref empty))
		{
			ServiceLocator.Instance.LoadingManager.LoadLevel(empty);
		}
		else
		{
			ServiceLocator.Instance.LoadInitScreen(false);
		}
	}

	// Token: 0x06004EF3 RID: 20211 RVA: 0x00165D2C File Offset: 0x00163F2C
	public void Next()
	{
		UIController.Instance.UnRegisterBackButton();
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = false;
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			this.SendFunnelNextClicked();
		}
		if (UserState.Instance.IsCurrentCampaignComplete())
		{
			base.gameObject.SetActive(false);
			this.EndEpisodeObj.gameObject.SetActive(true);
		}
		else
		{
			this.LoadScreen();
		}
	}

	// Token: 0x06004EF4 RID: 20212 RVA: 0x00165DB8 File Offset: 0x00163FB8
	public void ShareScreenShot()
	{
		if (this.screenShot == null)
		{
			GameObject prefab = Resources.Load("GUIScreenShot") as GameObject;
			this.screenShot = NGUITools.AddChild(base.transform.parent.gameObject, prefab);
			if (this.screenShot != null)
			{
				this.screenShot.transform.ChangeLayerAndChildrens(DLUIController.GUILayerScreenshot);
			}
		}
		if (this.screenShot != null)
		{
			GUIScreenShot component = this.screenShot.GetComponent<GUIScreenShot>();
			if (component != null)
			{
				LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
				if (levelById != null)
				{
					component.SetActionAfterShare(delegate
					{
						this.AddExtraCoinsAfterShare(this._rewardsData.TotalCoinsEarned);
					});
					component.ComposeAndSaveScreenShot(this.root.gameObject, this.ScreenShotCamera, levelById.lvlworld, levelById.NodeId);
					EventTrackerHelper.ShareScreenShot("Campaign", levelById.lvlworld, levelById.NodeId, 0, false, "Campaign");
				}
			}
		}
	}

	// Token: 0x06004EF5 RID: 20213 RVA: 0x00165EC0 File Offset: 0x001640C0
	public void AddExtraCoinsAfterShare(int coins)
	{
		bool asBool = GameData.Instance.GetViralityGlobalByKey("enable_share_reward_end_node", "false").AsBool;
		int num = this._shareCoinMultiplier - 1;
		if (!asBool || num <= 0)
		{
			return;
		}
		int coins2 = UserState.Instance.Coins;
		UserState.Instance.AddCoins(coins * num, true, true, "ShareReward", "EpisodeShare");
		this.shareButton.gameObject.SetActive(false);
		this.nextButton.gameObject.SetActive(false);
		this.nextButtonCentered.gameObject.SetActive(true);
		this.doubleCoinShareBadge.SetActive(true);
		this.InstantiateDoubledText(this.amountShareBadgeLabel.text);
		EndLevelCoreographer component = base.gameObject.GetComponent<EndLevelCoreographer>();
		if (component)
		{
			component.CountMoreMoney(coins, coins * this._shareCoinMultiplier, coins2, UserState.Instance.Coins);
		}
	}

	// Token: 0x06004EF6 RID: 20214 RVA: 0x00165FA4 File Offset: 0x001641A4
	private void InstantiateDoubledText(string text)
	{
		GameObject gameObject = NGUITools.AddChild(this.CollectedCoinsLabel.gameObject, Resources.Load("PanelFeedDoubleReward") as GameObject);
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.GetComponentInChildren<UILabel>().SetText(text, false);
	}

	// Token: 0x06004EF7 RID: 20215 RVA: 0x00166004 File Offset: 0x00164204
	public void Exit()
	{
		Time.timeScale = 1f;
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		TransitionScreenController.GoToInitScreen(false, true);
	}

	// Token: 0x06004EF8 RID: 20216 RVA: 0x00166048 File Offset: 0x00164248
	private void SetDragonScroll()
	{
		this.scrollView = this.grid.transform.parent.GetComponent<UIScrollView>();
		foreach (object obj in this.grid.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject != this.cellPrefab)
			{
				NGUITools.DestroyImmediate(transform.gameObject);
			}
		}
		this.grid.Reposition();
		this.scrollView.ResetPosition();
		Dictionary<int, GamePlayDragonData> usedDragonIDs = EndLevelInfo.Instance.UsedDragonIDs;
		List<int> list = new List<int>(usedDragonIDs.Keys);
		if (list.Count == 0)
		{
			Debug.LogError("ERROR: at least must have 1 dragon");
		}
		if (this.fake)
		{
			list.Add(0);
			list.Add(1);
			list.Add(2);
			list.Add(3);
		}
		list.Remove(UserState.Instance.CurrentDragonID);
		if (this.fake)
		{
			this.bigDragon.GetComponent<DragonExperienceCellController>().SetFakeInitInfo(0);
		}
		else
		{
			this.bigDragon.GetComponent<DragonExperienceCellController>().SetInitInfo(UserState.Instance.CurrentDragonID);
		}
		int num = 0;
		while (num < 3 && num < list.Count)
		{
			int num2 = list[num];
			GameObject gameObject = this.bigDragon;
			if (num2 != UserState.Instance.CurrentDragonID)
			{
				gameObject = NGUITools.AddChild(this.grid.gameObject, this.cellPrefab);
				gameObject.SetActive(true);
			}
			gameObject.transform.localPosition = new Vector3((float)(num * 100), 0f, 0f);
			if (this.fake)
			{
				gameObject.GetComponent<DragonExperienceCellController>().SetFakeInitInfo(list[num]);
			}
			else
			{
				gameObject.GetComponent<DragonExperienceCellController>().SetInitInfo(num2);
			}
			this.grid.repositionNow = true;
			this.grid.Reposition();
			this.scrollView.ResetPosition();
			num++;
		}
		if (list.Count > 0)
		{
			this.dragonCardBig.alpha = 1f;
			this.dragonCardSmall.alpha = 0.05f;
		}
		else
		{
			this.dragonCardBig.enabled = false;
			this.dragonCardSmall.alpha = 1f;
		}
	}

	// Token: 0x06004EF9 RID: 20217 RVA: 0x001662D4 File Offset: 0x001644D4
	public void XpAnimation()
	{
		if (this.fake)
		{
			int dragonId = this.bigDragon.GetComponent<DragonExperienceCellController>().GetDragonId();
			if (!UserState.Instance.GetDragonOwnedById(dragonId).MaxLevel)
			{
				this.bigDragon.GetComponent<DragonExperienceCellController>().InitFakeAnimation();
			}
			foreach (object obj in this.grid.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.gameObject.activeInHierarchy)
				{
					dragonId = transform.gameObject.GetComponent<DragonExperienceCellController>().GetDragonId();
					if (!UserState.Instance.GetDragonOwnedById(dragonId).MaxLevel)
					{
						transform.gameObject.GetComponent<DragonExperienceCellController>().InitFakeAnimation();
					}
				}
			}
		}
		else
		{
			int dragonId2 = this.bigDragon.GetComponent<DragonExperienceCellController>().GetDragonId();
			if (!UserState.Instance.GetDragonOwnedById(dragonId2).MaxLevel)
			{
				this.bigDragon.GetComponent<DragonExperienceCellController>().InitAnimation();
			}
			foreach (object obj2 in this.grid.transform)
			{
				Transform transform2 = (Transform)obj2;
				if (transform2.gameObject.activeInHierarchy)
				{
					dragonId2 = transform2.gameObject.GetComponent<DragonExperienceCellController>().GetDragonId();
					if (!UserState.Instance.GetDragonOwnedById(dragonId2).MaxLevel)
					{
						transform2.gameObject.GetComponent<DragonExperienceCellController>().InitAnimation();
					}
				}
			}
		}
	}

	// Token: 0x06004EFA RID: 20218 RVA: 0x001664B4 File Offset: 0x001646B4
	private void PrepareAndShowWinScreen()
	{
		this.SetDragonScroll();
		this.CollectedCoinsLabel.SetText("0", false);
		if (this.fake)
		{
			return;
		}
		DLTrackerHelper.StageCompletedDragons(EndLevelInfo.Instance.UsedDragonIDs);
		bool flag = UserState.Instance.LevelComplete(this._rewardsData.TotalCoinsEarned, true, false, false, false, (int)this._rewardsData.LevelCompletionTime, EndLevelInfo.Instance.DragonsUsed, EndLevelInfo.Instance.SkinsUsed, EndLevelInfo.Instance.EnemyKilled, EndLevelInfo.Instance.EnemyDamageAmount, EndLevelInfo.Instance.ItemPicked, EndLevelInfo.Instance.ItempPotionHpPicked, EndLevelInfo.Instance.PiecesLost, EndLevelInfo.Instance.CurrentLife, EndLevelInfo.Instance.LifePicked, EndLevelInfo.Instance.collectedItemsGenericCatched, EndLevelInfo.Instance.MultiplayerRacePosition, false);
		HttpConnectionManager.Instance.UpdateCoinsScore(UserState.Instance.ScoreCoins);
		if (flag && !UserState.Instance.IsCampaignComplete)
		{
			SharedDataDragon.Instance.HasMoveOn = true;
		}
		SharedDataDragon.Instance.OpenPopupAfterEvent(true);
	}

	// Token: 0x06004EFB RID: 20219 RVA: 0x001665C8 File Offset: 0x001647C8
	public void GetCoinsCollected(int startValue, int endValue, float waitSeconds, float animTime)
	{
		if (endValue - startValue > 0)
		{
			this.AnimateLabelValue(this.TotalCoinsLabel, startValue, endValue, animTime, false);
		}
	}

	// Token: 0x06004EFC RID: 20220 RVA: 0x001665E4 File Offset: 0x001647E4
	public void GetGemsCollected(RewardsData rewardsData, float waitSeconds, float animTime)
	{
		if (rewardsData.GemsCollected > 0)
		{
			this.AnimateLabelValue(this.TotalGemsLabel, UserState.Instance.Gems - rewardsData.GemsCollected, UserState.Instance.Gems, animTime, false);
		}
	}

	// Token: 0x06004EFD RID: 20221 RVA: 0x00166628 File Offset: 0x00164828
	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
		yield break;
	}

	// Token: 0x06004EFE RID: 20222 RVA: 0x00166658 File Offset: 0x00164858
	private void AnimateLabelValue(UILabel label, int startValue, int endValue, float durationTime, bool starsCount = true)
	{
		this.AnimateLabelValue(label, startValue, endValue, durationTime, 0f, starsCount);
	}

	// Token: 0x06004EFF RID: 20223 RVA: 0x0016666C File Offset: 0x0016486C
	private void AnimateLabelValue(UILabel label, int startValue, int endValue, float durationTime, float delay, bool starsCount = true)
	{
		base.StartCoroutine(this.WaitAndDoAction(delay, delegate
		{
			this.StartCoroutine(this.CoAnimateLabelValue(label, startValue, endValue, durationTime, starsCount));
		}));
	}

	// Token: 0x06004F00 RID: 20224 RVA: 0x001666C8 File Offset: 0x001648C8
	private IEnumerator CoAnimateLabelValue(UILabel label, int startValue, int endValue, float durationTime, bool starsCount = true)
	{
		label.SetText(PrototypeHelper.FormatValueWithPoints(startValue), false);
		for (float t = 0f; t <= durationTime + 0.1f; t += Time.deltaTime)
		{
			if (t > durationTime)
			{
				t = durationTime;
			}
			int newValue = Mathf.CeilToInt(Mathf.Lerp((float)startValue, (float)endValue, t / durationTime));
			label.SetText(PrototypeHelper.FormatValueWithPoints(newValue), false);
			yield return null;
		}
		label.SetText(PrototypeHelper.FormatValueWithPoints(endValue), false);
		yield break;
	}

	// Token: 0x06004F01 RID: 20225 RVA: 0x00166718 File Offset: 0x00164918
	private void SetInfoToObj(GameObject obj, int maxItems, int amountItems)
	{
		if (maxItems > 0)
		{
			obj.GetComponentInChildren<UILabel>().SetText(amountItems + "/" + maxItems, false);
		}
		else
		{
			NGUITools.Destroy(obj);
		}
	}

	// Token: 0x06004F02 RID: 20226 RVA: 0x0016675C File Offset: 0x0016495C
	private void ShowRequiredCollectableItemsForLevel()
	{
		int currentLevel = UserState.Instance.CurrentLevel;
		this.SetInfoToObj(this.GemsPicked, GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, currentLevel), UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.GEMS, currentLevel));
		this.SetInfoToObj(this.RedCrystalsPicked, GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, currentLevel), UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.RED_CRYSTAL, currentLevel));
		this.SetInfoToObj(this.KeysPicked, GameData.Instance.GetAllSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, currentLevel), UserState.Instance.GetAllPickedSpawnResourcesInLevelByTypeAndLevelId(GameResourcesManager.ResourceType.KEY, currentLevel));
		this.rewardsGrid.Reposition();
	}

	// Token: 0x06004F03 RID: 20227 RVA: 0x001667F0 File Offset: 0x001649F0
	private void OnDestroy()
	{
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.Clear();
		}
		Texture mainTexture = this.background.mainTexture;
		this.background.mainTexture = null;
		if (mainTexture != null)
		{
			UnityEngine.Object.Destroy(mainTexture);
		}
	}

	// Token: 0x04003E94 RID: 16020
	public UIRoot root;

	// Token: 0x04003E95 RID: 16021
	public UITexture background;

	// Token: 0x04003E96 RID: 16022
	public UILabel TotalCoinsLabel;

	// Token: 0x04003E97 RID: 16023
	public UILabel TotalGemsLabel;

	// Token: 0x04003E98 RID: 16024
	public UILabel CollectedCoinsLabel;

	// Token: 0x04003E99 RID: 16025
	public UIButton nextButton;

	// Token: 0x04003E9A RID: 16026
	public UIButton nextButtonCentered;

	// Token: 0x04003E9B RID: 16027
	public UIButton shareButton;

	// Token: 0x04003E9C RID: 16028
	public GameObject doubleCoinShare;

	// Token: 0x04003E9D RID: 16029
	public UILabel amountShareLabel;

	// Token: 0x04003E9E RID: 16030
	public GameObject singleShare;

	// Token: 0x04003E9F RID: 16031
	public GameObject doubleCoinShareBadge;

	// Token: 0x04003EA0 RID: 16032
	public UILabel amountShareBadgeLabel;

	// Token: 0x04003EA1 RID: 16033
	public Camera UICamera;

	// Token: 0x04003EA2 RID: 16034
	public GameObject _heartsGameObject;

	// Token: 0x04003EA3 RID: 16035
	public RewardsData _rewardsData;

	// Token: 0x04003EA4 RID: 16036
	public UIGrid grid;

	// Token: 0x04003EA5 RID: 16037
	public GameObject cellPrefab;

	// Token: 0x04003EA6 RID: 16038
	public GameObject bigDragon;

	// Token: 0x04003EA7 RID: 16039
	public GameObject collectablesObj;

	// Token: 0x04003EA8 RID: 16040
	public GameObject experienceObj;

	// Token: 0x04003EA9 RID: 16041
	public GUIUnlockEPISODE EndEpisodeObj;

	// Token: 0x04003EAA RID: 16042
	public GameObject GemsPicked;

	// Token: 0x04003EAB RID: 16043
	public GameObject RedCrystalsPicked;

	// Token: 0x04003EAC RID: 16044
	public GameObject KeysPicked;

	// Token: 0x04003EAD RID: 16045
	public UISprite dragonCardBig;

	// Token: 0x04003EAE RID: 16046
	public UISprite dragonCardSmall;

	// Token: 0x04003EAF RID: 16047
	public UIGrid rewardsGrid;

	// Token: 0x04003EB0 RID: 16048
	public UIWidget ButtonContainer;

	// Token: 0x04003EB1 RID: 16049
	public bool fake;

	// Token: 0x04003EB2 RID: 16050
	public Camera ScreenShotCamera;

	// Token: 0x04003EB3 RID: 16051
	public GameObject collectableField;

	// Token: 0x04003EB4 RID: 16052
	[HideInInspector]
	public bool ScreenLoaded;

	// Token: 0x04003EB5 RID: 16053
	private UIScrollView scrollView;

	// Token: 0x04003EB6 RID: 16054
	private GameObject screenShot;

	// Token: 0x04003EB7 RID: 16055
	private int _shareCoinMultiplier;
}
