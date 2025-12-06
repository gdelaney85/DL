using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000929 RID: 2345
public class TutorialClimbController : TutorialController
{
	// Token: 0x17000890 RID: 2192
	// (get) Token: 0x06004349 RID: 17225 RVA: 0x00126720 File Offset: 0x00124920
	public bool BlockJump
	{
		get
		{
			return this._stepClimb != TutorialClimbController.PhaseTutorialClimb.JUMP;
		}
	}

	// Token: 0x0600434A RID: 17226 RVA: 0x00126730 File Offset: 0x00124930
	private void Start()
	{
		this.Init();
	}

	// Token: 0x0600434B RID: 17227 RVA: 0x00126738 File Offset: 0x00124938
	private void UpdatePositionInWall(DragonCharacterController dcc)
	{
		if (this._axisFixed == -1000f)
		{
			return;
		}
		if ((base.transform.localRotation.eulerAngles.y == -90f || base.transform.localRotation.eulerAngles.y == 270f) && dcc.transform.position.x > this._axisFixed + this.minSep)
		{
			Vector3 position = dcc.transform.position;
			position.x = this._axisFixed + this.minSep;
			dcc.transform.position = position;
		}
		else if ((base.transform.localRotation.eulerAngles.y == -90f || base.transform.localRotation.eulerAngles.y == 270f) && dcc.transform.position.x < this._axisFixed - this.minSep)
		{
			Vector3 position2 = dcc.transform.position;
			position2.x = this._axisFixed - this.minSep;
			dcc.transform.position = position2;
		}
		else if (base.transform.localRotation.eulerAngles.y == 0f && dcc.transform.position.z < this._axisFixed - this.minSep)
		{
			Vector3 position3 = dcc.transform.position;
			position3.z = this._axisFixed - this.minSep;
			dcc.transform.position = position3;
		}
		else if (base.transform.localRotation.eulerAngles.y == 0f && dcc.transform.position.z > this._axisFixed + this.minSep)
		{
			Vector3 position4 = dcc.transform.position;
			position4.z = this._axisFixed + this.minSep;
			dcc.transform.position = position4;
		}
	}

	// Token: 0x0600434C RID: 17228 RVA: 0x00126998 File Offset: 0x00124B98
	private void Update()
	{
		if (this._completed)
		{
			return;
		}
		DragonCharacterController dragon = base.GetDragon();
		if (dragon && dragon.GetComponent<DragonMovementControllerWallClimb>() && !dragon.GetComponent<DragonMovementControllerWallClimb>().Climbing && this._stepClimb == TutorialClimbController.PhaseTutorialClimb.CLIMB)
		{
			dragon.transform.forward = base.transform.forward;
		}
		if (this._screenActive && dragon.GetComponent<DragonMovementControllerWallClimb>() && dragon.GetComponent<DragonMovementControllerWallClimb>().ClimbingCounter > 0f && this._guiTutorial)
		{
			this._screenActive = false;
			this._guiTutorial.DissapearScreenAttack();
		}
		if (dragon.GetComponent<DragonMovementControllerWallClimb>() && !dragon.GetComponent<DragonMovementControllerWallClimb>().Climbing && this._stepClimb == TutorialClimbController.PhaseTutorialClimb.CLIMB)
		{
			this.UpdatePositionInWall(dragon);
			dragon.GetInputController()._ignoreMovement = true;
		}
		else if (this._stepClimb == TutorialClimbController.PhaseTutorialClimb.CLIMB)
		{
			dragon.GetInputController()._ignoreMovement = false;
			this.UpdatePositionInWall(dragon);
		}
		if (dragon.GetComponent<DragonMovementControllerWallClimb>() && dragon.GetComponent<DragonMovementControllerWallClimb>().ClimbingCounter > 1.5f)
		{
			this.DragonClimb();
		}
		if (dragon.GetComponent<DragonMovementControllerWallClimb>() && dragon.transform.position.y >= this.MaxHeight.transform.position.y)
		{
			dragon.TutorialNoGravity = false;
			this._stepClimb = TutorialClimbController.PhaseTutorialClimb.DOWN;
			this.invisibleWall.enabled = false;
		}
		if (dragon.IsGrounded && this._stepClimb == TutorialClimbController.PhaseTutorialClimb.DOWN)
		{
			this._stepClimb = TutorialClimbController.PhaseTutorialClimb.JUMP;
		}
		if (dragon.IsGrounded && dragon.transform.position.y >= this.MaxHeight.transform.position.y && dragon.transform.up.y == 1f)
		{
			this.DragonClimb();
		}
	}

	// Token: 0x0600434D RID: 17229 RVA: 0x00126BC0 File Offset: 0x00124DC0
	private void FixedUpdate()
	{
		DragonCharacterController dragon = base.GetDragon();
		DragonData dragonById = GameData.Instance.GetDragonById(dragon.DragonID);
		if (this._magnetWall >= 0f && this._magnetWall < 0.5f)
		{
			this._magnetWall += Time.deltaTime;
			dragon.GetComponent<CharacterController>().Move(dragon.transform.forward * dragonById.CalcSpeedForDragon(UserState.Instance.GetDragonLevel(dragon.DragonID)) * Time.deltaTime);
		}
		else if (this._magnetWall >= 0.5f)
		{
			this._magnetWall = -1f;
			if (base.transform.forward.x != 0f)
			{
				this._axisFixed = dragon.transform.position.x;
			}
			else
			{
				this._axisFixed = dragon.transform.position.z;
			}
		}
	}

	// Token: 0x0600434E RID: 17230 RVA: 0x00126CC8 File Offset: 0x00124EC8
	public override void StartTutorial()
	{
		base.GetDragon().GetInputController().IgnoreInput = false;
		this._enabledTutorial = true;
		this._jc = GameController.instance.JoystickControllerRef;
		base.GetDragon().GetInputController()._ignoreMovement = true;
		this._jc.JumpButton.GetComponent<HighlightButton>().HighLight();
		this.OnStartTutorial();
		TutorialManager.Instance.DestroyScreenBlocked();
		UIController.Instance.ShowTopBlockScreen();
	}

	// Token: 0x0600434F RID: 17231 RVA: 0x00126D40 File Offset: 0x00124F40
	private void OnStartTutorial()
	{
		this._guiTutorial = base.CreateTutorialScreen();
		GameController.instance.CurrentTutorial = TutorialType.CLIMB;
		this._guiTutorial.EnableTutorial(true);
		this._enabledTutorial = true;
		this._currentTutorialStep = TutorialController.TutorialEvent.TutorialEventClimb;
		EventTrackerHelper.Funnel("GameEvent", this.jumpTracker);
		base.GetDragon().TutorialClimb = this;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = false;
		base.ShowScreen(true);
	}

	// Token: 0x06004350 RID: 17232 RVA: 0x00126DBC File Offset: 0x00124FBC
	public void DragonJumps()
	{
		DragonCharacterController dragon = base.GetDragon();
		if (this._enabledTutorial && !this._completed)
		{
			this._stepClimb = TutorialClimbController.PhaseTutorialClimb.CLIMB;
			this._magnetWall = 0f;
			dragon.TutorialNoGravity = true;
			this._guiTutorial.ChangeClimbStepText();
			base.GetDragon().GetInputController()._ignoreMovement = false;
			dragon.DragonMovementController.ForceMaxJumpCount();
			this._jc.FlyButton.GetComponent<HighlightButton>().HightLightGlide();
			this._jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			this._jc.EnableArrowTutorialFly(true, "tid_tutorial_hold");
			this.invisibleWall.enabled = true;
		}
	}

	// Token: 0x06004351 RID: 17233 RVA: 0x00126E70 File Offset: 0x00125070
	public void DragonClimb()
	{
		DragonCharacterController dragon = base.GetDragon();
		if (this._enabledTutorial && !this._completed)
		{
			this._jc.FlyButton.GetComponent<HighlightButton>().StopHighLight();
			this._jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			this._jc.EnableArrowTutorialFly(false, string.Empty);
			this._completed = true;
			dragon.TutorialNoGravity = false;
			dragon.GetInputController()._ignoreMovement = false;
			this._guiTutorial.DissapearScreenAttack();
			UIController.Instance.HideTopBlockScreen();
			TutorialManager.Instance.LevelComplete();
			base.StartCoroutine(this.RewardAndShowTutorialComplete(1f));
			EventTrackerHelper.Funnel("GameEvent", this.climbTracker);
		}
	}

	// Token: 0x06004352 RID: 17234 RVA: 0x00126F30 File Offset: 0x00125130
	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		DragonCharacterController dcc = base.GetDragon();
		this._guiTutorial.ShowRewardForStep();
		this._guiTutorial.RemoveScreens();
		yield return new WaitForSeconds(seconds);
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = true;
		dcc.TutorialClimb = null;
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Destroy(this._guiTutorial.gameObject);
		yield break;
	}

	// Token: 0x0400352B RID: 13611
	private const float kInitAxisFixed = -1000f;

	// Token: 0x0400352C RID: 13612
	public GameObject MaxHeight;

	// Token: 0x0400352D RID: 13613
	public int jumpTracker = 8176;

	// Token: 0x0400352E RID: 13614
	public int climbTracker = 8177;

	// Token: 0x0400352F RID: 13615
	public Collider invisibleWall;

	// Token: 0x04003530 RID: 13616
	private float _magnetWall = -1f;

	// Token: 0x04003531 RID: 13617
	private bool _screenActive = true;

	// Token: 0x04003532 RID: 13618
	private float _axisFixed = -1000f;

	// Token: 0x04003533 RID: 13619
	private TutorialClimbController.PhaseTutorialClimb _stepClimb;

	// Token: 0x04003534 RID: 13620
	private float minSep = 0.5f;

	// Token: 0x0200092A RID: 2346
	public enum PhaseTutorialClimb
	{
		// Token: 0x04003536 RID: 13622
		JUMP,
		// Token: 0x04003537 RID: 13623
		CLIMB,
		// Token: 0x04003538 RID: 13624
		DOWN
	}
}
