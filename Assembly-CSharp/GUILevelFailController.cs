using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000A7C RID: 2684
public class GUILevelFailController : MonoBehaviour
{
	// Token: 0x06004EE0 RID: 20192 RVA: 0x0016513C File Offset: 0x0016333C
	private void Start()
	{
		this._heartsGameObject = this.Hearts;
		this._heartsGameObject.SetActive(!GameData.Instance.IsInfiniteLivesEnabled());
		GameObject.Find("GUITutorial").Destroy();
		this.GetRewardData();
		this.TotalCoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Coins), false);
		this.TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems), false);
		MasterAudio.StopAllPlaylists();
		this.ShowElementsLooseScreen();
	}

	// Token: 0x06004EE1 RID: 20193 RVA: 0x001651C4 File Offset: 0x001633C4
	private void OnDestroy()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
	}

	// Token: 0x06004EE2 RID: 20194 RVA: 0x001651D8 File Offset: 0x001633D8
	private void GetRewardData()
	{
		if (UserState.Instance != null && EndLevelInfo.Instance != null)
		{
			this._rewardsData = new RewardsData
			{
				LevelCompletionTime = GameController.instance.GetTime(),
				PlayerCoins = UserState.Instance.Coins,
				CoinsCollectedInLevel = GameController.instance.GetCoins()
			};
		}
		else
		{
			this._rewardsData = new RewardsData();
		}
	}

	// Token: 0x06004EE3 RID: 20195 RVA: 0x00165248 File Offset: 0x00163448
	public IEnumerator onRetryClicked()
	{
		HeartLivesTime heartLivesTime = this._heartsGameObject.GetComponent<HeartLivesTime>();
		GameObject movingLife = heartLivesTime.GetHeartsForFade();
		yield return new WaitForSeconds(this._timeToStartHeartAnimation);
		TweenAlpha.Begin(movingLife, this._timeToFadeHeartPlusAnimation, 1f);
		yield return new WaitForSeconds(this._timeToFadeHeartPlusAnimation);
		float _timeTowait = (this._timeToMoveHeartAnimationWhileScaling <= 0f) ? 0f : Mathf.Min(this._timeToMoveHeartAnimationWhileScaling, this._timeToMoveHeartAnimation);
		iTween.ScaleTo(movingLife, iTween.Hash(new object[]
		{
			"scale",
			this._scaleHeart,
			"time",
			this._timeToMoveHeartAnimation * 0.5f,
			"easetype",
			"linear",
			"looptype",
			"pingPong"
		}));
		yield return new WaitForSeconds(_timeTowait);
		float _finalTimetoMove = this._timeToMoveHeartAnimation - _timeTowait;
		iTween.MoveTo(movingLife, iTween.Hash(new object[]
		{
			"position",
			this.retryButton.transform.position,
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
			particle.transform.ChangeLayerAndChildrens(movingLife.layer);
			particle.transform.localPosition = new Vector3(0f, 0f, -50f);
			particle.transform.localScale = Vector3.one;
			particle.transform.localRotation = Quaternion.identity;
			yield return new WaitForSeconds(0.25f);
		}
		UserState.Instance.LifeLost("Campaign");
		yield return new WaitForSeconds(this._timeToExplodeHeartAnimation + this._waitTimeBeforeChangingScene);
		heartLivesTime.ReleaseHeartsForFade();
		TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name, true);
		yield break;
	}

	// Token: 0x06004EE4 RID: 20196 RVA: 0x00165264 File Offset: 0x00163464
	public void RetryLose()
	{
		SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = false;
		if (UserState.Instance.HasNoLives && !GameData.Instance.IsInfiniteLivesEnabled())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(new Action(this.Exit));
		}
		else
		{
			UIController.Instance.UnRegisterBackButton();
			UIController.Instance.ShowTopBlockScreen();
			this.retryButton.GetComponent<Collider>().enabled = false;
			if (!GameData.Instance.IsInfiniteLivesEnabled())
			{
				if (GameData.Instance.HeartSpentOnFail)
				{
					UserState.Instance.LifeLost("Campaign");
					TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name, true);
				}
				else
				{
					MasterAudio.PlaySoundAndForget("UILifeUsed", 1f, null, 0f, null);
					base.StartCoroutine(this.onRetryClicked());
				}
			}
			else
			{
				TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name, true);
			}
		}
	}

	// Token: 0x06004EE5 RID: 20197 RVA: 0x00165368 File Offset: 0x00163568
	public void Exit()
	{
		Time.timeScale = 1f;
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		TransitionScreenController.GoToInitScreen(false, true);
	}

	// Token: 0x06004EE6 RID: 20198 RVA: 0x001653AC File Offset: 0x001635AC
	public void UpgradeDragon()
	{
		Time.timeScale = 1f;
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		SharedDataDragon.Instance.ShouldOpenDragonUpgradeFromInGame = true;
		SharedDataDragon.Instance.dragonToUpgrade = UserState.Instance.CurrentDragonID;
		TransitionScreenController.GoToInitScreen(false, true);
	}

	// Token: 0x06004EE7 RID: 20199 RVA: 0x00165410 File Offset: 0x00163610
	private void ShowElementsLooseScreen()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.Exit), false);
		}
		GameController.instance.DisableGUI();
		GameController.instance.GameMode.PlayLoseMusic();
		this.retryButton.SetActive(true);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		DragonRequirements dragonRequirements = levelById.DragonRequirements;
		this.buttonUpgrade.gameObject.SetActive(true);
		this.continueButtonGO.SetActive(false);
		this.retrySprite.spriteName = "bt-transparent_50";
		this.retryLabel.color = new Color(0.23529412f, 0.23529412f, 0.23529412f);
		this.retryLabel.effectColor = Color.white;
		int dragonId = dragonOwnedById.Id;
		int num = 0;
		bool flag = OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num);
		float maxHealth;
		float maxAttack;
		if (flag)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(num);
			maxHealth = dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
			maxAttack = dragonById.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById.StartLevel);
			dragonId = num;
		}
		else
		{
			maxHealth = dragonOwnedById.MaxHealth();
			maxAttack = dragonOwnedById.AttackDamage();
		}
		if (PrototypeHelper.DoesDragonComplishRequirement(maxHealth, maxAttack, dragonRequirements))
		{
			this.WhataPittyWidget.gameObject.SetActive(true);
			this.RecommendedLoseWidget.gameObject.SetActive(false);
			this.WhataPittyTexture.mainTexture = (Resources.Load("dl_oops_dragon") as Texture);
			this.labelTip.SetKey(GameController.instance.GameMode.GetTextLoseGUI(), false);
			this.SpriteClock.gameObject.SetActive(GameController.instance.GameMode.DeadByTime());
		}
		else
		{
			this.WhataPittyWidget.gameObject.SetActive(false);
			this.RecommendedLoseWidget.gameObject.SetActive(true);
			this.labelDescStat.SetKey(PrototypeHelper.GetPopupDescriptionGivenRequirement(dragonRequirements), false);
			this.labelYourStat.SetKey(PrototypeHelper.GetYourLabelGivenRequirement(dragonRequirements), false);
			this.labelDragonHealth.SetKey("tid_popup_upgrade_your_dragon_stat", true, new string[]
			{
				PrototypeHelper.FormatValueWithPoints((int)PrototypeHelper.GetCurrentValueRequirement(dragonId, dragonRequirements))
			});
			this.labelRecommendeHealth.SetKey("tid_popup_upgrade_your_dragon_stat", true, new string[]
			{
				dragonRequirements.Value.ToString()
			});
			this.statSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(maxHealth, maxAttack, dragonRequirements, flag);
			this.statSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
			this.statSprite.width = this.statSprite.atlas.GetSprite(this.statSprite.spriteName).width * this.statSprite.height / this.statSprite.atlas.GetSprite(this.statSprite.spriteName).height;
		}
		DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
		UserState.Instance.LevelComplete(this._rewardsData.TotalCoinsEarned, false, false, false, false, (int)this._rewardsData.LevelCompletionTime, GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, EndLevelInfo.Instance.MultiplayerRacePosition, GameController.instance.GameMode.DeadByTime());
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	// Token: 0x06004EE8 RID: 20200 RVA: 0x001657C4 File Offset: 0x001639C4
	private void Update()
	{
		this.TotalCoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Coins), false);
		this.TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems), false);
	}

	// Token: 0x06004EE9 RID: 20201 RVA: 0x00165808 File Offset: 0x00163A08
	public void ContinueButton()
	{
		if (this != null)
		{
			base.StartCoroutine(this.ContinueToRestartPoint());
		}
	}

	// Token: 0x06004EEA RID: 20202 RVA: 0x00165824 File Offset: 0x00163A24
	private IEnumerator ContinueToRestartPoint()
	{
		yield return new WaitForSeconds(0.5f);
		GameController.instance.GameMode.Continue();
		ProxyPlayer playerProxy = IGameController.IGCInstance.PlayerControllerProxyRef;
		DragonCharacterController dragon = playerProxy.GetDragon();
		dragon.GetLifePlayer().Restart();
		GameController.instance.ShowGUIScene();
		IGameController.IGCInstance.JoystickControllerRef.ForceActivateCurrentJoystick();
		if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.HasPowerUpAttack())
		{
			GameController.instance.ForceAttackButton();
		}
		this.TotalGemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems), false);
		GameController.instance.ContinuePlaying(playerProxy);
		yield break;
	}

	// Token: 0x04003E70 RID: 15984
	private const string TID_POPUP_UPGRADE_YOUR_DRAGON_STAT = "tid_popup_upgrade_your_dragon_stat";

	// Token: 0x04003E71 RID: 15985
	public GameObject TopBar;

	// Token: 0x04003E72 RID: 15986
	public GameObject Hearts;

	// Token: 0x04003E73 RID: 15987
	public UILabel TotalCoinsLabel;

	// Token: 0x04003E74 RID: 15988
	public UILabel TotalGemsLabel;

	// Token: 0x04003E75 RID: 15989
	public GameObject retryButton;

	// Token: 0x04003E76 RID: 15990
	public UIButton exitButton;

	// Token: 0x04003E77 RID: 15991
	public UILabel retryLabel;

	// Token: 0x04003E78 RID: 15992
	public UISprite retrySprite;

	// Token: 0x04003E79 RID: 15993
	public UILabel continueButton;

	// Token: 0x04003E7A RID: 15994
	public GameObject continueButtonGO;

	// Token: 0x04003E7B RID: 15995
	public UILabel continueForLabel;

	// Token: 0x04003E7C RID: 15996
	public GameObject labelRefill;

	// Token: 0x04003E7D RID: 15997
	public UILabel labelFailedMain;

	// Token: 0x04003E7E RID: 15998
	public UISprite background;

	// Token: 0x04003E7F RID: 15999
	[HideInInspector]
	public UIButton buttonUpgrade;

	// Token: 0x04003E80 RID: 16000
	public UILabel labelDragonHealth;

	// Token: 0x04003E81 RID: 16001
	public UILabel labelYourStat;

	// Token: 0x04003E82 RID: 16002
	public UILabel labelDescStat;

	// Token: 0x04003E83 RID: 16003
	public UILabel labelRecommendeHealth;

	// Token: 0x04003E84 RID: 16004
	public UISprite statSprite;

	// Token: 0x04003E85 RID: 16005
	public UILabel labelTip;

	// Token: 0x04003E86 RID: 16006
	public UIWidget WhataPittyWidget;

	// Token: 0x04003E87 RID: 16007
	public UITexture WhataPittyTexture;

	// Token: 0x04003E88 RID: 16008
	public UIWidget RecommendedLoseWidget;

	// Token: 0x04003E89 RID: 16009
	public UISprite SpriteClock;

	// Token: 0x04003E8A RID: 16010
	private GameObject _heartsGameObject;

	// Token: 0x04003E8B RID: 16011
	private RewardsData _rewardsData;

	// Token: 0x04003E8C RID: 16012
	private float _waitTimeBeforeChangingScene = 0.4f;

	// Token: 0x04003E8D RID: 16013
	public float _timeToStartHeartAnimation = 0.01f;

	// Token: 0x04003E8E RID: 16014
	public float _timeToFadeHeartPlusAnimation = 0.2f;

	// Token: 0x04003E8F RID: 16015
	public float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	// Token: 0x04003E90 RID: 16016
	public float _timeToMoveHeartAnimation = 0.5f;

	// Token: 0x04003E91 RID: 16017
	public float _timeToExplodeHeartAnimation = 0.3f;

	// Token: 0x04003E92 RID: 16018
	public Vector3 _scaleHeart = new Vector3(3f, 3f, 3f);

	// Token: 0x04003E93 RID: 16019
	public UnityEngine.Object particleToExplodeHeart;
}
