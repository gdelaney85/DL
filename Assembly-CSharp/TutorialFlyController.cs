using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200092F RID: 2351
public class TutorialFlyController : TutorialController
{
	// Token: 0x06004381 RID: 17281 RVA: 0x001277CC File Offset: 0x001259CC
	private void Start()
	{
		this.Init();
		this.CheckSkipTutorial();
	}

	// Token: 0x06004382 RID: 17282 RVA: 0x001277DC File Offset: 0x001259DC
	private void Update()
	{
		DragonCharacterController dragon = base.GetDragon();
		DragonMovementControllerGlide component = dragon.GetComponent<DragonMovementControllerGlide>();
		if (this._screenActive && component && component.FlyingCounter > 0f && this._guiTutorial)
		{
			this._screenActive = false;
			this._guiTutorial.DissapearScreenAttack();
		}
		if (component && component.FlyingCounter > 1f)
		{
			this.DragonFlies();
		}
	}

	// Token: 0x06004383 RID: 17283 RVA: 0x00127860 File Offset: 0x00125A60
	public override void StartTutorial()
	{
		this._enabledTutorial = true;
		this._jc = GameController.instance.JoystickControllerRef;
		base.GetDragon().GetInputController()._ignoreMovement = true;
		this._jc.JumpButton.GetComponent<HighlightButton>().HighLight();
		this.OnStartTutorial();
	}

	// Token: 0x06004384 RID: 17284 RVA: 0x001278B0 File Offset: 0x00125AB0
	private void OnStartTutorial()
	{
		this._guiTutorial = base.CreateTutorialScreen();
		GameController.instance.CurrentTutorial = TutorialType.GLIDE;
		this._guiTutorial.EnableTutorial(true);
		this._enabledTutorial = true;
		EventTrackerHelper.Funnel("GameEvent", this.jumpTutorialId);
		base.GetDragon().TutorialFly = this;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = false;
		base.ShowScreen(true);
	}

	// Token: 0x06004385 RID: 17285 RVA: 0x00127924 File Offset: 0x00125B24
	public void DragonJumps()
	{
		DragonCharacterController dragon = base.GetDragon();
		if (this._enabledTutorial && !this._completed)
		{
			dragon.TutorialNoGravity = true;
			dragon.GetInputController()._ignoreMovement = true;
			this._guiTutorial.ChangeGlideStepText();
			this._jc.FlyButton.GetComponent<HighlightButton>().HightLightGlide();
			this._jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			this._jc.EnableArrowTutorialFly(true, "tid_tutorial_hold");
			if (base.transform.GetChild(0).FindChild("TutorialBarrierAdvance"))
			{
				UnityEngine.Object.Destroy(base.transform.GetChild(0).FindChild("TutorialBarrierAdvance").gameObject);
			}
		}
	}

	// Token: 0x06004386 RID: 17286 RVA: 0x001279E8 File Offset: 0x00125BE8
	public void DragonFlies()
	{
		DragonCharacterController dragon = base.GetDragon();
		if (this._enabledTutorial && !this._completed)
		{
			this._jc.FlyButton.GetComponent<HighlightButton>().StopHighLight();
			this._jc.JumpButton.GetComponent<HighlightButton>().StopHighLight();
			this._jc.EnableArrowTutorialFly(false, string.Empty);
			this._completed = true;
			dragon.TutorialNoGravity = false;
			if (base.transform.GetChild(0).FindChild("TutorialBarrierAdvance"))
			{
				UnityEngine.Object.Destroy(base.transform.GetChild(0).FindChild("TutorialBarrierAdvance").gameObject);
			}
			this._guiTutorial.DissapearScreenAttack();
			dragon.GetInputController()._ignoreMovement = false;
			base.StartCoroutine(this.RewardAndShowTutorialComplete(1f));
			EventTrackerHelper.Funnel("GameEvent", this.flyTutorialId);
		}
	}

	// Token: 0x06004387 RID: 17287 RVA: 0x00127AD4 File Offset: 0x00125CD4
	private IEnumerator RewardAndShowTutorialComplete(float seconds)
	{
		if (GameController.instance)
		{
			GameController.instance.ApplyTimeCounter = true;
		}
		DragonCharacterController dcc = base.GetDragon();
		this._guiTutorial.ShowRewardForStep();
		this._guiTutorial.RemoveScreens();
		yield return new WaitForSeconds(seconds);
		GameController.instance.CurrentTutorial = TutorialType.NONE;
		GameController.instance.GuiMain.ItemsButton.GetComponent<Collider>().enabled = true;
		dcc.TutorialFly = null;
		UnityEngine.Object.Destroy(base.gameObject);
		UnityEngine.Object.Destroy(this._guiTutorial.gameObject);
		yield break;
	}

	// Token: 0x04003550 RID: 13648
	public int jumpTutorialId;

	// Token: 0x04003551 RID: 13649
	public int flyTutorialId;

	// Token: 0x04003552 RID: 13650
	private bool _screenActive = true;
}
