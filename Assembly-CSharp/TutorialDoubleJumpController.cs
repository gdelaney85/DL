using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200092D RID: 2349
public class TutorialDoubleJumpController : TutorialController
{
	// Token: 0x06004373 RID: 17267 RVA: 0x0012743C File Offset: 0x0012563C
	private void Start()
	{
		this.Init();
		this.CheckSkipTutorial();
	}

	// Token: 0x06004374 RID: 17268 RVA: 0x0012744C File Offset: 0x0012564C
	public override void StartTutorial()
	{
		this._jc = GameController.instance.JoystickControllerRef;
		base.StartCoroutine(this.BlockedControls());
		base.GetDragon().GetInputController()._ignoreMovement = true;
		this._jc.JumpButton.GetComponent<HighlightButton>().HighLight();
		this._jc.EnableLabelArrow(true, string.Empty);
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = false;
		this.OnStartTutorial();
	}

	// Token: 0x06004375 RID: 17269 RVA: 0x001274D0 File Offset: 0x001256D0
	private void OnStartTutorial()
	{
		this._guiTutorial = base.CreateTutorialScreen();
		GameController.instance.CurrentTutorial = TutorialType.BASIC;
		this._guiTutorial.EnableTutorial(true);
		this._enabledTutorial = true;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep1);
		base.GetDragon().TutorialDoubleJump = this;
		base.ShowScreen(true);
	}

	// Token: 0x06004376 RID: 17270 RVA: 0x0012752C File Offset: 0x0012572C
	private IEnumerator BlockedControls()
	{
		base.GetDragon().GetInputController().IgnoreInput = true;
		yield return new WaitForSeconds(1f);
		base.GetDragon().GetInputController().IgnoreInput = false;
		yield break;
	}

	// Token: 0x06004377 RID: 17271 RVA: 0x00127548 File Offset: 0x00125748
	public void DragonFirstJump()
	{
		DragonCharacterController dragon = base.GetDragon();
		dragon.TutorialNoGravity = true;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep2);
		dragon.GetInputController()._ignoreMovement = true;
		this._guiTutorial.ChangeDoubleStepText();
		this._guiTutorial.DissapearScreenAttack();
		this._jc.EnableLabelArrow(true, "tid_tutorial_tap_twice");
		if (base.transform.GetChild(0).FindChild("TutorialBarrierAdvance"))
		{
			UnityEngine.Object.Destroy(base.transform.GetChild(0).FindChild("TutorialBarrierAdvance").gameObject);
		}
	}

	// Token: 0x06004378 RID: 17272 RVA: 0x001275E8 File Offset: 0x001257E8
	public void DragonJumps()
	{
		if (this._enabledTutorial && !this._completed)
		{
			if (this._count == 0)
			{
				this._count++;
				this.DragonFirstJump();
			}
			else
			{
				this.DragonSecondJump();
			}
		}
	}

	// Token: 0x06004379 RID: 17273 RVA: 0x00127638 File Offset: 0x00125838
	public void DragonSecondJump()
	{
		DragonCharacterController dragon = base.GetDragon();
		this._jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
		this._jc.ShowCheck();
		this._completed = true;
		dragon.TutorialNoGravity = false;
		dragon.GetInputController()._ignoreMovement = false;
		base.StartCoroutine(this.RewardAndShowTutorialComplete(1f));
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep4);
	}

	// Token: 0x0600437A RID: 17274 RVA: 0x001276A8 File Offset: 0x001258A8
	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		DragonCharacterController dcc = base.GetDragon();
		this._guiTutorial.ShowRewardForStep();
		this._guiTutorial.RemoveScreens();
		yield return new WaitForSeconds(seconds);
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		dcc.TutorialDoubleJump = null;
		dcc.GetInputController()._ignoreMovement = false;
		UnityEngine.Object.Destroy(base.gameObject);
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = true;
		UnityEngine.Object.Destroy(this._guiTutorial.gameObject);
		yield break;
	}

	// Token: 0x0400354B RID: 13643
	public int startTutorialId;

	// Token: 0x0400354C RID: 13644
	public int jumpTutorialId;

	// Token: 0x0400354D RID: 13645
	public int doubleJumpTutorialId;
}
