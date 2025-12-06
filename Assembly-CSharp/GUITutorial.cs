using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A8A RID: 2698
public class GUITutorial : MonoBehaviour
{
	// Token: 0x14000096 RID: 150
	// (add) Token: 0x06004FB9 RID: 20409 RVA: 0x0016A7C0 File Offset: 0x001689C0
	// (remove) Token: 0x06004FBA RID: 20410 RVA: 0x0016A7DC File Offset: 0x001689DC
	public event GUITutorial.DissapearScreen OnDissapear;

	// Token: 0x06004FBB RID: 20411 RVA: 0x0016A7F8 File Offset: 0x001689F8
	private void Update()
	{
		if (this.OnDissapear != null && this.OnDissapear())
		{
			this.DissapearScreenAttack();
		}
	}

	// Token: 0x06004FBC RID: 20412 RVA: 0x0016A81C File Offset: 0x00168A1C
	public void DissapearScreenAttack()
	{
		if (this.TutorialText.enabled)
		{
			this.OnDissapear = null;
			this.TutorialScreen.gameObject.SetActive(false);
			this.TutorialScreenBig.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004FBD RID: 20413 RVA: 0x0016A864 File Offset: 0x00168A64
	public void RemoveScreens()
	{
		this.TutorialScreen.RemoveScreens();
		this.TutorialScreenBig.RemoveScreens();
	}

	// Token: 0x06004FBE RID: 20414 RVA: 0x0016A87C File Offset: 0x00168A7C
	private void ReloadScreenAnimation(int step, bool screenBig)
	{
		ChangeTextureTutorial changeTextureTutorial = (!screenBig) ? this.TutorialScreen : this.TutorialScreenBig;
		List<GameObject> list = new List<GameObject>();
		if (step < this.texturesTutorialData.Count)
		{
			TextureTutorialData textureTutorialData = this.texturesTutorialData[step];
			this.TutorialScreen.Textures.Clear();
			this.TutorialScreenBig.Textures.Clear();
			for (int i = 0; i < textureTutorialData.texturesToPass.Count; i++)
			{
				list.Add(textureTutorialData.texturesToPass[i]);
			}
			changeTextureTutorial.ChangeTextures(list);
			changeTextureTutorial.MainImageTime = textureTutorialData.MainImageTime;
			changeTextureTutorial.TimeBetweenImages = textureTutorialData.TimeBetweenImages;
			changeTextureTutorial.LastImageTime = textureTutorialData.LastImageTime;
		}
	}

	// Token: 0x06004FBF RID: 20415 RVA: 0x0016A940 File Offset: 0x00168B40
	public void EnableTutorial(bool enabled)
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = false;
		}
		this.TutorialMain.gameObject.SetActive(enabled);
	}

	// Token: 0x06004FC0 RID: 20416 RVA: 0x0016A97C File Offset: 0x00168B7C
	public void ShowTutorialStep(TutorialController.TutorialEvent step, bool isScreenBig, bool reloadScreen = true)
	{
		if (GameController.instance != null)
		{
			GameController.instance.ApplyTimeCounter = false;
		}
		this.TutorialText.gameObject.SetActive(true);
		if (isScreenBig)
		{
			this.TutorialScreenBig.gameObject.SetActive(true);
			this.TutorialScreen.gameObject.SetActive(false);
		}
		else
		{
			this.TutorialScreen.gameObject.SetActive(true);
			this.TutorialScreenBig.gameObject.SetActive(false);
		}
		if (reloadScreen)
		{
			this.ReloadScreenAnimation((int)step, isScreenBig);
		}
		switch (step)
		{
		case TutorialController.TutorialEvent.TutorialEventJoystickMove:
			this.TutorialText.SetKey("Tutorial1", false);
			this.TutorialStepReward.SetKey("VGood", false);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventTouchMoveJoystickFirstLevel);
			break;
		case TutorialController.TutorialEvent.TutorialEventJump:
			this.TutorialText.SetKey("Tutorial3", false);
			this.TutorialStepReward.SetKey("Awesome", false);
			GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().HighLight();
			GameController.instance.JoystickControllerRef.EnableArrowTutorialJump(true);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventJumpButtonFirstLevel);
			break;
		case TutorialController.TutorialEvent.TutorialEventKill:
			this.TutorialText.SetKey("Tutorial7", false);
			this.TutorialStepReward.SetKey("Maravellous", false);
			TutorialEnemyArrow.Instance.Highlight();
			GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().HighLight();
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventJumpOnEnemyFirstLevel);
			base.StartCoroutine(this.BlockedMovement(2f));
			break;
		case TutorialController.TutorialEvent.TutorialEventDoubleJump:
			this.TutorialText.SetKey("Tutorial4", false);
			this.TutorialStepReward.SetKey("Maravellous", false);
			GameController.instance.JoystickControllerRef.JumpButton.GetComponent<HighlightButton>().HighLight();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = true;
			base.StartCoroutine(this.BlockedMovement(0.5f));
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpFirstStepFirstLevel);
			break;
		case TutorialController.TutorialEvent.TutorialEventGlide:
			this.TutorialText.SetKey("tid_tutorial_double_jump_step_1", false);
			this.TutorialStepReward.SetKey("VGood", false);
			break;
		case TutorialController.TutorialEvent.TutorialEventDoubleJumpExtended:
			this.TutorialText.SetKey("tid_tutorial_double_jump_step_1", false);
			this.TutorialStepReward.SetKey("Maravellous", false);
			break;
		case TutorialController.TutorialEvent.TutorialEventClimb:
			this.TutorialText.SetKey("tid_tutorial_double_jump_step_1", false);
			this.TutorialStepReward.SetKey("VGood", false);
			break;
		}
	}

	// Token: 0x06004FC1 RID: 20417 RVA: 0x0016AC2C File Offset: 0x00168E2C
	private IEnumerator BlockedMovement(float blocked)
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		yield return new WaitForSeconds(blocked);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		yield break;
	}

	// Token: 0x06004FC2 RID: 20418 RVA: 0x0016AC50 File Offset: 0x00168E50
	public void ShowRewardForStep()
	{
		this.TutorialStepReward.gameObject.SetActive(true);
		this.TutorialText.SetText(string.Empty, false);
		this.TutorialText.gameObject.SetActive(false);
		this.TutorialScreen.RemoveScreens();
		this.TutorialScreen.gameObject.SetActive(false);
		this.TutorialScreenBig.RemoveScreens();
		this.TutorialScreenBig.gameObject.SetActive(false);
	}

	// Token: 0x06004FC3 RID: 20419 RVA: 0x0016ACC8 File Offset: 0x00168EC8
	public void ChangeGlideStepText()
	{
		this.TutorialScreenBig.Textures.Clear();
		this.TutorialScreenBig.gameObject.SetActive(false);
		this.TutorialText.SetKey("Tutorial10", false);
	}

	// Token: 0x06004FC4 RID: 20420 RVA: 0x0016AD08 File Offset: 0x00168F08
	public void ChangeClimbStepText()
	{
		this.TutorialScreenBig.Textures.Clear();
		this.TutorialScreenBig.gameObject.SetActive(false);
		this.TutorialText.SetKey("tid_tutorial_step_climb", false);
	}

	// Token: 0x06004FC5 RID: 20421 RVA: 0x0016AD48 File Offset: 0x00168F48
	public void ShowTutorialComplete()
	{
		this.TutorialText.SetKey("Tutorial6", false);
		this.TutorialText.gameObject.SetActive(true);
	}

	// Token: 0x06004FC6 RID: 20422 RVA: 0x0016AD78 File Offset: 0x00168F78
	public void HideTutorial()
	{
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.UseEmergentNotifications = true;
		}
		this.TutorialMain.gameObject.SetActive(false);
	}

	// Token: 0x06004FC7 RID: 20423 RVA: 0x0016ADB4 File Offset: 0x00168FB4
	public void ChangeStep4Text()
	{
		base.StartCoroutine(this.ShowStep4TextPart2());
	}

	// Token: 0x06004FC8 RID: 20424 RVA: 0x0016ADC4 File Offset: 0x00168FC4
	private IEnumerator ShowStep4TextPart2()
	{
		yield return new WaitForSeconds(0.2f);
		this.TutorialText.SetKey("Tutorial5", false);
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondStepFirstLevel);
		yield break;
	}

	// Token: 0x06004FC9 RID: 20425 RVA: 0x0016ADE0 File Offset: 0x00168FE0
	public void ChangeDoubleStepText()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventDoubleJumpSecondLevelStep3);
		this.TutorialText.SetKey("tid_tutorial_double_jump_step_2", false);
	}

	// Token: 0x04003F77 RID: 16247
	public UIWidget TutorialMain;

	// Token: 0x04003F78 RID: 16248
	public UIWidget TutorialStep;

	// Token: 0x04003F79 RID: 16249
	public UILabel TutorialStepReward;

	// Token: 0x04003F7A RID: 16250
	public UILabel TutorialText;

	// Token: 0x04003F7B RID: 16251
	public ChangeTextureTutorial TutorialScreen;

	// Token: 0x04003F7C RID: 16252
	public ChangeTextureTutorial TutorialScreenBig;

	// Token: 0x04003F7D RID: 16253
	public List<TextureTutorialData> texturesTutorialData = new List<TextureTutorialData>();

	// Token: 0x02000E8E RID: 3726
	// (Invoke) Token: 0x06006FF6 RID: 28662
	public delegate bool DissapearScreen();
}
