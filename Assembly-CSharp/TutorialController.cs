using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200092B RID: 2347
public class TutorialController : MonoBehaviour
{
	// Token: 0x06004354 RID: 17236 RVA: 0x00126F64 File Offset: 0x00125164
	private void Awake()
	{
		TutorialController.instance = this;
	}

	// Token: 0x06004355 RID: 17237 RVA: 0x00126F6C File Offset: 0x0012516C
	private void Start()
	{
		this.Init();
		if (UserState.Instance.CurrentLevel == 1)
		{
			this.LoadVideo();
		}
	}

	// Token: 0x06004356 RID: 17238 RVA: 0x00126F8C File Offset: 0x0012518C
	protected virtual void Init()
	{
		this._currentTutorialStep = TutorialController.TutorialEvent.TutorialEventDisabled;
	}

	// Token: 0x06004357 RID: 17239 RVA: 0x00126F98 File Offset: 0x00125198
	protected virtual void CheckSkipTutorial()
	{
		this._enabledTutorial = false;
	}

	// Token: 0x06004358 RID: 17240 RVA: 0x00126FA4 File Offset: 0x001251A4
	private void LoadVideo()
	{
		if (OSAppNotificationTracker.Instance != null)
		{
			OSAppNotificationTracker.Instance.ReadyToPlayVideo = true;
		}
	}

	// Token: 0x06004359 RID: 17241 RVA: 0x00126FC4 File Offset: 0x001251C4
	public GUITutorial GetTutorialScreen()
	{
		return this._guiTutorial;
	}

	// Token: 0x0600435A RID: 17242 RVA: 0x00126FCC File Offset: 0x001251CC
	public virtual void StartTutorial()
	{
		this._enabledTutorial = true;
		this._jc = GameController.instance.JoystickControllerRef;
		GameController.instance.CurrentTutorial = TutorialType.BASIC;
		this.ShowScreen(false);
	}

	// Token: 0x0600435B RID: 17243 RVA: 0x00126FF8 File Offset: 0x001251F8
	public GUITutorial CreateTutorialScreen()
	{
		GameObject gameObject = GameObject.Find("GUITutorial");
		if (!gameObject)
		{
			gameObject = (UnityEngine.Object.Instantiate(Resources.Load("Tutorial/GUITutorial")) as GameObject);
			gameObject.name = "GUITutorial";
		}
		return gameObject.GetComponent<GUITutorial>();
	}

	// Token: 0x0600435C RID: 17244 RVA: 0x00127044 File Offset: 0x00125244
	protected void ShowScreen(bool isBigTutorial)
	{
		if (!this._guiTutorial)
		{
			this._guiTutorial = UnityEngine.Object.FindObjectOfType<GUITutorial>();
		}
		this._guiTutorial.EnableTutorial(true);
		if (this._currentTutorialStep != TutorialController.TutorialEvent.TutorialEventClimb)
		{
			this._currentTutorialStep = this.FirstEventTutorial;
		}
		this._guiTutorial.ShowTutorialStep(this._currentTutorialStep, isBigTutorial, true);
	}

	// Token: 0x0600435D RID: 17245 RVA: 0x001270A4 File Offset: 0x001252A4
	public void OnTriggerEvent()
	{
		if (this._guiTutorial == null)
		{
			return;
		}
		this._enabledTutorial = true;
		this._guiTutorial.ShowTutorialStep(this._currentTutorialStep, this._currentTutorialStep == TutorialController.TutorialEvent.TutorialEventKill, true);
	}

	// Token: 0x0600435E RID: 17246 RVA: 0x001270E8 File Offset: 0x001252E8
	public void OnDissapearScreen()
	{
		this._guiTutorial.DissapearScreenAttack();
	}

	// Token: 0x0600435F RID: 17247 RVA: 0x001270F8 File Offset: 0x001252F8
	private void EventMoveJoystickComplete()
	{
		this._guiTutorial.ShowRewardForStep();
		this._currentTutorialStep = TutorialController.TutorialEvent.TutorialEventJump;
		this.GetDragon().GetInputController()._ignoreMovement = false;
	}

	// Token: 0x06004360 RID: 17248 RVA: 0x00127120 File Offset: 0x00125320
	private void EventJumpComplete()
	{
		this._guiTutorial.ShowRewardForStep();
		this._currentTutorialStep = TutorialController.TutorialEvent.TutorialEventKill;
		JoystickController joystickControllerRef = GameController.instance.JoystickControllerRef;
		joystickControllerRef.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		joystickControllerRef.EnableArrowTutorialJump(false);
	}

	// Token: 0x06004361 RID: 17249 RVA: 0x00127164 File Offset: 0x00125364
	private void EventKillComplete()
	{
		this._guiTutorial.ShowRewardForStep();
		JoystickController joystickControllerRef = GameController.instance.JoystickControllerRef;
		joystickControllerRef.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		this.DestroyBarrierEnemy();
		this._currentTutorialStep = TutorialController.TutorialEvent.TutorialEventDoubleJump;
	}

	// Token: 0x06004362 RID: 17250 RVA: 0x001271A4 File Offset: 0x001253A4
	private void EventDoubleJumpComplete()
	{
		if (this._count == 0)
		{
			this.PassToDoubleJump();
		}
		else
		{
			this.FinishDoubleJump();
		}
	}

	// Token: 0x06004363 RID: 17251 RVA: 0x001271C4 File Offset: 0x001253C4
	private void PassToDoubleJump()
	{
		this._count++;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpClickJumpFirstLevel);
		this.GetDragon().TutorialNoGravity = true;
		this._guiTutorial.ChangeStep4Text();
	}

	// Token: 0x06004364 RID: 17252 RVA: 0x00127208 File Offset: 0x00125408
	private void FinishDoubleJump()
	{
		this._guiTutorial.ShowRewardForStep();
		this._currentTutorialStep = TutorialController.TutorialEvent.TutorialEventDisabled;
		this.GetDragon().TutorialNoGravity = false;
		this.GetDragon().GetInputController()._ignoreMovement = false;
		base.StartCoroutine(this.RewardAndShowTutorialComplete(2f));
		GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpClickDoubleJumpFirstLevel);
	}

	// Token: 0x06004365 RID: 17253 RVA: 0x00127280 File Offset: 0x00125480
	protected DragonCharacterController GetDragon()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}

	// Token: 0x06004366 RID: 17254 RVA: 0x00127294 File Offset: 0x00125494
	public void TutorialEventComplete()
	{
		if (GameController.instance != null)
		{
			GameController.instance.ApplyTimeCounter = true;
		}
		switch (this._currentTutorialStep)
		{
		case TutorialController.TutorialEvent.TutorialEventJoystickMove:
			this.EventMoveJoystickComplete();
			this._enabledTutorial = false;
			break;
		case TutorialController.TutorialEvent.TutorialEventJump:
			this.EventJumpComplete();
			this._enabledTutorial = false;
			break;
		case TutorialController.TutorialEvent.TutorialEventKill:
			this.EventKillComplete();
			this._enabledTutorial = false;
			break;
		case TutorialController.TutorialEvent.TutorialEventDoubleJump:
			this.EventDoubleJumpComplete();
			break;
		}
	}

	// Token: 0x06004367 RID: 17255 RVA: 0x00127324 File Offset: 0x00125524
	public bool IsTutorialJumpOrDoubleEnabled()
	{
		return this.IsTutorialJumpEnabled() || this.IsTutorialDoubleJump() || this.IsTutorialDoubleJumpExtendedEnabled();
	}

	// Token: 0x06004368 RID: 17256 RVA: 0x00127348 File Offset: 0x00125548
	public bool IsTutorialDoubleJumpOrDoubleJumpExtended()
	{
		return this.IsTutorialDoubleJump() || this.IsTutorialDoubleJumpExtendedEnabled();
	}

	// Token: 0x06004369 RID: 17257 RVA: 0x00127360 File Offset: 0x00125560
	public bool IsTutorialDoubleJump()
	{
		return TutorialController.instance.IsTutorialEnabled(TutorialController.TutorialEvent.TutorialEventDoubleJump);
	}

	// Token: 0x0600436A RID: 17258 RVA: 0x00127370 File Offset: 0x00125570
	public bool IsTutorialJumpEnabled()
	{
		return TutorialController.instance.IsTutorialEnabled(TutorialController.TutorialEvent.TutorialEventJump);
	}

	// Token: 0x0600436B RID: 17259 RVA: 0x00127380 File Offset: 0x00125580
	public bool IsTutorialDoubleJumpExtendedEnabled()
	{
		return TutorialController.instance.IsTutorialEnabled(TutorialController.TutorialEvent.TutorialEventDoubleJumpExtended);
	}

	// Token: 0x0600436C RID: 17260 RVA: 0x00127390 File Offset: 0x00125590
	public bool IsTutorialGlideEnabled()
	{
		return TutorialController.instance.IsTutorialEnabled(TutorialController.TutorialEvent.TutorialEventGlide);
	}

	// Token: 0x0600436D RID: 17261 RVA: 0x001273A0 File Offset: 0x001255A0
	public bool IsTutorialEnabled(TutorialController.TutorialEvent tutorialStep)
	{
		return this._currentTutorialStep == tutorialStep && this._enabledTutorial;
	}

	// Token: 0x0600436E RID: 17262 RVA: 0x001273B8 File Offset: 0x001255B8
	private void DestroyBarrierEnemy()
	{
		UnityEngine.Object.Destroy(GameObject.Find("TutorialBlocker"));
	}

	// Token: 0x0600436F RID: 17263 RVA: 0x001273CC File Offset: 0x001255CC
	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		this.WaitAndHideTutorial();
		yield break;
	}

	// Token: 0x06004370 RID: 17264 RVA: 0x001273F8 File Offset: 0x001255F8
	private void WaitAndHideTutorial()
	{
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Destroy(this._guiTutorial.gameObject);
	}

	// Token: 0x06004371 RID: 17265 RVA: 0x0012742C File Offset: 0x0012562C
	private void OnDisable()
	{
		TutorialController.instance = null;
	}

	// Token: 0x04003539 RID: 13625
	public static TutorialController instance;

	// Token: 0x0400353A RID: 13626
	public TutorialController.TutorialEvent FirstEventTutorial;

	// Token: 0x0400353B RID: 13627
	public StartTriggerTutorial startTriggerTutorial;

	// Token: 0x0400353C RID: 13628
	protected TutorialController.TutorialEvent _currentTutorialStep;

	// Token: 0x0400353D RID: 13629
	protected int _count;

	// Token: 0x0400353E RID: 13630
	protected bool _completed;

	// Token: 0x0400353F RID: 13631
	protected bool _enabledTutorial;

	// Token: 0x04003540 RID: 13632
	protected GUITutorial _guiTutorial;

	// Token: 0x04003541 RID: 13633
	protected JoystickController _jc;

	// Token: 0x0200092C RID: 2348
	public enum TutorialEvent
	{
		// Token: 0x04003543 RID: 13635
		TutorialEventDisabled = -1,
		// Token: 0x04003544 RID: 13636
		TutorialEventJoystickMove,
		// Token: 0x04003545 RID: 13637
		TutorialEventJump,
		// Token: 0x04003546 RID: 13638
		TutorialEventKill,
		// Token: 0x04003547 RID: 13639
		TutorialEventDoubleJump,
		// Token: 0x04003548 RID: 13640
		TutorialEventGlide,
		// Token: 0x04003549 RID: 13641
		TutorialEventDoubleJumpExtended,
		// Token: 0x0400354A RID: 13642
		TutorialEventClimb
	}
}
