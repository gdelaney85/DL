using System;
using UnityEngine;

// Token: 0x02000A8C RID: 2700
public class GUITutorialFlyDeprecaded : MonoBehaviour
{
	// Token: 0x06004FD2 RID: 20434 RVA: 0x0016AF80 File Offset: 0x00169180
	private void Start()
	{
		this.ShowTutorialStep(1);
	}

	// Token: 0x06004FD3 RID: 20435 RVA: 0x0016AF8C File Offset: 0x0016918C
	public void DisappearScreen()
	{
		this.ScreenTutorial.gameObject.SetActive(false);
	}

	// Token: 0x06004FD4 RID: 20436 RVA: 0x0016AFA0 File Offset: 0x001691A0
	public void ShowTutorialStep(int step)
	{
		if (!this.TutorialMain.gameObject.activeSelf)
		{
			this.TutorialMain.gameObject.SetActive(true);
		}
		this.HideAllSteps();
		if (step != 1)
		{
			this.StepTitle.Clear();
		}
		else
		{
			this.TutorialStep1.gameObject.SetActive(true);
			this.StepTitle.gameObject.SetActive(true);
			this.StepTitle.SetKey("Plain", false);
			UnityEngine.Object.FindObjectOfType<JoystickController>().JumpButton.GetComponent<HighlightButton>().HighLight();
		}
	}

	// Token: 0x06004FD5 RID: 20437 RVA: 0x0016B044 File Offset: 0x00169244
	public void ShowTutorialComplete()
	{
		this.HideAllSteps();
		this.StepTitle.Clear();
		this.TutorialComplete.gameObject.SetActive(true);
	}

	// Token: 0x06004FD6 RID: 20438 RVA: 0x0016B074 File Offset: 0x00169274
	public void ShowRewardForStep(int step)
	{
		this.HideAllSteps();
		if (step == 1)
		{
			this.TutorialStep1Reward.gameObject.SetActive(true);
		}
	}

	// Token: 0x06004FD7 RID: 20439 RVA: 0x0016B0B0 File Offset: 0x001692B0
	public void HideAllSteps()
	{
		this.TutorialStep1.gameObject.SetActive(false);
		this.TutorialStep1Reward.gameObject.SetActive(false);
	}

	// Token: 0x06004FD8 RID: 20440 RVA: 0x0016B0E0 File Offset: 0x001692E0
	public void HideTutorial()
	{
		this.TutorialMain.gameObject.SetActive(false);
	}

	// Token: 0x06004FD9 RID: 20441 RVA: 0x0016B0F4 File Offset: 0x001692F4
	public void ChangeGlideStepText()
	{
		UnityEngine.Object.FindObjectOfType<JoystickController>().FlyButton.GetComponent<HighlightButton>().HightLightGlide();
		this.FirstTextBackground.gameObject.SetActive(false);
		this.SecondTextBackground.gameObject.SetActive(true);
		GameObject.Find("TutorialStep1Label").GetComponent<UILabel>().SetKey("Tutorial10", false);
	}

	// Token: 0x04003F84 RID: 16260
	public UILabel StepTitle;

	// Token: 0x04003F85 RID: 16261
	public UIWidget TutorialMain;

	// Token: 0x04003F86 RID: 16262
	public UIWidget TutorialStep1;

	// Token: 0x04003F87 RID: 16263
	public UIWidget TutorialStep1Reward;

	// Token: 0x04003F88 RID: 16264
	public UIWidget TutorialComplete;

	// Token: 0x04003F89 RID: 16265
	public UITexture ScreenTutorial;

	// Token: 0x04003F8A RID: 16266
	public UITexture FirstTextBackground;

	// Token: 0x04003F8B RID: 16267
	public UITexture SecondTextBackground;
}
