using System;
using UnityEngine;

// Token: 0x02000A93 RID: 2707
public class GuiTutorialDoubleJump : MonoBehaviour
{
	// Token: 0x06004FFE RID: 20478 RVA: 0x0016C890 File Offset: 0x0016AA90
	private void Start()
	{
		this.ShowTutorialStep(1);
	}

	// Token: 0x06004FFF RID: 20479 RVA: 0x0016C89C File Offset: 0x0016AA9C
	public void DisappearScreen()
	{
		this.ScreenTutorial.gameObject.SetActive(false);
	}

	// Token: 0x06005000 RID: 20480 RVA: 0x0016C8B0 File Offset: 0x0016AAB0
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
		}
	}

	// Token: 0x06005001 RID: 20481 RVA: 0x0016C930 File Offset: 0x0016AB30
	public void ShowTutorialComplete()
	{
		this.HideAllSteps();
		this.StepTitle.Clear();
		this.TutorialComplete.gameObject.SetActive(true);
	}

	// Token: 0x06005002 RID: 20482 RVA: 0x0016C960 File Offset: 0x0016AB60
	public void ShowRewardForStep(int step)
	{
		this.HideAllSteps();
		if (step == 1)
		{
			this.TutorialStep1Reward.gameObject.SetActive(true);
		}
	}

	// Token: 0x06005003 RID: 20483 RVA: 0x0016C99C File Offset: 0x0016AB9C
	public void HideAllSteps()
	{
		this.TutorialStep1.gameObject.SetActive(false);
		this.TutorialStep1Reward.gameObject.SetActive(false);
	}

	// Token: 0x06005004 RID: 20484 RVA: 0x0016C9CC File Offset: 0x0016ABCC
	public void HideTutorial()
	{
		this.TutorialMain.gameObject.SetActive(false);
	}

	// Token: 0x06005005 RID: 20485 RVA: 0x0016C9E0 File Offset: 0x0016ABE0
	public void ChangeDoubleStepText()
	{
		GameObject.Find("TutorialStep1Label").GetComponent<UILabel>().SetKey("tid_tutorial_double_jump_step_2", false);
	}

	// Token: 0x04003FC0 RID: 16320
	public UILabel StepTitle;

	// Token: 0x04003FC1 RID: 16321
	public UIWidget TutorialMain;

	// Token: 0x04003FC2 RID: 16322
	public UIWidget TutorialStep1;

	// Token: 0x04003FC3 RID: 16323
	public UIWidget TutorialStep1Reward;

	// Token: 0x04003FC4 RID: 16324
	public UIWidget TutorialComplete;

	// Token: 0x04003FC5 RID: 16325
	public UITexture ScreenTutorial;
}
