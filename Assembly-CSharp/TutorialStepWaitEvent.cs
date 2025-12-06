using System;

// Token: 0x02000DA7 RID: 3495
public class TutorialStepWaitEvent : TutorialStep
{
	// Token: 0x060068F6 RID: 26870 RVA: 0x001EBA7C File Offset: 0x001E9C7C
	public TutorialStepWaitEvent(TutorialStepData step) : base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			this._levelToTriggered = array[0].ToInt(0);
			this._typeTutorial = (TutorialManager.TypeTutorial)((int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]));
		}
	}

	// Token: 0x060068F7 RID: 26871 RVA: 0x001EBAE8 File Offset: 0x001E9CE8
	public override void OnBegin()
	{
		UIController.Instance.HideTopBlockScreen();
	}

	// Token: 0x060068F8 RID: 26872 RVA: 0x001EBAF4 File Offset: 0x001E9CF4
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x060068F9 RID: 26873 RVA: 0x001EBAF8 File Offset: 0x001E9CF8
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068FA RID: 26874 RVA: 0x001EBB00 File Offset: 0x001E9D00
	public override void OnEnd()
	{
		UIController.Instance.ShowTopBlockScreen();
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
