using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

// Token: 0x02000D71 RID: 3441
public class TutorialManager : MonoBehaviour
{
	// Token: 0x0600678E RID: 26510 RVA: 0x001E51D4 File Offset: 0x001E33D4
	public TutorialManager()
	{
		this._aSteps = new Dictionary<int, TutorialStep>();
		this._aStateTypes = new Dictionary<string, Type>();
		this._removeTutorialById = new List<int>();
		this._aStateTypes["TutorialStepTapButton"] = typeof(TutorialStepTapButton);
		this._aStateTypes["TutorialStepRemoveComplementary"] = typeof(TutorialStepRemoveComplementary);
		this._aStateTypes["TutorialStepTapButtonScrollView"] = typeof(TutorialStepTapButtonScrollView);
		this._aStateTypes["TutorialStepTapUpgradeDragon"] = typeof(TutorialStepTapUpgradeDragon);
		this._aStateTypes["TutorialStepTapToUpgrade"] = typeof(TutorialStepTapToUpgrade);
		this._aStateTypes["TutorialStepTapSkip"] = typeof(TutorialStepTapSkip);
		this._aStateTypes["TutorialStepEndTutorial"] = typeof(TutorialStepEndTutorial);
		this._aStateTypes["TutorialStepTapBoosterStorage"] = typeof(TutorialStepTapBoosterStorage);
		this._aStateTypes["TutorialStepUseBoosterStorage"] = typeof(TutorialStepUseBoosterStorage);
		this._aStateTypes["TutorialStepAttackBooster"] = typeof(TutorialStepAttackBooster);
		this._aStateTypes["TutorialStepTapShop"] = typeof(TutorialStepTapShop);
		this._aStateTypes["TutorialStepBuyDragon"] = typeof(TutorialStepBuyDragon);
		this._aStateTypes["TutorialStepRebuildFactory"] = typeof(TutorialStepRebuildFactory);
		this._aStateTypes["TutorialStepTapSidePanel"] = typeof(TutorialStepTapSidePanel);
		this._aStateTypes["TutorialStepTapDailyGoal"] = typeof(TutorialStepTapDailyGoal);
		this._aStateTypes["TutorialStepTapEpisodeCard"] = typeof(TutorialStepTapEpisodeCard);
		this._aStateTypes["TutorialStepTapAnyEpisodeCard"] = typeof(TutorialStepTapAnyEpisodeCard);
		this._aStateTypes["TutorialStepPrepareUnlockPremium"] = typeof(TutorialStepPrepareUnlockPremium);
		this._aStateTypes["TutorialStepTapSkipParticleUnlockPremium"] = typeof(TutorialStepTapSkipParticleUnlockPremium);
		this._aStateTypes["TutorialStepTapCampainCard"] = typeof(TutorialStepTapCampainCard);
		this._aStateTypes["TutorialStepLevelComplete"] = typeof(TutorialStepLevelComplete);
		this._aStateTypes["TutorialStepTapDragon"] = typeof(TutorialStepTapDragon);
		this._aStateTypes["TutorialStepOpenDragon"] = typeof(TutorialStepOpenDragon);
		this._aStateTypes["TutorialStepTapToUpgrade"] = typeof(TutorialStepTapToUpgrade);
		this._aStateTypes["TutorialStepTapUpgradeLife"] = typeof(TutorialStepTapUpgradeLife);
		this._aStateTypes["TutorialStepCloseButton"] = typeof(TutorialStepCloseButton);
		this._aStateTypes["TutorialStepBackButton"] = typeof(TutorialStepBackButton);
		this._aStateTypes["TutorialStepTapGetReward"] = typeof(TutorialStepTapGetReward);
		this._aStateTypes["TutorialStepTapReward"] = typeof(TutorialStepTapReward);
		this._aStateTypes["TutorialStepTapChangeDragon"] = typeof(TutorialStepTapChangeDragon);
		this._aStateTypes["TutorialStepTapDragonInGame"] = typeof(TutorialStepTapDragonInGame);
		this._aStateTypes["TutorialStepTapClimbButton"] = typeof(TutorialStepTapClimbButton);
		this._aStateTypes["TutorialStepWaitEvent"] = typeof(TutorialStepWaitEvent);
		this._aStateTypes["TutorialStepTapBuyShopDragon"] = typeof(TutorialStepTapBuyShopDragon);
		this._aStateTypes["TutorialStepTapPlay"] = typeof(TutorialStepTapPlay);
		this._aStateTypes["TutorialStepGetRecommendedBooster"] = typeof(TutorialStepGetRecommendedBooster);
		this._aStateTypes["TutorialStepTapRecommendedBooster"] = typeof(TutorialStepTapRecommendedBooster);
		this._aStateTypes["TutorialStepFastTrack"] = typeof(TutorialStepFastTrack);
		this._aStateTypes["TutorialStepTapSkipParticleEvolve"] = typeof(TutorialStepTapSkipParticleEvolve);
	}

	// Token: 0x17000BAB RID: 2987
	// (get) Token: 0x06006790 RID: 26512 RVA: 0x001E5604 File Offset: 0x001E3804
	public static TutorialManager Instance
	{
		get
		{
			if (TutorialManager._instance == null)
			{
				TutorialManager._instance = new GameObject("TutorialManager").AddComponent<TutorialManager>();
				UnityEngine.Object.DontDestroyOnLoad(TutorialManager._instance.gameObject);
			}
			return TutorialManager._instance;
		}
	}

	// Token: 0x06006791 RID: 26513 RVA: 0x001E564C File Offset: 0x001E384C
	public void Reload(UserState userState)
	{
		this.skipTutorialChangeDragon = false;
		this.TapsArrow = 0;
		this.ClearStep();
		this._startTutorial = false;
		if (this._blockedScreen != null)
		{
			UnityEngine.Object.Destroy(this._blockedScreen);
		}
		UIController.Instance.HideTopBlockScreen();
		this._removeTutorialById.Clear();
		this._aSteps.Clear();
		this.InitTutorials(userState);
	}

	// Token: 0x06006792 RID: 26514 RVA: 0x001E56B8 File Offset: 0x001E38B8
	public void CancelTutorial()
	{
		this._startTutorial = false;
		this.ClearStep();
		UIController.Instance.HideTopBlockScreen();
		this.DestroyTutorialScreen(true);
		UnityEngine.Object.Destroy(this._blockedScreen);
	}

	// Token: 0x06006793 RID: 26515 RVA: 0x001E56F0 File Offset: 0x001E38F0
	private void ClearStep()
	{
		this._currentStep = null;
	}

	// Token: 0x06006794 RID: 26516 RVA: 0x001E56FC File Offset: 0x001E38FC
	private void InitTutorials(UserState userState)
	{
		for (int i = 0; i < userState.NumTutorials(); i++)
		{
			int idTutorial = userState.GetIdTutorial(i);
			if (idTutorial != -1)
			{
				TutorialStepData stepData = GameData.Instance.GetStepData(idTutorial);
				if (stepData != null && stepData.EnabledTutorial && stepData.TutorialId == stepData.RootTutorial && this._aStateTypes.ContainsKey(stepData.NameClass))
				{
					this._aSteps[stepData.TutorialId] = (Activator.CreateInstance(this._aStateTypes[stepData.NameClass], new object[]
					{
						stepData
					}) as TutorialStep);
				}
			}
		}
	}

	// Token: 0x06006795 RID: 26517 RVA: 0x001E57AC File Offset: 0x001E39AC
	public bool InitTutorial(int stepID, TutorialManager.CallBackEndTutorial callback)
	{
		if (ServiceLocator.Instance.CommandErrorFlag)
		{
			return false;
		}
		bool result = false;
		if (this._currentStep != null)
		{
			this.ClearStep();
		}
		TutorialStepData stepData = GameData.Instance.GetStepData(stepID);
		if (stepData != null)
		{
			if (UserState.Instance.ExistTutorial(stepData.RootTutorial) || stepData.RootTutorial != stepID)
			{
				this._startTutorial = true;
				ProxyPadController.Instance.PadNavigation.LockPress();
				ProxyPadController.Instance.PadNavigation.LockMovement();
				result = this._startTutorial;
				this.CreateScreenBlocked();
				base.StartCoroutine(this.OnStartTutorial(stepData, callback));
			}
			else
			{
				this.SkipTutorial(stepID);
			}
		}
		return result;
	}

	// Token: 0x06006796 RID: 26518 RVA: 0x001E5860 File Offset: 0x001E3A60
	public void SetSpecialCallbackAfterTutorial(TutorialManager.CallBackEndTutorial callback)
	{
		this._callbackFirstGameCenter = delegate()
		{
			this.ThrowCallbackWithDelay(callback, 2f);
		};
	}

	// Token: 0x06006797 RID: 26519 RVA: 0x001E5894 File Offset: 0x001E3A94
	public bool ExistTutorial(TutorialManager.Tutorials idTutorial)
	{
		TutorialConfigData tutorialConfigData = GameData.Instance.GetTutorialConfigData(idTutorial);
		if (tutorialConfigData == null)
		{
			return false;
		}
		int idRootTutorial = tutorialConfigData.IdRootTutorial;
		return UserState.Instance.ExistTutorial(idRootTutorial);
	}

	// Token: 0x06006798 RID: 26520 RVA: 0x001E58C8 File Offset: 0x001E3AC8
	public void SkipTutorial(int stepID)
	{
		TutorialStepData stepData = GameData.Instance.GetStepData(stepID);
		this._removeTutorialById.Add(stepData.TutorialId);
		UserState.Instance.EndTutorial(stepData.RootTutorial);
	}

	// Token: 0x06006799 RID: 26521 RVA: 0x001E5904 File Offset: 0x001E3B04
	public void CheckSkipTutorial(TutorialManager.Tutorials tutorial)
	{
		TutorialConfigData tutorialConfigData = GameData.Instance.GetTutorialConfigData(tutorial);
		if (tutorialConfigData == null)
		{
			return;
		}
		TutorialStepData stepData = GameData.Instance.GetStepData(tutorialConfigData.IdRootTutorial);
		if (this._aSteps.ContainsKey(stepData.TutorialId))
		{
			this.SkipTutorial(stepData.TutorialId);
		}
		this.RemoveTutorials();
	}

	// Token: 0x0600679A RID: 26522 RVA: 0x001E5960 File Offset: 0x001E3B60
	private IEnumerator OnStartTutorial(TutorialStepData stepData, TutorialManager.CallBackEndTutorial callback)
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.1f));
		if (stepData.WaitingTimeBeforeAppear > 0f)
		{
			yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(stepData.WaitingTimeBeforeAppear));
		}
		if (ServiceLocator.Instance.CommandErrorFlag)
		{
			this.CancelTutorial();
		}
		else
		{
			if (GameController.instance)
			{
				GameController.instance.ApplyTimeCounter = false;
			}
			this.DestroyScreenBlocked();
			ProxyPadController.Instance.PadNavigation.UnlockPress();
			ProxyPadController.Instance.PadNavigation.UnlockMovement();
			if (!this._aSteps.ContainsKey(stepData.TutorialId))
			{
				this._aSteps[stepData.TutorialId] = (Activator.CreateInstance(this._aStateTypes[stepData.NameClass], new object[]
				{
					stepData
				}) as TutorialStep);
			}
			this._currentStep = this._aSteps[stepData.TutorialId];
			this._currentStep.SetCallback(callback);
			this._removeTutorialById.Add(stepData.TutorialId);
			if (this._currentStep != null)
			{
				this._currentStep.OnBegin();
			}
		}
		yield break;
	}

	// Token: 0x0600679B RID: 26523 RVA: 0x001E5998 File Offset: 0x001E3B98
	public void ThrowEvent(TutorialStep.TypeButton typeButton = TutorialStep.TypeButton.DEFAULT)
	{
		if (this._currentStep != null && this._currentStep.GetTypeButton() == typeButton)
		{
			this._currentStep.OnThrowEvent();
		}
	}

	// Token: 0x0600679C RID: 26524 RVA: 0x001E59C4 File Offset: 0x001E3BC4
	public void LevelComplete()
	{
		if (this._currentStep != null)
		{
			this._currentStep.OnLevelCompleteEvent();
		}
	}

	// Token: 0x0600679D RID: 26525 RVA: 0x001E59DC File Offset: 0x001E3BDC
	private void Update()
	{
		if (this._currentStep != null)
		{
			this._currentStep.OnUpdate();
			if (this._currentStep.isFinished())
			{
				this.ClearStep();
			}
		}
	}

	// Token: 0x0600679E RID: 26526 RVA: 0x001E5A18 File Offset: 0x001E3C18
	public void FinishTutorial()
	{
		if (GameController.instance)
		{
			GameController.instance.ApplyTimeCounter = true;
		}
		this.DestroyScreenBlocked();
		this.RemoveTutorials();
		this.ClearEpisodePremiumToUnlock();
		this._startTutorial = false;
	}

	// Token: 0x0600679F RID: 26527 RVA: 0x001E5A58 File Offset: 0x001E3C58
	public bool CheckIsLoadTutorials(bool enableNodeMapGUI, TutorialManager.Tutorials typeTutorial, TutorialManager.CallBackEndTutorial callback = null)
	{
		if (TutorialManager.SkipAllTutorials)
		{
			return false;
		}
		bool result = false;
		if (this._aSteps != null)
		{
			foreach (KeyValuePair<int, TutorialStep> keyValuePair in this._aSteps)
			{
				if (keyValuePair.Value != null)
				{
					if (keyValuePair.Value.CanSkipTutorial())
					{
						this.SkipTutorial(keyValuePair.Key);
					}
					else if (keyValuePair.Value.CanBeTrigged(typeTutorial))
					{
						result = this.InitTutorial(keyValuePair.Key, callback);
					}
				}
			}
			this.RemoveTutorials();
		}
		return result;
	}

	// Token: 0x060067A0 RID: 26528 RVA: 0x001E5B28 File Offset: 0x001E3D28
	private void RemoveTutorials()
	{
		for (int i = 0; i < this._removeTutorialById.Count; i++)
		{
			if (this._aSteps.ContainsKey(this._removeTutorialById[i]))
			{
				this._aSteps.Remove(this._removeTutorialById[i]);
			}
		}
		this._removeTutorialById.Clear();
		if (this.CanRemoveCurrentStep())
		{
			this.ClearStep();
		}
	}

	// Token: 0x060067A1 RID: 26529 RVA: 0x001E5BA4 File Offset: 0x001E3DA4
	private bool CanRemoveCurrentStep()
	{
		return this._currentStep != null && this._currentStep.GetTypeTutorial() != TutorialManager.Tutorials.BOOSTER_STORAGE && this._currentStep.GetTypeTutorial() != TutorialManager.Tutorials.DRAGON_BUY;
	}

	// Token: 0x060067A2 RID: 26530 RVA: 0x001E5BE4 File Offset: 0x001E3DE4
	public bool IsTutorialActive(TutorialManager.Tutorials tuto = TutorialManager.Tutorials.NO_TUTORIAL)
	{
		return (this._startTutorial && tuto == TutorialManager.Tutorials.NO_TUTORIAL) || (this._startTutorial && this._currentStep != null && this._currentStep.GetTypeTutorial() == tuto);
	}

	// Token: 0x060067A3 RID: 26531 RVA: 0x001E5C30 File Offset: 0x001E3E30
	public void DestroyTutorial()
	{
		this.ClearStep();
		this._startTutorial = false;
		this.DestroyTutorialScreen(true);
		UIController.Instance.HideTopBlockScreen();
		this._callbackFirstGameCenter = null;
	}

	// Token: 0x060067A4 RID: 26532 RVA: 0x001E5C64 File Offset: 0x001E3E64
	public void DestroyTutorialScreen(bool destroyScreenBlocked = true)
	{
		UIController.Instance.UnLockBackButton();
		if (destroyScreenBlocked)
		{
			this.DestroyScreenBlocked();
		}
		GameObject gameObject = GameObject.Find("GUITutorialMentor");
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	// Token: 0x060067A5 RID: 26533 RVA: 0x001E5CA4 File Offset: 0x001E3EA4
	public void HideMentor()
	{
		GameObject gameObject = GameObject.Find("GUITutorialMentor");
		if (gameObject != null)
		{
			gameObject.GetComponent<TutorialScreen>().HideScreenMentor();
			UIController.Instance.ShowTopBlockScreen();
		}
	}

	// Token: 0x060067A6 RID: 26534 RVA: 0x001E5CE0 File Offset: 0x001E3EE0
	public TutorialManager.Tutorials GetTypeTutorial()
	{
		if (this._currentStep == null)
		{
			return TutorialManager.Tutorials.NO_TUTORIAL;
		}
		return this._currentStep.GetTypeTutorial();
	}

	// Token: 0x060067A7 RID: 26535 RVA: 0x001E5CFC File Offset: 0x001E3EFC
	public void EnableDragon(bool instantEnable)
	{
		if (instantEnable)
		{
			this.Enable();
		}
		else
		{
			base.StartCoroutine(this.OnEnableDragonAfterTutorial());
		}
	}

	// Token: 0x060067A8 RID: 26536 RVA: 0x001E5D1C File Offset: 0x001E3F1C
	private IEnumerator OnEnableDragonAfterTutorial()
	{
		yield return base.StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
		this.Enable();
		yield break;
	}

	// Token: 0x060067A9 RID: 26537 RVA: 0x001E5D38 File Offset: 0x001E3F38
	private void Enable()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = false;
	}

	// Token: 0x060067AA RID: 26538 RVA: 0x001E5D7C File Offset: 0x001E3F7C
	public void CreateScreenBlocked()
	{
		UIController.Instance.LockCamera(true, false);
		if (!this._blockedScreen)
		{
			this._blockedScreen = (UnityEngine.Object.Instantiate(Resources.Load("BlockedScreen"), Vector3.zero, Quaternion.identity) as GameObject);
		}
		UIController.Instance.ShowTopBlockScreen();
		UIController.Instance.LockBackButton();
	}

	// Token: 0x060067AB RID: 26539 RVA: 0x001E5DE0 File Offset: 0x001E3FE0
	private void OnLevelWasLoaded(int level)
	{
		if (this._callbackFirstGameCenter != null)
		{
			if (this._currentStep != null && !this._currentStep.CanThrowCallback())
			{
				return;
			}
			this._callbackFirstGameCenter();
			this._callbackFirstGameCenter = null;
		}
	}

	// Token: 0x060067AC RID: 26540 RVA: 0x001E5E1C File Offset: 0x001E401C
	public void ThrowCallbackWithDelay(TutorialManager.CallBackEndTutorial callback, float time)
	{
		base.StartCoroutine(this.OnThrowCallbackWithDelay(callback, time));
	}

	// Token: 0x060067AD RID: 26541 RVA: 0x001E5E30 File Offset: 0x001E4030
	private IEnumerator OnThrowCallbackWithDelay(TutorialManager.CallBackEndTutorial callback, float time)
	{
		yield return new WaitForSeconds(time);
		if (callback != null)
		{
			callback();
		}
		yield break;
	}

	// Token: 0x060067AE RID: 26542 RVA: 0x001E5E60 File Offset: 0x001E4060
	public Vector3 FocusCameraInTutorialFactory(string name)
	{
		GameObject gameObject = GameObject.Find(name);
		if (gameObject)
		{
			Vector3 a = gameObject.transform.position - Camera.main.transform.position;
			float d = a.magnitude * 0.5f;
			a = a.normalized;
			return a * d + Camera.main.transform.position;
		}
		return Vector3.zero;
	}

	// Token: 0x060067AF RID: 26543 RVA: 0x001E5ED8 File Offset: 0x001E40D8
	public void DestroyScreenBlocked()
	{
		if (this._blockedScreen)
		{
			UnityEngine.Object.Destroy(this._blockedScreen);
			this._blockedScreen = null;
		}
	}

	// Token: 0x060067B0 RID: 26544 RVA: 0x001E5F08 File Offset: 0x001E4108
	public bool CanPressButton()
	{
		return !this.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) || (this._currentStep != null && this._currentStep.CanPressButton());
	}

	// Token: 0x060067B1 RID: 26545 RVA: 0x001E5F40 File Offset: 0x001E4140
	public void WaitAndExecute(Action callback)
	{
		base.StartCoroutine(this.OnWaitAndExecute(callback));
	}

	// Token: 0x060067B2 RID: 26546 RVA: 0x001E5F50 File Offset: 0x001E4150
	private IEnumerator OnWaitAndExecute(Action callback)
	{
		yield return new WaitForSeconds(0.1f);
		callback();
		yield break;
	}

	// Token: 0x060067B3 RID: 26547 RVA: 0x001E5F74 File Offset: 0x001E4174
	public float GetOffsetFromUI()
	{
		return 1000f;
	}

	// Token: 0x060067B4 RID: 26548 RVA: 0x001E5F7C File Offset: 0x001E417C
	public TutorialScreen GetTutorialScreen()
	{
		GameObject gameObject = GameObject.Find("GUITutorialMentor");
		if (gameObject == null)
		{
			GameObject original = (GameObject)Resources.Load("Tutorial/GUITutorialMentor", typeof(GameObject));
			gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
			gameObject.name = "GUITutorialMentor";
		}
		return gameObject.GetComponent<TutorialScreen>();
	}

	// Token: 0x060067B5 RID: 26549 RVA: 0x001E5FD4 File Offset: 0x001E41D4
	public bool IsTutorialRunningOnTopOfExternalPlatform()
	{
		int num = 1;
		return num == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value) || this.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL);
	}

	// Token: 0x060067B6 RID: 26550 RVA: 0x001E6018 File Offset: 0x001E4218
	public CampaignPhaseData GetEpisodePremiumToUnlock()
	{
		if (this._episodePremiumToUnlock == null)
		{
			this._episodePremiumToUnlock = UserState.Instance.GetFirstEpisodeReadyToBuy();
		}
		return this._episodePremiumToUnlock;
	}

	// Token: 0x060067B7 RID: 26551 RVA: 0x001E603C File Offset: 0x001E423C
	private void ClearEpisodePremiumToUnlock()
	{
		this._episodePremiumToUnlock = null;
	}

	// Token: 0x0400591F RID: 22815
	private const float kDelayAppearGameCenter = 2f;

	// Token: 0x04005920 RID: 22816
	public static bool SkipAllTutorials;

	// Token: 0x04005921 RID: 22817
	private Dictionary<string, Type> _aStateTypes;

	// Token: 0x04005922 RID: 22818
	private Dictionary<int, TutorialStep> _aSteps;

	// Token: 0x04005923 RID: 22819
	private List<int> _removeTutorialById;

	// Token: 0x04005924 RID: 22820
	private TutorialStep _currentStep;

	// Token: 0x04005925 RID: 22821
	private bool _startTutorial;

	// Token: 0x04005926 RID: 22822
	private static TutorialManager _instance;

	// Token: 0x04005927 RID: 22823
	private GameObject _blockedScreen;

	// Token: 0x04005928 RID: 22824
	private TutorialManager.CallBackEndTutorial _callbackFirstGameCenter;

	// Token: 0x04005929 RID: 22825
	[HideInInspector]
	public bool skipTutorialChangeDragon;

	// Token: 0x0400592A RID: 22826
	[HideInInspector]
	public int TapsArrow;

	// Token: 0x0400592B RID: 22827
	[HideInInspector]
	public int NodeOpened;

	// Token: 0x0400592C RID: 22828
	private CampaignPhaseData _episodePremiumToUnlock;

	// Token: 0x02000D72 RID: 3442
	public enum TypeTutorial
	{
		// Token: 0x0400592E RID: 22830
		NODEMAP,
		// Token: 0x0400592F RID: 22831
		INGAME
	}

	// Token: 0x02000D73 RID: 3443
	public enum Tutorials
	{
		// Token: 0x04005931 RID: 22833
		NO_TUTORIAL = -1,
		// Token: 0x04005932 RID: 22834
		DRAGON_UPGRADE,
		// Token: 0x04005933 RID: 22835
		DRAGON_BUY,
		// Token: 0x04005934 RID: 22836
		BOOSTER_CHEST,
		// Token: 0x04005935 RID: 22837
		BOOSTER_STORAGE,
		// Token: 0x04005936 RID: 22838
		BOOSTER_ATTACK,
		// Token: 0x04005937 RID: 22839
		FIRST_SESSION,
		// Token: 0x04005938 RID: 22840
		POTION_EXPERIENCE,
		// Token: 0x04005939 RID: 22841
		CHANGE_EPISODE,
		// Token: 0x0400593A RID: 22842
		GATCHA,
		// Token: 0x0400593B RID: 22843
		CHANGE_DRAGON_IN_GAME_EARTH,
		// Token: 0x0400593C RID: 22844
		CHANGE_DRAGON_IN_GAME_FIRE,
		// Token: 0x0400593D RID: 22845
		PLAY_NODE_MAP,
		// Token: 0x0400593E RID: 22846
		CHANGE_DRAGON_IN_GAME_EARTH_SECOND,
		// Token: 0x0400593F RID: 22847
		CHANGE_DRAGON_IN_GAME_FIRE_SECOND,
		// Token: 0x04005940 RID: 22848
		UNLOCK_GRINDING_NODE,
		// Token: 0x04005941 RID: 22849
		RECOMMENDED_LIFE,
		// Token: 0x04005942 RID: 22850
		FAST_TRACK,
		// Token: 0x04005943 RID: 22851
		FAST_TRACK_INGAME,
		// Token: 0x04005944 RID: 22852
		EVOLVE,
		// Token: 0x04005945 RID: 22853
		UNLOCK_PREMIUM_EPISODE
	}

	// Token: 0x02000EA9 RID: 3753
	// (Invoke) Token: 0x06007062 RID: 28770
	public delegate void CallBackEndTutorial();
}
