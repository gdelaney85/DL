using System;
using UnityEngine;

// Token: 0x02000A8B RID: 2699
public class GUITutorialFire : MonoBehaviour
{
	// Token: 0x06004FCB RID: 20427 RVA: 0x0016AE18 File Offset: 0x00169018
	private void Start()
	{
		this.ShowTutorialStep(1);
	}

	// Token: 0x06004FCC RID: 20428 RVA: 0x0016AE24 File Offset: 0x00169024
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
			UnityEngine.Object.FindObjectOfType<JoystickController>().FireButton.GetComponent<HighlightButton>().HighLight();
			this.TutorialStep1.gameObject.SetActive(true);
			this.StepTitle.gameObject.SetActive(true);
			this.StepTitle.SetKey("Shoot", false);
		}
	}

	// Token: 0x06004FCD RID: 20429 RVA: 0x0016AEC8 File Offset: 0x001690C8
	public void ShowTutorialComplete()
	{
		this.HideAllSteps();
		this.StepTitle.Clear();
		this.TutorialComplete.gameObject.SetActive(true);
	}

	// Token: 0x06004FCE RID: 20430 RVA: 0x0016AEF8 File Offset: 0x001690F8
	public void ShowRewardForStep(int step)
	{
		this.HideAllSteps();
		if (step == 1)
		{
			this.TutorialStep1Reward.gameObject.SetActive(true);
		}
	}

	// Token: 0x06004FCF RID: 20431 RVA: 0x0016AF34 File Offset: 0x00169134
	public void HideAllSteps()
	{
		this.TutorialStep1.gameObject.SetActive(false);
		this.TutorialStep1Reward.gameObject.SetActive(false);
	}

	// Token: 0x06004FD0 RID: 20432 RVA: 0x0016AF64 File Offset: 0x00169164
	public void HideTutorial()
	{
		this.TutorialMain.gameObject.SetActive(false);
	}

	// Token: 0x04003F7F RID: 16255
	public UILabel StepTitle;

	// Token: 0x04003F80 RID: 16256
	public UIWidget TutorialMain;

	// Token: 0x04003F81 RID: 16257
	public UIWidget TutorialStep1;

	// Token: 0x04003F82 RID: 16258
	public UIWidget TutorialStep1Reward;

	// Token: 0x04003F83 RID: 16259
	public UIWidget TutorialComplete;
}
