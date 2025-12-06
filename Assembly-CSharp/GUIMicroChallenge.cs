using System;
using System.Collections;
using DarkTonic.MasterAudio;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000A83 RID: 2691
public class GUIMicroChallenge : MonoBehaviour
{
	// Token: 0x170008F3 RID: 2291
	// (get) Token: 0x06004F62 RID: 20322 RVA: 0x00168984 File Offset: 0x00166B84
	// (set) Token: 0x06004F63 RID: 20323 RVA: 0x0016898C File Offset: 0x00166B8C
	private GUIMicroChallenge.TRANSITION_STATE TransitionState
	{
		get
		{
			return this._transitionState;
		}
		set
		{
			this._transitionState = value;
		}
	}

	// Token: 0x06004F64 RID: 20324 RVA: 0x00168998 File Offset: 0x00166B98
	private void Awake()
	{
		this._currentMicroLevelSceneName = string.Empty;
		this._nextMicroLevelSceneName = string.Empty;
		GUIMicroChallenge.Instance = this;
		DownloadScenesInBackgroundManager.Instance.Stop();
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.LoadingManager.RegisterOnLevelLoadedEvent(new BaseLoadingManager.OnLevelLoaded(this.LevelLoaded));
			ServiceLocator.Instance.LoadingManager.RegisterOnDownloadLevelFailed(new BaseLoadingManager.OnLevelError(this.ErrorDownloadingLevel));
			ServiceLocator.Instance.LoadingManager.RegisterOnLoadLevelFailed(new BaseLoadingManager.OnLevelError(this.ErrorLoadingLevel));
		}
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x00168A28 File Offset: 0x00166C28
	private void OnDestroy()
	{
		this.checkPointController.DestroyCheckPoints();
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.Clear();
		}
		this.UnloadNextChallenge();
		this.UnloadUnusedTextures();
		this.DestroyAllCurrentLevelInfo(true);
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.LoadingManager.UnregisterOnLevelLoadedEvent(new BaseLoadingManager.OnLevelLoaded(this.LevelLoaded));
			ServiceLocator.Instance.LoadingManager.UnRegisterOnDownloadLevelFailed(new BaseLoadingManager.OnLevelError(this.ErrorDownloadingLevel));
			ServiceLocator.Instance.LoadingManager.UnRegisterOnLoadLevelFailed(new BaseLoadingManager.OnLevelError(this.ErrorLoadingLevel));
		}
		GUIMicroChallenge.Instance = null;
	}

	// Token: 0x06004F66 RID: 20326 RVA: 0x00168AC8 File Offset: 0x00166CC8
	private void Start()
	{
		base.StartCoroutine(this.LoadDynamicSound(Resources.LoadAsync("DynamicSoundGroupLevel"), "DynamicSoundGroupLevel"));
		this.StartMicroSeries();
	}

	// Token: 0x06004F67 RID: 20327 RVA: 0x00168AF8 File Offset: 0x00166CF8
	private void UnloadUnusedTextures()
	{
		if (this.GoalTexture.mainTexture != null)
		{
			Resources.UnloadAsset(this.GoalTexture.mainTexture);
			this.GoalTexture.mainTexture = null;
		}
	}

	// Token: 0x06004F68 RID: 20328 RVA: 0x00168B38 File Offset: 0x00166D38
	protected IEnumerator LoadDynamicSound(ResourceRequest request, string name)
	{
		while (!request.isDone)
		{
			yield return null;
		}
		this._dynamicSound = (UnityEngine.Object.Instantiate(request.asset) as GameObject);
		this._dynamicSound.name = name;
		yield break;
	}

	// Token: 0x06004F69 RID: 20329 RVA: 0x00168B70 File Offset: 0x00166D70
	private void StartMicroSeries()
	{
		UserState.Instance.ResetCoinsIfNeeded();
		UserState.Instance.ResetMicroSerieTimerIfNeeded();
		this.checkPointController.DestroyCheckPoints();
		this.ParticlesNewRecord.SetActive(false);
		this.ParticlesConfetti.SetActive(false);
		if (this.GoalTexture != null)
		{
			this.GoalTexture.mainTexture = (Resources.Load("GameTypes/ic-fastTrack") as Texture);
		}
		SharedDataDragon.Instance.GemsUsedInReviveFastTrack = 0;
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
		this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.NONE;
		this.Courtain.alpha = 0f;
		this._timeCounter = 0f;
		this.SceneContent.gameObject.SetActive(true);
		this.ChallengeWidget.gameObject.SetActive(true);
		this.ResultWidget.gameObject.SetActive(false);
		this._heartsGameObject.SetActive(false);
		this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.WAITING;
		ScreenShotController.Instance.DeletePolaroid();
		ServiceLocator.Instance.CrossPromotion.CreateButtonCrossPromo();
	}

	// Token: 0x06004F6A RID: 20330 RVA: 0x00168C78 File Offset: 0x00166E78
	private void FadeInEnterState()
	{
		this._timeCounter += Time.deltaTime;
		this.Courtain.alpha = Mathf.Lerp(0f, 1f, this._timeCounter / 0.25f);
		if (this._timeCounter > 0.25f)
		{
			this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.NONE;
			this.SceneContent.gameObject.SetActive(true);
			this.CleanUpAndTransitionToResultsScreen();
		}
	}

	// Token: 0x06004F6B RID: 20331 RVA: 0x00168CEC File Offset: 0x00166EEC
	private void FadeOutEnterState()
	{
		this._timeCounter += Time.deltaTime;
		this.Courtain.alpha = Mathf.Lerp(1f, 0f, this._timeCounter / 0.25f);
		if (this._timeCounter > 0.25f)
		{
			this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.NONE;
		}
	}

	// Token: 0x06004F6C RID: 20332 RVA: 0x00168D48 File Offset: 0x00166F48
	private void WaitingState()
	{
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > 2f)
		{
			this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.FADEIN;
			this._timeCounter = 0f;
		}
	}

	// Token: 0x06004F6D RID: 20333 RVA: 0x00168D8C File Offset: 0x00166F8C
	private void FadeInState()
	{
		this._timeCounter += Time.deltaTime;
		this.Courtain.alpha = Mathf.Lerp(0f, 1f, this._timeCounter / 0.25f);
		if (this._timeCounter > 0.25f)
		{
			this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.SWAPPING;
			this.LoadingMicroChallengePhaseStart();
		}
	}

	// Token: 0x06004F6E RID: 20334 RVA: 0x00168DF0 File Offset: 0x00166FF0
	private void FadeOutState()
	{
		this._timeCounter += Time.deltaTime;
		this.Courtain.alpha = Mathf.Lerp(1f, 0f, this._timeCounter / 0.25f);
		if (this._timeCounter > 0.25f)
		{
			this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.STARTLEVEL;
			if (this.GoalTexture.mainTexture != null)
			{
				Resources.UnloadAsset(this.GoalTexture.mainTexture);
				this.GoalTexture.mainTexture = null;
			}
		}
	}

	// Token: 0x06004F6F RID: 20335 RVA: 0x00168E80 File Offset: 0x00167080
	private void Update()
	{
		switch (this.TransitionState)
		{
		case GUIMicroChallenge.TRANSITION_STATE.FADEINENTER:
			this.FadeInEnterState();
			break;
		case GUIMicroChallenge.TRANSITION_STATE.FADEOUTENTER:
			this.FadeOutEnterState();
			break;
		case GUIMicroChallenge.TRANSITION_STATE.WAITING:
			this.WaitingState();
			break;
		case GUIMicroChallenge.TRANSITION_STATE.FADEIN:
			this.FadeInState();
			break;
		case GUIMicroChallenge.TRANSITION_STATE.FADEOUT:
			this.FadeOutState();
			break;
		}
	}

	// Token: 0x06004F70 RID: 20336 RVA: 0x00168EF0 File Offset: 0x001670F0
	private void LoadingMicroChallengePhaseStart()
	{
		this.ChallengeWidget.gameObject.SetActive(false);
		this.ResultWidget.gameObject.SetActive(false);
		this._heartsGameObject.SetActive(false);
		if (!string.IsNullOrEmpty(this._currentMicroLevelSceneName))
		{
			this.DestroyAllCurrentLevelInfo(false);
		}
		this.LoadNewMicroLevel();
	}

	// Token: 0x06004F71 RID: 20337 RVA: 0x00168F48 File Offset: 0x00167148
	private void LoadingMicroChallengeAfterLoadingLevel()
	{
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
		GUIMicroChallenge.ActivateMicroSeriesRoot(this._currentMicroLevelScene);
		this.SceneContent.gameObject.SetActive(false);
		base.StartCoroutine(PrototypeHelper.UnloadAssets(new Action(this.StartNextChallenge)));
	}

	// Token: 0x06004F72 RID: 20338 RVA: 0x00168F98 File Offset: 0x00167198
	private void StartNextChallenge()
	{
		this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.FADEOUT;
		this._timeCounter = 0f;
		this.StartDownloadNextChallenge();
	}

	// Token: 0x06004F73 RID: 20339 RVA: 0x00168FB4 File Offset: 0x001671B4
	public void Transition()
	{
		GameData.Instance.GameMode = GAMEMODE.MICRO_SERIES;
		this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.NONE;
		this.Courtain.alpha = 0f;
		this._timeCounter = 0f;
		this.SceneContent.gameObject.SetActive(false);
		MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
		if (currentMicroSerie.IsCompleted() || currentMicroSerie.IsFailed())
		{
			this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.FADEINENTER;
		}
		else
		{
			this.ChallengeWidget.gameObject.SetActive(true);
			this.ResultWidget.gameObject.SetActive(false);
			this._heartsGameObject.SetActive(false);
			this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.FADEIN;
		}
	}

	// Token: 0x06004F74 RID: 20340 RVA: 0x00169064 File Offset: 0x00167264
	public void InstantiateCurrentGamePlayArea(GameObject area)
	{
		if (this._currentGameplayArea != null)
		{
			UnityEngine.Object.Destroy(this._currentGameplayArea);
		}
		this._currentGameplayArea = UnityEngine.Object.Instantiate<GameObject>(area);
		this._currentGameplayArea.transform.position = area.transform.position;
		this._currentGameplayArea.transform.parent = this.RootGamePlay;
		this._currentGameplayArea.SetActive(true);
	}

	// Token: 0x06004F75 RID: 20341 RVA: 0x001690D8 File Offset: 0x001672D8
	public void InstantiateEndLevelItem()
	{
		GameObject gameObject = GameObject.Find("SpawnEndLevel");
		if (gameObject != null)
		{
			Vector3 position = gameObject.transform.position;
			Quaternion rotation = gameObject.transform.rotation;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("FinalCoin", ResourcesFolderPathHelper.COINS)), position + Vector3.up * 1.75f, rotation) as GameObject;
			gameObject2.transform.parent = this.RootGamePlay;
		}
	}

	// Token: 0x06004F76 RID: 20342 RVA: 0x0016915C File Offset: 0x0016735C
	public void DestroyGamePlayElements()
	{
		if (this.RootGamePlay == null)
		{
			return;
		}
		for (int i = 0; i < this.RootGamePlay.childCount; i++)
		{
			UnityEngine.Object.Destroy(this.RootGamePlay.GetChild(i).gameObject);
		}
	}

	// Token: 0x06004F77 RID: 20343 RVA: 0x001691B0 File Offset: 0x001673B0
	private static void ActivateMicroSeriesRoot(Scene scene)
	{
		if (scene.IsValid())
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				for (int j = 0; j < rootGameObjects[i].transform.childCount; j++)
				{
					rootGameObjects[i].transform.GetChild(j).gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x06004F78 RID: 20344 RVA: 0x0016921C File Offset: 0x0016741C
	private void UnloadAllGameScenes()
	{
		Scene sceneByName = UnityEngine.SceneManagement.SceneManager.GetSceneByName("GUIMicroSeriesScene");
		UnityEngine.SceneManagement.SceneManager.SetActiveScene(sceneByName);
		PrototypeHelper.NGUIUnloadSceneFix(sceneByName);
		UnityEngine.SceneManagement.SceneManager.UnloadScene(this._currentMicroLevelSceneName);
	}

	// Token: 0x06004F79 RID: 20345 RVA: 0x00169250 File Offset: 0x00167450
	private void DestroyAllCurrentLevelInfo(bool destroySound = false)
	{
		if (destroySound)
		{
			this.DestroyDynamicSound();
		}
		if (this._currentMicroLevelScene.IsValid())
		{
			PrototypeHelper.DeactivateRootGameObjects(this._currentMicroLevelScene);
			this.UnloadAllGameScenes();
			this._currentMicroLevelSceneName = string.Empty;
		}
		this.DestroyGamePlayElements();
	}

	// Token: 0x06004F7A RID: 20346 RVA: 0x0016929C File Offset: 0x0016749C
	private void ErrorDownloadingLevel(string levelName)
	{
		ServiceLocator.Instance.Breadcrumbs.Log("Error Downloading Quick Play level: " + levelName);
		this.ForceExit();
	}

	// Token: 0x06004F7B RID: 20347 RVA: 0x001692CC File Offset: 0x001674CC
	private void ErrorLoadingLevel(string levelName)
	{
		ServiceLocator.Instance.Breadcrumbs.Log("Error Loading Quick Play level: " + levelName);
		this.ForceExit();
	}

	// Token: 0x06004F7C RID: 20348 RVA: 0x001692FC File Offset: 0x001674FC
	private void ForceExit()
	{
		if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			UserState.Instance.AddLives(1, true);
		}
		this._loadingLevel = false;
		this.StopTimeoutCoroutine();
		this.SceneContent.gameObject.SetActive(true);
		this.CleanUpAndTransitionToResultsScreen();
		if (SharedDataDragon.Instance.nodeMapPopUpController != null)
		{
			UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL_FAILED, true);
		}
	}

	// Token: 0x06004F7D RID: 20349 RVA: 0x00169374 File Offset: 0x00167574
	private void CleanUpAndTransitionToResultsScreen()
	{
		this.UnloadNextChallenge();
		this.DestroyAllCurrentLevelInfo(false);
		base.StartCoroutine(PrototypeHelper.UnloadAssets(new Action(this.TransitionToResultsScreen)));
	}

	// Token: 0x06004F7E RID: 20350 RVA: 0x0016939C File Offset: 0x0016759C
	private void TransitionToResultsScreen()
	{
		this.ChallengeWidget.gameObject.SetActive(false);
		this.ResultWidget.gameObject.SetActive(true);
		this._heartsGameObject.SetActive(GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool);
		bool asBool = GameData.Instance.GetGlobalByKey("use_share_feature", "0").AsBool;
		this.shareButton.SetActive(asBool);
		this.restartButton.SetActive(asBool);
		this.exitButton.SetActive(asBool);
		this.restartButtonNoShare.SetActive(!asBool);
		this.exitButtonNoShare.SetActive(!asBool);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.OnExit), true);
		}
		this.SetResultsLabels();
		UserState.Instance.ConsumeMicroSerie();
		this.TransitionState = GUIMicroChallenge.TRANSITION_STATE.FADEOUTENTER;
		this._timeCounter = 0f;
	}

	// Token: 0x06004F7F RID: 20351 RVA: 0x00169490 File Offset: 0x00167690
	private void DestroyDynamicSound()
	{
		UnityEngine.Object.Destroy(this._dynamicSound);
		this._dynamicSound = null;
	}

	// Token: 0x06004F80 RID: 20352 RVA: 0x001694A4 File Offset: 0x001676A4
	private void UnloadNextChallenge()
	{
		if (!string.IsNullOrEmpty(this._nextMicroLevelSceneName))
		{
			DownloadManager.Instance.DisposeWWW(DownloadManager.Instance.AddBundleSuffix(this._nextMicroLevelSceneName));
			this._nextMicroLevelSceneName = string.Empty;
		}
	}

	// Token: 0x06004F81 RID: 20353 RVA: 0x001694E8 File Offset: 0x001676E8
	private void SetResultsLabels()
	{
		MasterAudio.StopAllPlaylists();
		UIController.Instance.HideBlockScreen();
		UIController.Instance.HideTopBlockScreen();
		this._isMaxScore = UserState.Instance.IsMaxScore;
		this.checkPointController.Init();
		if (this._isMaxScore)
		{
			MasterAudio.PlaySoundAndForget("FTNewHighScore", 1f, null, 0f, null);
			this.ResultLabel.applyGradient = true;
			this.ResultLabel.SetKey("tid_free_wishing_well", false);
		}
		else
		{
			MasterAudio.PlaySoundAndForget("FTFinish", 1f, null, 0f, null);
			this.ResultLabel.applyGradient = false;
			this.ResultLabel.SetKey("tid_well_done", false);
		}
		this.ParticlesNewRecord.SetActive(this._isMaxScore);
		this.ParticlesConfetti.SetActive(this._isMaxScore);
		this.UserScore.Init(UserState.Instance.MicroSeriesMaxCoinsPerSession, this._isMaxScore, true);
		this.InitUsersToBeat();
	}

	// Token: 0x06004F82 RID: 20354 RVA: 0x001695F4 File Offset: 0x001677F4
	private void InitUsersToBeat()
	{
		if (GameData.Instance.RankingDeactivated() || GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS).Count < 3)
		{
			this.PlayersToBeat.SetActive(false);
			return;
		}
		RankingCellData info = GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS)[0];
		this.PlayerToBeat1.SetInfo(info);
		RankingCellData info2 = GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS)[1];
		this.PlayerToBeat2.SetInfo(info2);
		RankingCellData info3 = GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS)[2];
		this.PlayerToBeat3.SetInfo(info3);
	}

	// Token: 0x06004F83 RID: 20355 RVA: 0x001696A8 File Offset: 0x001678A8
	private void LoadNewMicroLevel()
	{
		if (!this._loadingLevel)
		{
			this._loadingLevel = true;
			MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
			if (currentMicroSerie != null)
			{
				LevelData currentLevelData = currentMicroSerie.GetCurrentLevelData();
				if (currentLevelData != null)
				{
					this._currentMicroLevelSceneName = currentLevelData.SceneName;
					this._loadingLevelTimeourCoroutine = this.LoadLevelTimeout();
					base.StartCoroutine(this._loadingLevelTimeourCoroutine);
					ServiceLocator.Instance.LoadingManager.LoadLevelAdditiveAsync(this._currentMicroLevelSceneName, false);
				}
				else
				{
					this.ForceExit();
				}
			}
			else
			{
				this.ForceExit();
			}
		}
	}

	// Token: 0x06004F84 RID: 20356 RVA: 0x00169738 File Offset: 0x00167938
	private IEnumerator LoadLevelTimeout()
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(60f));
		ServiceLocator.Instance.LoadingManager.StopDownload();
		this.ForceExit();
		yield break;
	}

	// Token: 0x06004F85 RID: 20357 RVA: 0x00169754 File Offset: 0x00167954
	private void StartDownloadNextChallenge()
	{
		MicroSeriesUserState currentMicroSerie = UserState.Instance.GetCurrentMicroSerie();
		LevelData nextLevelData = currentMicroSerie.GetNextLevelData();
		if (nextLevelData != null)
		{
			this._nextMicroLevelSceneName = nextLevelData.SceneName;
			DownloadManager.Instance.StartDownload(DownloadManager.Instance.AddBundleSuffix(this._nextMicroLevelSceneName));
		}
		else
		{
			this.ForceExit();
		}
	}

	// Token: 0x06004F86 RID: 20358 RVA: 0x001697AC File Offset: 0x001679AC
	public void OnReplay()
	{
		if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			if (UserState.Instance.HasNoLives)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(new Action(this.OnExit));
			}
			else
			{
				this.ReloadAndStart(true);
			}
		}
		else
		{
			this.ReloadAndStart(false);
		}
	}

	// Token: 0x06004F87 RID: 20359 RVA: 0x00169814 File Offset: 0x00167A14
	private void ReloadAndStart(bool showAnimation = true)
	{
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		base.StartCoroutine(this.onReplayClicked(showAnimation));
	}

	// Token: 0x06004F88 RID: 20360 RVA: 0x00169844 File Offset: 0x00167A44
	private IEnumerator onReplayClicked(bool showAnimation = true)
	{
		if (showAnimation && !GameData.Instance.HeartSpentOnFail)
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
			bool canShare = GameData.Instance.GetGlobalByKey("use_share_feature", "0").AsBool;
			Vector3 finalPosition = (!canShare) ? this.restartButtonNoShare.transform.position : this.restartButton.transform.position;
			iTween.MoveTo(movingLife, iTween.Hash(new object[]
			{
				"position",
				finalPosition,
				"time",
				_finalTimetoMove,
				"islocal",
				false,
				"easetype",
				"linear"
			}));
			yield return new WaitForSeconds(_finalTimetoMove);
			GameObject particle = UnityEngine.Object.Instantiate<GameObject>(this.particleToExplodeHeart);
			particle.transform.parent = movingLife.transform;
			particle.transform.ChangeLayerAndChildrens(movingLife.layer);
			particle.transform.localPosition = new Vector3(0f, 0f, -50f);
			particle.transform.localScale = new Vector3(1f, 1f, 1f);
			particle.transform.localRotation = Quaternion.identity;
			TweenAlpha.Begin(movingLife, 0.2f, 0f);
			UserState.Instance.LifeLost("QuickPlay");
			yield return new WaitForSeconds(this._timeToExplodeHeartAnimation + this._waitTimeBeforeChangingScene);
			if (particle != null)
			{
				UnityEngine.Object.Destroy(particle);
			}
			heartLivesTime.ReleaseHeartsForFade();
		}
		else if (GameData.Instance.GetGlobalMicroSeriesByKey("need_heart_to_play").AsBool)
		{
			UserState.Instance.LifeLost("QuickPlay");
		}
		UIController.Instance.HideTopBlockScreen();
		this.StartMicroSeries();
		yield break;
	}

	// Token: 0x06004F89 RID: 20361 RVA: 0x00169870 File Offset: 0x00167A70
	public void ShareScreenShotFromButton()
	{
		this.ShareScreenShot(null, null);
	}

	// Token: 0x06004F8A RID: 20362 RVA: 0x0016987C File Offset: 0x00167A7C
	public void ShareScreenShot(Action callback, Action failCallback)
	{
		this.ShareScreenShot(callback, failCallback, UserState.Instance.MicroSeriesMaxCoinsPerSession, UserState.Instance.MicroSeriesMaxCoins, this._isMaxScore);
	}

	// Token: 0x06004F8B RID: 20363 RVA: 0x001698AC File Offset: 0x00167AAC
	public void ShareScreenShot(Action callback, Action failCallback, int score, int maxScore, bool isMaxScore)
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
				component.SetActionAfterShare(callback);
				component.SetActionAfterFailShare(failCallback);
				component.ComposeAndSaveFastTrack(this.uiRoot.gameObject, this.ScreenShotCamera, score, maxScore, isMaxScore);
				EventTrackerHelper.ShareScreenShot("FastTrack", 0, 0, score, isMaxScore, "FastTrack");
			}
		}
	}

	// Token: 0x06004F8C RID: 20364 RVA: 0x00169984 File Offset: 0x00167B84
	public void OnExit()
	{
		UIController.Instance.UnRegisterBackButton();
		UIController.Instance.ShowTopBlockScreen();
		TransitionScreenController.GoToInitScreen(true, true);
	}

	// Token: 0x06004F8D RID: 20365 RVA: 0x001699AC File Offset: 0x00167BAC
	private void LevelLoaded(string levelName)
	{
		this.StopTimeoutCoroutine();
		if (GameData.Instance.IsLevelMicroChallenge(levelName) && levelName.Equals(this._currentMicroLevelSceneName))
		{
			this._currentMicroLevelScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(levelName);
			this._loadingLevel = false;
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(UnityEngine.SceneManagement.SceneManager.GetSceneByName(this._currentMicroLevelSceneName));
			this.LoadingMicroChallengeAfterLoadingLevel();
		}
	}

	// Token: 0x06004F8E RID: 20366 RVA: 0x00169A0C File Offset: 0x00167C0C
	private void StopTimeoutCoroutine()
	{
		if (this._loadingLevelTimeourCoroutine != null)
		{
			base.StopCoroutine(this._loadingLevelTimeourCoroutine);
			this._loadingLevelTimeourCoroutine = null;
		}
	}

	// Token: 0x04003F12 RID: 16146
	private const float kShowTime = 2f;

	// Token: 0x04003F13 RID: 16147
	private const float kFadeTime = 0.25f;

	// Token: 0x04003F14 RID: 16148
	public static GUIMicroChallenge Instance;

	// Token: 0x04003F15 RID: 16149
	public UIRoot uiRoot;

	// Token: 0x04003F16 RID: 16150
	public UIWidget SceneContent;

	// Token: 0x04003F17 RID: 16151
	public UIWidget ChallengeWidget;

	// Token: 0x04003F18 RID: 16152
	public UIWidget ResultWidget;

	// Token: 0x04003F19 RID: 16153
	public UILabel ResultLabel;

	// Token: 0x04003F1A RID: 16154
	public Transform RootGamePlay;

	// Token: 0x04003F1B RID: 16155
	public HighScoreNumController UserScore;

	// Token: 0x04003F1C RID: 16156
	public GameObject PlayersToBeat;

	// Token: 0x04003F1D RID: 16157
	public FastTrackSocialCellController PlayerToBeat1;

	// Token: 0x04003F1E RID: 16158
	public FastTrackSocialCellController PlayerToBeat2;

	// Token: 0x04003F1F RID: 16159
	public FastTrackSocialCellController PlayerToBeat3;

	// Token: 0x04003F20 RID: 16160
	public UITexture Courtain;

	// Token: 0x04003F21 RID: 16161
	public GameObject _heartsGameObject;

	// Token: 0x04003F22 RID: 16162
	public GameObject exitButton;

	// Token: 0x04003F23 RID: 16163
	public GameObject exitButtonNoShare;

	// Token: 0x04003F24 RID: 16164
	public GameObject restartButton;

	// Token: 0x04003F25 RID: 16165
	public GameObject restartButtonNoShare;

	// Token: 0x04003F26 RID: 16166
	public GameObject shareButton;

	// Token: 0x04003F27 RID: 16167
	public GameObject ParticlesNewRecord;

	// Token: 0x04003F28 RID: 16168
	public GameObject ParticlesConfetti;

	// Token: 0x04003F29 RID: 16169
	public UITexture GoalTexture;

	// Token: 0x04003F2A RID: 16170
	public HighScoreCheckPointsController checkPointController;

	// Token: 0x04003F2B RID: 16171
	private float _timeCounter;

	// Token: 0x04003F2C RID: 16172
	private bool _loadingLevel;

	// Token: 0x04003F2D RID: 16173
	private IEnumerator _loadingLevelTimeourCoroutine;

	// Token: 0x04003F2E RID: 16174
	private Scene _currentMicroLevelScene;

	// Token: 0x04003F2F RID: 16175
	private string _currentMicroLevelSceneName;

	// Token: 0x04003F30 RID: 16176
	private string _nextMicroLevelSceneName;

	// Token: 0x04003F31 RID: 16177
	private GameObject _currentGameplayArea;

	// Token: 0x04003F32 RID: 16178
	private GameObject _dynamicSound;

	// Token: 0x04003F33 RID: 16179
	public Camera ScreenShotCamera;

	// Token: 0x04003F34 RID: 16180
	private GameObject screenShot;

	// Token: 0x04003F35 RID: 16181
	private float _waitTimeBeforeChangingScene = 0.4f;

	// Token: 0x04003F36 RID: 16182
	public UIWidget CrossPromoButtonContainer;

	// Token: 0x04003F37 RID: 16183
	private GUIMicroChallenge.TRANSITION_STATE _transitionState;

	// Token: 0x04003F38 RID: 16184
	private bool _isMaxScore;

	// Token: 0x04003F39 RID: 16185
	public float _timeToStartHeartAnimation = 0.01f;

	// Token: 0x04003F3A RID: 16186
	public float _timeToFadeHeartPlusAnimation = 0.2f;

	// Token: 0x04003F3B RID: 16187
	public float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	// Token: 0x04003F3C RID: 16188
	public float _timeToMoveHeartAnimation = 0.5f;

	// Token: 0x04003F3D RID: 16189
	public float _timeToExplodeHeartAnimation = 0.3f;

	// Token: 0x04003F3E RID: 16190
	public Vector3 _scaleHeart = new Vector3(3f, 3f, 3f);

	// Token: 0x04003F3F RID: 16191
	public GameObject particleToExplodeHeart;

	// Token: 0x02000A84 RID: 2692
	private enum TRANSITION_STATE
	{
		// Token: 0x04003F41 RID: 16193
		NONE,
		// Token: 0x04003F42 RID: 16194
		FADEINENTER,
		// Token: 0x04003F43 RID: 16195
		FADEOUTENTER,
		// Token: 0x04003F44 RID: 16196
		WAITING,
		// Token: 0x04003F45 RID: 16197
		FADEIN,
		// Token: 0x04003F46 RID: 16198
		SWAPPING,
		// Token: 0x04003F47 RID: 16199
		FADEOUT,
		// Token: 0x04003F48 RID: 16200
		STARTLEVEL
	}
}
