using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A7F RID: 2687
public class GUIMain : MonoBehaviour
{
	// Token: 0x170008F2 RID: 2290
	// (get) Token: 0x06004F06 RID: 20230 RVA: 0x00166864 File Offset: 0x00164A64
	public bool BossActivated
	{
		get
		{
			return this._bossActivated;
		}
	}

	// Token: 0x06004F07 RID: 20231 RVA: 0x0016686C File Offset: 0x00164A6C
	private void Awake()
	{
		GUIMain.Instance = this;
	}

	// Token: 0x06004F08 RID: 20232 RVA: 0x00166874 File Offset: 0x00164A74
	private void OnDestroy()
	{
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, new Action(this.PressMenu));
		GUIMain.Instance = null;
	}

	// Token: 0x06004F09 RID: 20233 RVA: 0x001668A4 File Offset: 0x00164AA4
	private void Start()
	{
		this.Reset();
	}

	// Token: 0x06004F0A RID: 20234 RVA: 0x001668AC File Offset: 0x00164AAC
	public void Reset()
	{
		this.NormalHeartLifeGame = false;
		this._paused = false;
		this._gameType = IGameMode.GameModeType.NORMAL;
		this._canShowNextMessage = true;
		this._coins = 0;
		this._bossActivated = false;
		this.ResetTimeCounter();
		this.ResetFadePanel();
		if (this._dragonFrameCollider == null)
		{
			this._dragonFrameCollider = this.DragonFrame.GetComponent<BoxCollider>();
		}
		this.CoinCounterLabel.SetText("0", false);
		for (int i = 0; i < this.InfoBooster.Length; i++)
		{
			if (this.InfoBooster[i] != null)
			{
				this.InfoBooster[i].gameObject.SetActive(false);
				this.InfoBooster[i].alpha = 0f;
			}
		}
		this.ItemsButton.gameObject.SetActive(true);
		this.LifeDragon.gameObject.SetActive(true);
		this.EnergyDragon.gameObject.SetActive(true);
		this.ContainerCoins.SetActive(true);
		this.bic.gameObject.SetActive(true);
		this.bic.Reset();
		this.ContainerBaseUI.SetActive(true);
		this.ContainerMultiplayer.SetActive(false);
		this.ContainerRace.SetActive(false);
		this.HighsScoreWidget.gameObject.SetActive(false);
		this.PassivePowerupContainer.gameObject.SetActive(false);
		this.CannotChangeDragonWidget.gameObject.SetActive(false);
		this.EnableInfoHiddenRoom(false);
		this.EnableInfoCountDownHiddenRoom(false);
		if (this._dragonFrameCollider != null)
		{
			this._dragonFrameCollider.enabled = true;
		}
		this.ItemsVisualContainer.Reset();
		this.ItemsGenericVisualContainer.Reset();
		if (!GameController.instance)
		{
			return;
		}
		TutorialController exists = UnityEngine.Object.FindObjectOfType<TutorialController>();
		if (exists && UserState.Instance.CurrentLevel == 1)
		{
			this.ItemsButton.gameObject.SetActive(false);
		}
		if (GameController.instance.GameMode != null)
		{
			this._gameType = GameController.instance.GameMode.GetGameMode();
			this.NormalHeartLifeGame = true;
		}
		switch (this._gameType)
		{
		case IGameMode.GameModeType.RACE:
			this.ContainerRace.SetActive(true);
			this.RaceFirstPosition.SetKey("FirstPosition", false);
			this.RaceSecondPosition.SetKey("SecondPosition", false);
			this.RaceMetersDistance.SetKey("tid_race_meters_distance", false, new string[]
			{
				"0"
			});
			break;
		case IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE:
			this.ContainerBaseUI.SetActive(false);
			this.ContainerMultiplayer.SetActive(true);
			break;
		case IGameMode.GameModeType.MICROLEVEL:
			if (this.HighsScoreWidget != null)
			{
				this.HighsScoreWidget.gameObject.SetActive(true);
			}
			if (this._dragonFrameCollider != null)
			{
				this._dragonFrameCollider.enabled = false;
			}
			this.LifeDragon.gameObject.SetActive(false);
			this.EnergyDragon.gameObject.SetActive(false);
			this.ContainerCoins.SetActive(false);
			this.bic.gameObject.SetActive(false);
			break;
		}
		this._coins = 0;
		this.UpdateDragon(UserState.Instance.CurrentDragonID);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null && levelById.DragonRequirements != null && levelById.DragonRequirements.IsDragonRequirement())
		{
			this.ChangeDragonButtonSoundOnClick.Sound = ButtonSoundOnClick.ButtonSound.UICloseButton;
		}
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, new Action(this.PressMenu));
	}

	// Token: 0x06004F0B RID: 20235 RVA: 0x00166C64 File Offset: 0x00164E64
	public void ResetTimeCounter()
	{
		this.ShowLevelTimer(false);
		this._activatedHurryUp = false;
		this.LevelTimer.Clear();
		this.LevelTimer.color = Color.white;
		this.LevelTimer.transform.localScale = Vector3.one;
	}

	// Token: 0x06004F0C RID: 20236 RVA: 0x00166CB0 File Offset: 0x00164EB0
	public void ResetFadePanel()
	{
		this.SpriteFadePanel.alpha = 0f;
		this.SpriteFade.enabled = false;
		TweenAlpha component = this.SpriteFadePanel.GetComponent<TweenAlpha>();
		if (component != null)
		{
			component.onFinished.Clear();
		}
	}

	// Token: 0x06004F0D RID: 20237 RVA: 0x00166CFC File Offset: 0x00164EFC
	public void UpdateDragon(int id)
	{
		int dragonId = 0;
		int skinId = 0;
		if (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref dragonId))
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(id);
			dragonId = dragonOwnedById.Id;
			skinId = dragonOwnedById.SelectedSkin;
		}
		this.dragonBookController.SetSkinDragon(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, skinId));
	}

	// Token: 0x06004F0E RID: 20238 RVA: 0x00166D54 File Offset: 0x00164F54
	public void UpdateDragonSkin(SkinsDragon sd)
	{
		this.dragonBookController.SetSkinDragon(sd);
	}

	// Token: 0x06004F0F RID: 20239 RVA: 0x00166D64 File Offset: 0x00164F64
	public void PressMenu()
	{
		if (!this._paused)
		{
			this.Pause();
			ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, new Action(this.PressMenu));
			ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpPause, true);
		}
	}

	// Token: 0x06004F10 RID: 20240 RVA: 0x00166DB4 File Offset: 0x00164FB4
	private void StopMovingElementsToGUI(bool stop)
	{
		GameController.instance.GameMode.HideElementsToGUI(stop);
	}

	// Token: 0x06004F11 RID: 20241 RVA: 0x00166DC8 File Offset: 0x00164FC8
	private void PauseTweens(bool pause)
	{
		if (pause)
		{
			iTween.Pause(base.gameObject, true);
		}
		else
		{
			iTween.Resume(base.gameObject, true);
		}
	}

	// Token: 0x06004F12 RID: 20242 RVA: 0x00166DF0 File Offset: 0x00164FF0
	public void HighScoreCoinsUpdate(int total)
	{
		this.HighsScoreWidget.SetCoins(total);
		this.HighsScoreWidget.SetCoinRemaining();
	}

	// Token: 0x06004F13 RID: 20243 RVA: 0x00166E0C File Offset: 0x0016500C
	public void SetTimeLeft(float time)
	{
		this.MultiplayerCurrentTime.SetText(PrototypeHelper.FormatTimeMinSec(time), false);
	}

	// Token: 0x06004F14 RID: 20244 RVA: 0x00166E20 File Offset: 0x00165020
	public void Pause()
	{
		if (IGameController.IGCInstance != null && SharedDataDragon.Instance != null)
		{
			if (!SharedDataDragon.Instance.CanOpenPopUpPause)
			{
				return;
			}
			if (this._paused || TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) || this.CanBlockedByDead(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon()))
			{
				return;
			}
			this.PauseGameWithPopup(true, true, POPUP_TYPE.PAUSE);
		}
	}

	// Token: 0x06004F15 RID: 20245 RVA: 0x00166E98 File Offset: 0x00165098
	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			this.Pause();
		}
	}

	// Token: 0x06004F16 RID: 20246 RVA: 0x00166EA8 File Offset: 0x001650A8
	public void DoFlash()
	{
		this.Flash.gameObject.SetActive(true);
		TweenAlpha tweenAlpha = this.Flash.gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 0f;
		tweenAlpha.to = 1f;
		tweenAlpha.SetOnFinished(new EventDelegate.Callback(this.OnFadeOut));
		tweenAlpha.duration = 0.1f;
	}

	// Token: 0x06004F17 RID: 20247 RVA: 0x00166F0C File Offset: 0x0016510C
	private void OnFadeOut()
	{
		UnityEngine.Object.DestroyImmediate(this.Flash.GetComponent<TweenAlpha>());
		TweenAlpha tweenAlpha = this.Flash.gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.SetOnFinished(new EventDelegate.Callback(this.OnDisableFlash));
		tweenAlpha.duration = 0.1f;
	}

	// Token: 0x06004F18 RID: 20248 RVA: 0x00166F70 File Offset: 0x00165170
	private void OnDisableFlash()
	{
		this.Flash.gameObject.SetActive(false);
		UnityEngine.Object.Destroy(this.Flash.GetComponent<TweenAlpha>());
	}

	// Token: 0x06004F19 RID: 20249 RVA: 0x00166F94 File Offset: 0x00165194
	public void EnableKinematic(bool changeParent = false)
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.LockBackButton();
		}
		GameController.instance.ApplyTimeCounter = false;
		Vector3 vector = Vector3.up * (float)this.blackTop.height;
		this.ItemsButton.gameObject.SetActive(false);
		this.LevelTimer.gameObject.SetActive(false);
		this.blackTop.gameObject.SetActive(true);
		this.blackDown.gameObject.SetActive(true);
		iTween.MoveTo(this.blackTop.gameObject, iTween.Hash(new object[]
		{
			"position",
			-vector,
			"islocal",
			true,
			"time",
			0.5f
		}));
		iTween.MoveTo(this.blackDown.gameObject, iTween.Hash(new object[]
		{
			"position",
			vector,
			"islocal",
			true,
			"time",
			0.5f
		}));
		if (changeParent)
		{
			GameObject gameObject = new GameObject("DialogPanel");
			gameObject.AddComponent<UIPanel>();
			gameObject.transform.SetParent(this.blackTop.transform.parent.parent);
			this.blackTop.transform.parent.SetParent(gameObject.transform);
			this.blackDown.transform.parent.SetParent(gameObject.transform);
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel9"));
		}
	}

	// Token: 0x06004F1A RID: 20250 RVA: 0x00167150 File Offset: 0x00165350
	public void DisableKinematic(bool changeParent = false)
	{
		this.ItemsButton.gameObject.SetActive(true);
		this.LevelTimer.gameObject.SetActive(!this._bossActivated);
		iTween.MoveTo(this.blackTop.gameObject, iTween.Hash(new object[]
		{
			"position",
			Vector3.zero,
			"islocal",
			true,
			"time",
			0.5f
		}));
		iTween.MoveTo(this.blackDown.gameObject, iTween.Hash(new object[]
		{
			"position",
			Vector3.zero,
			"islocal",
			true,
			"time",
			0.5f,
			"oncomplete",
			"DisableKinematicBars",
			"oncompletetarget",
			base.gameObject
		}));
		if (changeParent)
		{
			Transform parent = this.blackTop.transform.parent.parent;
			if (parent.name.Contains("Dialog"))
			{
				this.blackTop.transform.parent.SetParent(parent.transform.parent);
				this.blackDown.transform.parent.SetParent(parent.transform.parent);
				UnityEngine.Object.Destroy(parent.gameObject);
			}
		}
		GameController.instance.ApplyTimeCounter = !this._bossActivated;
		if (UIController.Instance != null)
		{
			UIController.Instance.UnLockBackButton();
		}
	}

	// Token: 0x06004F1B RID: 20251 RVA: 0x00167300 File Offset: 0x00165500
	private void DisableKinematicBars()
	{
		this.blackTop.gameObject.SetActive(false);
		this.blackDown.gameObject.SetActive(false);
	}

	// Token: 0x06004F1C RID: 20252 RVA: 0x00167330 File Offset: 0x00165530
	public void PauseGameWithPopup(bool pause, bool disableInputDragon, POPUP_TYPE popup = POPUP_TYPE.BASE)
	{
		this._paused = pause;
		if (disableInputDragon)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInputInAction = this._paused;
		}
		if (this._paused)
		{
			GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick(false);
			this.StopMovingElementsToGUI(true);
			this.PauseTweens(true);
			if (popup != POPUP_TYPE.BASE)
			{
				UIController.Instance.Push(popup, true);
			}
			if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
			{
				Time.timeScale = 0f;
				if (UIController.Instance != null)
				{
					UIController.Instance.RegisterBackButtonToUIController();
				}
			}
		}
		else
		{
			GameController.instance.JoystickControllerRef.ActivateCurrentJoystick(false);
			this.StopMovingElementsToGUI(false);
			this.PauseTweens(false);
			Time.timeScale = 1f;
			if (UIController.Instance != null)
			{
				UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.Pause), true);
			}
		}
		this.EnableGUIMain(!this._paused);
	}

	// Token: 0x06004F1D RID: 20253 RVA: 0x0016743C File Offset: 0x0016563C
	private void AnimateCountDown()
	{
	}

	// Token: 0x06004F1E RID: 20254 RVA: 0x00167440 File Offset: 0x00165640
	public void SetPassivePowerupUIEnabled(bool isEnabled)
	{
		this.PassivePowerupContainer.enabled = isEnabled;
		this.PassivePowerupContainer.gameObject.SetActive(isEnabled);
	}

	// Token: 0x06004F1F RID: 20255 RVA: 0x00167460 File Offset: 0x00165660
	public void SetRacePosition(bool first)
	{
		if (first)
		{
			iTween.ScaleTo(this.RaceFirstPosition.gameObject, iTween.Hash(new object[]
			{
				"scale",
				Vector3.one,
				"isLocal",
				true,
				"time",
				0.3f,
				"easetype",
				"easeOutCubic"
			}));
			iTween.ScaleTo(this.RaceSecondPosition.gameObject, iTween.Hash(new object[]
			{
				"scale",
				Vector3.zero,
				"isLocal",
				true,
				"time",
				0.3f,
				"easetype",
				"easeInCubic"
			}));
		}
		else
		{
			iTween.ScaleTo(this.RaceSecondPosition.gameObject, iTween.Hash(new object[]
			{
				"scale",
				Vector3.one,
				"isLocal",
				true,
				"time",
				0.3f,
				"easetype",
				"easeOutCubic"
			}));
			iTween.ScaleTo(this.RaceFirstPosition.gameObject, iTween.Hash(new object[]
			{
				"scale",
				Vector3.zero,
				"isLocal",
				true,
				"time",
				0.3f,
				"easetype",
				"easeInCubic"
			}));
		}
	}

	// Token: 0x06004F20 RID: 20256 RVA: 0x00167610 File Offset: 0x00165810
	public void SetRaceMetersDistance(float meters)
	{
		if (meters < 0f)
		{
			this.RaceMetersDistance.color = Color.red;
			this.RaceMetersDistance.SetKey("tid_race_meters_distance", false, new string[]
			{
				"-" + PrototypeHelper.FormatValueWithPoints(Mathf.Abs(meters))
			});
		}
		else
		{
			this.RaceMetersDistance.color = Color.green;
			this.RaceMetersDistance.SetKey("tid_race_meters_distance", false, new string[]
			{
				"+" + PrototypeHelper.FormatValueWithPoints(Mathf.Abs(meters))
			});
		}
	}

	// Token: 0x06004F21 RID: 20257 RVA: 0x001676AC File Offset: 0x001658AC
	public void SetTime(int time, string format, int hurryUpTime)
	{
		this.ActivateHurryUp(time, hurryUpTime);
		this.ShowCountDownSound(time);
		this.LevelTimer.SetKey(format, false, new string[]
		{
			time.ToString()
		});
	}

	// Token: 0x06004F22 RID: 20258 RVA: 0x001676E8 File Offset: 0x001658E8
	private void ActivateHurryUp(int time, int hurryUpTime)
	{
		if (!this._activatedHurryUp && time <= hurryUpTime)
		{
			this._activatedHurryUp = true;
			MasterAudio.PlaySoundAndForget("LVLHurryUpJingle", 1f, null, 0f, null);
			string text = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_ingame_hurry_up", null), new object[0]);
			this.ShowBoosterMessage(text);
			GameController.instance.GameMode.PlayLevelMusic();
			this.LevelTimer.color = ColorHelper.kDLColorYellow;
		}
	}

	// Token: 0x06004F23 RID: 20259 RVA: 0x00167774 File Offset: 0x00165974
	public void ShowLevelTimer(bool show)
	{
		bool flag = GameController.instance != null && GameController.instance.GameMode != null && GameController.instance.GameMode.IsTimedGame();
		if (flag)
		{
			this.LevelTimer.gameObject.SetActive(show);
		}
		else
		{
			this.LevelTimer.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004F24 RID: 20260 RVA: 0x001677E8 File Offset: 0x001659E8
	private void ShowBoosterMessage(string text)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PanelBooster")) as GameObject;
		gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UILabel component = gameObject.GetComponent<UILabel>();
		if (component != null)
		{
			component.SetText(text, false);
		}
	}

	// Token: 0x06004F25 RID: 20261 RVA: 0x00167874 File Offset: 0x00165A74
	private void ShowCountDownSound(int time)
	{
		int globalSettingsByKeyInt = GameData.Instance.GetGlobalSettingsByKeyInt("campaign_timed_nodes_last_seconds_timer", 10);
		if (time <= globalSettingsByKeyInt)
		{
			base.StartCoroutine(DLTweenHelper.ChangeScaleFromTo(this.LevelTimer, 0.1f, Vector3.one, Vector3.one * 1.6f, null));
			MasterAudio.PlaySoundAndForget("LVLCountDownTime", 1f, null, 0f, null);
		}
	}

	// Token: 0x06004F26 RID: 20262 RVA: 0x001678E4 File Offset: 0x00165AE4
	public void EnableGUIMain(bool enable)
	{
		this.ItemsButton.enabled = enable;
		this.ItemsPause.enabled = enable;
	}

	// Token: 0x06004F27 RID: 20263 RVA: 0x00167900 File Offset: 0x00165B00
	private void OnEnable()
	{
		this.ItemsButton.state = UIButtonColor.State.Normal;
		this.ItemsPause.state = UIButtonColor.State.Normal;
		this.ItemsPause.enabled = true;
		this.ItemsButton.enabled = true;
		this.ItemsButton.GetComponent<Collider>().enabled = true;
		this.ItemsPause.GetComponent<Collider>().enabled = true;
		this.ItemsPause.gameObject.SetActive(!UserState.Instance.FirstSession);
	}

	// Token: 0x06004F28 RID: 20264 RVA: 0x0016797C File Offset: 0x00165B7C
	public void SetCoins(int coins)
	{
		if (this._coins != coins)
		{
			this.CoinCounterLabel.SetText(PrototypeHelper.FormatValueWithPoints(coins), false);
			this._coins = coins;
		}
	}

	// Token: 0x06004F29 RID: 20265 RVA: 0x001679A4 File Offset: 0x00165BA4
	public void SetMultiplayerCurrentPowerUpEmpty()
	{
		TweenPosition.Begin(this.PowerUpFrame.gameObject, 0.3f, this.BoosterOutAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x06004F2A RID: 20266 RVA: 0x001679DC File Offset: 0x00165BDC
	public void SetMultiplayerCurrentPowerUp(NetworkPowerUp npu)
	{
		this.PowerUpLabel.SetKey(npu.GetNameLocalized(), false);
		this.PowerUpImage.mainTexture = (Resources.Load(npu.GetIconName()) as Texture);
		TweenPosition.Begin(this.PowerUpFrame.gameObject, 0.3f, this.BoosterInAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x06004F2B RID: 20267 RVA: 0x00167A44 File Offset: 0x00165C44
	public void SetMultiplayerCurrentPosition(int position)
	{
		this.MultiplayerCurrentPosition.SetKey(DLUtils.GetPositionString(position), false);
		this.SetPositionLabelColor(position);
	}

	// Token: 0x06004F2C RID: 20268 RVA: 0x00167A60 File Offset: 0x00165C60
	private void SetPositionLabelColor(int pos)
	{
		switch (pos)
		{
		case 1:
			this.MultiplayerCurrentPosition.gradientTop = new Color(1f, 1f, 0f, 1f);
			this.MultiplayerCurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		case 2:
			this.MultiplayerCurrentPosition.gradientTop = new Color(1f, 1f, 1f, 1f);
			this.MultiplayerCurrentPosition.gradientBottom = new Color(0.5f, 0.5f, 0.5f, 1f);
			break;
		case 3:
			this.MultiplayerCurrentPosition.gradientTop = new Color(1f, 0.75f, 0.5f, 1f);
			this.MultiplayerCurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		default:
			this.MultiplayerCurrentPosition.gradientTop = new Color(1f, 0.5f, 0.5f, 1f);
			this.MultiplayerCurrentPosition.gradientBottom = new Color(1f, 0f, 0f, 1f);
			break;
		}
	}

	// Token: 0x06004F2D RID: 20269 RVA: 0x00167BBC File Offset: 0x00165DBC
	public void PowerUpButtonPressed()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.Attack();
	}

	// Token: 0x06004F2E RID: 20270 RVA: 0x00167BD8 File Offset: 0x00165DD8
	public void UpdateLabelInfoHiddenRoom(string text)
	{
		this.InfoHiddenRoom.SetText(text, false);
	}

	// Token: 0x06004F2F RID: 20271 RVA: 0x00167BE8 File Offset: 0x00165DE8
	public void UpdateCountDownHiddenRoom(string text)
	{
		this.CountDownHiddenRoom.SetText(text, false);
	}

	// Token: 0x06004F30 RID: 20272 RVA: 0x00167BF8 File Offset: 0x00165DF8
	public void EnableInfoHiddenRoom(bool enabled)
	{
		this.InfoHiddenRoom.gameObject.SetActive(enabled);
	}

	// Token: 0x06004F31 RID: 20273 RVA: 0x00167C0C File Offset: 0x00165E0C
	public void EnableInfoCountDownHiddenRoom(bool enabled)
	{
		this.CountDownHiddenRoom.gameObject.SetActive(enabled);
	}

	// Token: 0x06004F32 RID: 20274 RVA: 0x00167C20 File Offset: 0x00165E20
	public void UpdateAlphaLabelHiddenRoom(float alpha)
	{
		this.InfoHiddenRoom.alpha = alpha;
	}

	// Token: 0x06004F33 RID: 20275 RVA: 0x00167C30 File Offset: 0x00165E30
	public void ActivateBoss(IEnemy boss, string bossPortraitName)
	{
		if (!this._bossActivated)
		{
			this._bossActivated = true;
			this.ContainerCoins.gameObject.SetActive(false);
			this.LevelTimer.gameObject.SetActive(false);
			this.LifeBoss.BossPortraitName = ResourcesFolderPathHelper.GetFullPath(bossPortraitName, ResourcesFolderPathHelper.ENEMY_ICONS_BOSSES);
			this.LifeBoss.gameObject.SetActive(true);
			this.LifeBoss.SetBossEnemy(boss);
			base.StartCoroutine(this.SetBossMusic());
		}
		this.LifeBoss.Reload();
	}

	// Token: 0x06004F34 RID: 20276 RVA: 0x00167CBC File Offset: 0x00165EBC
	public void RecommendBooster(ItemData iData)
	{
		this.bic.SetRecommendedBooster(iData);
	}

	// Token: 0x06004F35 RID: 20277 RVA: 0x00167CCC File Offset: 0x00165ECC
	public void RemoveRecommendBooster(ItemData iData)
	{
		this.bic.HideRecommendedBooster(iData);
	}

	// Token: 0x06004F36 RID: 20278 RVA: 0x00167CDC File Offset: 0x00165EDC
	public void SetMicroChallengeScore(int score)
	{
		this.CoinCounterLabel.text = score.ToString();
	}

	// Token: 0x06004F37 RID: 20279 RVA: 0x00167CF0 File Offset: 0x00165EF0
	private IEnumerator SetBossMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("BossPlaylist");
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		GameController.instance.IsBossMusic = true;
		yield break;
	}

	// Token: 0x06004F38 RID: 20280 RVA: 0x00167D04 File Offset: 0x00165F04
	private void ShowGUIMessage()
	{
		this.CannotChangeDragonWidget.alpha = 1f;
		this.CannotChangeDragonWidget.gameObject.SetActive(true);
		TweenAlpha tweenAlpha = TweenAlpha.Begin(this.CannotChangeDragonWidget.gameObject, 0.2f, 0f);
		tweenAlpha.delay = 1.5f;
		tweenAlpha.SetOnFinished(new EventDelegate.Callback(this.CanShowMessage));
	}

	// Token: 0x06004F39 RID: 20281 RVA: 0x00167D6C File Offset: 0x00165F6C
	private void CanShowMessage()
	{
		this._canShowNextMessage = true;
		this.CannotChangeDragonWidget.gameObject.SetActive(false);
	}

	// Token: 0x06004F3A RID: 20282 RVA: 0x00167D88 File Offset: 0x00165F88
	private void ShowGenericMessage(GUIMessageTypes type, string message)
	{
		if (this._canShowNextMessage)
		{
			this._canShowNextMessage = false;
			if (type != GUIMessageTypes.NORMAL)
			{
				if (type == GUIMessageTypes.WARNING)
				{
					this.CannotChangeDragonLabel.gradientTop = ColorHelper.kDLColorLightRed;
					this.CannotChangeDragonLabel.gradientBottom = Color.red;
				}
			}
			else
			{
				this.CannotChangeDragonLabel.gradientTop = ColorHelper.kDLColorYellow;
				this.CannotChangeDragonLabel.gradientBottom = ColorHelper.kDLColorDarkYellow;
			}
			this.CannotChangeDragonLabel.SetText(message, false);
			this.ShowGUIMessage();
		}
	}

	// Token: 0x06004F3B RID: 20283 RVA: 0x00167E18 File Offset: 0x00166018
	private bool CanBlockedByDead(DragonCharacterController dcc)
	{
		SafePositionDragon dragonSafePositionController = dcc.DragonSafePositionController;
		return dragonSafePositionController != null && dragonSafePositionController.IsInWater;
	}

	// Token: 0x06004F3C RID: 20284 RVA: 0x00167E44 File Offset: 0x00166044
	private void ShowMessageDragon(int dragonId)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		string message = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_level_dragon_mandatory_change_dragon", null), ServiceLocator.Instance.LocalizationManager.GetWord(dragonById.Name, null));
		this.ShowGenericMessage(GUIMessageTypes.NORMAL, message);
	}

	// Token: 0x06004F3D RID: 20285 RVA: 0x00167E98 File Offset: 0x00166098
	public void OnDragonsButtonClicked()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (this.CanBlockedByDead(dragon))
		{
			return;
		}
		if (UserState.Instance.CurrentLevel != -1)
		{
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			int dragonId = 0;
			if (OverrideDragonHelper.NeedOverrideDragon(levelById.Id, ref dragonId))
			{
				this.ShowMessageDragon(dragonId);
				return;
			}
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(levelById.DragonRequirements.IdDragon);
			bool flag = dragonOwnedById != null;
			if (levelById.DragonRequirements.IsDragonRequirement() && flag)
			{
				this.ShowMessageDragon(levelById.DragonRequirements.IdDragon);
			}
			else if (dragon.GetLifePlayer().GetHP() > 0)
			{
				this.PauseGameWithPopup(true, true, POPUP_TYPE.BASE);
				this.dragonBookSelector.Open(null);
				this.dragonBookSelector.deactivateCallback = delegate()
				{
					this.PauseGameWithPopup(false, true, POPUP_TYPE.BASE);
				};
			}
		}
		else if (dragon.GetLifePlayer().GetHP() > 0)
		{
			this.PauseGameWithPopup(true, true, POPUP_TYPE.BASE);
			this.dragonBookSelector.Open(null);
			this.dragonBookSelector.deactivateCallback = delegate()
			{
				this.PauseGameWithPopup(false, true, POPUP_TYPE.BASE);
			};
		}
	}

	// Token: 0x04003EBB RID: 16059
	private const float kAnimationTime = 0.7f;

	// Token: 0x04003EBC RID: 16060
	private const float kRemoveStatsTime = 3f;

	// Token: 0x04003EBD RID: 16061
	public static GUIMain Instance;

	// Token: 0x04003EBE RID: 16062
	public Camera MyCamera;

	// Token: 0x04003EBF RID: 16063
	public UILabel CoinCounterLabel;

	// Token: 0x04003EC0 RID: 16064
	public UIButton ItemsButton;

	// Token: 0x04003EC1 RID: 16065
	public UIButton ItemsPause;

	// Token: 0x04003EC2 RID: 16066
	public UIWidget PassivePowerupContainer;

	// Token: 0x04003EC3 RID: 16067
	public ItemsPickedVisual ItemsVisualContainer;

	// Token: 0x04003EC4 RID: 16068
	public ItemsGenericPickedVisual ItemsGenericVisualContainer;

	// Token: 0x04003EC5 RID: 16069
	public GameObject ContainerBaseUI;

	// Token: 0x04003EC6 RID: 16070
	public GameObject ContainerCoins;

	// Token: 0x04003EC7 RID: 16071
	public GameObject ContainerRace;

	// Token: 0x04003EC8 RID: 16072
	public GameObject ContainerMultiplayer;

	// Token: 0x04003EC9 RID: 16073
	public UILabel RaceFirstPosition;

	// Token: 0x04003ECA RID: 16074
	public UILabel RaceSecondPosition;

	// Token: 0x04003ECB RID: 16075
	public UILabel RaceMetersDistance;

	// Token: 0x04003ECC RID: 16076
	public UILabel[] InfoBooster;

	// Token: 0x04003ECD RID: 16077
	public bool NormalHeartLifeGame;

	// Token: 0x04003ECE RID: 16078
	public GUILifeDragon LifeDragon;

	// Token: 0x04003ECF RID: 16079
	public GUIEnergyDragon EnergyDragon;

	// Token: 0x04003ED0 RID: 16080
	public GUILifeBoss LifeBoss;

	// Token: 0x04003ED1 RID: 16081
	public UILabel CountDownHiddenRoom;

	// Token: 0x04003ED2 RID: 16082
	public UILabel InfoHiddenRoom;

	// Token: 0x04003ED3 RID: 16083
	public UIPanel SpriteFadePanel;

	// Token: 0x04003ED4 RID: 16084
	public UISprite SpriteFade;

	// Token: 0x04003ED5 RID: 16085
	public UISprite Flash;

	// Token: 0x04003ED6 RID: 16086
	public UISprite blackTop;

	// Token: 0x04003ED7 RID: 16087
	public UISprite blackDown;

	// Token: 0x04003ED8 RID: 16088
	public DragonBookBottomSelector dragonBookSelector;

	// Token: 0x04003ED9 RID: 16089
	public ContainerDragonBookSkin dragonBookController;

	// Token: 0x04003EDA RID: 16090
	public GameObject BoosterInAP;

	// Token: 0x04003EDB RID: 16091
	public GameObject BoosterOutAP;

	// Token: 0x04003EDC RID: 16092
	public UISprite PowerUpFrame;

	// Token: 0x04003EDD RID: 16093
	public UITexture PowerUpImage;

	// Token: 0x04003EDE RID: 16094
	public UILabel PowerUpLabel;

	// Token: 0x04003EDF RID: 16095
	public UILabel MultiplayerCurrentPosition;

	// Token: 0x04003EE0 RID: 16096
	public UILabel MultiplayerCurrentTime;

	// Token: 0x04003EE1 RID: 16097
	public UILabel CannotChangeDragonLabel;

	// Token: 0x04003EE2 RID: 16098
	public UIWidget CannotChangeDragonWidget;

	// Token: 0x04003EE3 RID: 16099
	public ButtonSoundOnClick ChangeDragonButtonSoundOnClick;

	// Token: 0x04003EE4 RID: 16100
	public HighScoreInGameController HighsScoreWidget;

	// Token: 0x04003EE5 RID: 16101
	public GameObject CoinsSpriteGO;

	// Token: 0x04003EE6 RID: 16102
	public UIWidget DragonFrame;

	// Token: 0x04003EE7 RID: 16103
	public UILabel LevelTimer;

	// Token: 0x04003EE8 RID: 16104
	public UIWidget ContainerTimerInitial;

	// Token: 0x04003EE9 RID: 16105
	public UIWidget ContainerTimerFinal;

	// Token: 0x04003EEA RID: 16106
	public BoosterInventoryController bic;

	// Token: 0x04003EEB RID: 16107
	private bool _paused;

	// Token: 0x04003EEC RID: 16108
	private IGameMode.GameModeType _gameType;

	// Token: 0x04003EED RID: 16109
	private bool _canShowNextMessage = true;

	// Token: 0x04003EEE RID: 16110
	private bool _activatedHurryUp;

	// Token: 0x04003EEF RID: 16111
	private BoxCollider _dragonFrameCollider;

	// Token: 0x04003EF0 RID: 16112
	private int _coins;

	// Token: 0x04003EF1 RID: 16113
	private bool _bossActivated;
}
