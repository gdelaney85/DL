using System;

// Token: 0x02000D98 RID: 3480
public class TutorialStepTapReward : TutorialStep
{
	// Token: 0x0600689A RID: 26778 RVA: 0x001EA0E0 File Offset: 0x001E82E0
	public TutorialStepTapReward(TutorialStepData step) : base(step)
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

	// Token: 0x0600689B RID: 26779 RVA: 0x001EA14C File Offset: 0x001E834C
	public override void OnBegin()
	{
	}

	// Token: 0x0600689C RID: 26780 RVA: 0x001EA150 File Offset: 0x001E8350
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x0600689D RID: 26781 RVA: 0x001EA154 File Offset: 0x001E8354
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x0600689E RID: 26782 RVA: 0x001EA15C File Offset: 0x001E835C
	public override void OnEnd()
	{
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
