using System;

// Token: 0x02000D9F RID: 3487
public class TutorialStepTapToPotion : TutorialStep
{
	// Token: 0x060068D1 RID: 26833 RVA: 0x001EB004 File Offset: 0x001E9204
	public TutorialStepTapToPotion(TutorialStepData step) : base(step)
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

	// Token: 0x060068D2 RID: 26834 RVA: 0x001EB070 File Offset: 0x001E9270
	public override void OnBegin()
	{
	}

	// Token: 0x060068D3 RID: 26835 RVA: 0x001EB074 File Offset: 0x001E9274
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x060068D4 RID: 26836 RVA: 0x001EB078 File Offset: 0x001E9278
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068D5 RID: 26837 RVA: 0x001EB080 File Offset: 0x001E9280
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
