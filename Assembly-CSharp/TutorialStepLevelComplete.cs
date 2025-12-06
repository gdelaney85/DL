using System;

// Token: 0x02000D83 RID: 3459
public class TutorialStepLevelComplete : TutorialStep
{
	// Token: 0x0600682D RID: 26669 RVA: 0x001E8338 File Offset: 0x001E6538
	public TutorialStepLevelComplete(TutorialStepData step) : base(step)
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

	// Token: 0x0600682E RID: 26670 RVA: 0x001E83A4 File Offset: 0x001E65A4
	public override void OnBegin()
	{
	}

	// Token: 0x0600682F RID: 26671 RVA: 0x001E83A8 File Offset: 0x001E65A8
	public override void OnLevelWasLoaded()
	{
		TutorialManager.Instance.ThrowCallbackWithDelay(this._callbackEndTutorialEvent, 10f);
	}

	// Token: 0x06006830 RID: 26672 RVA: 0x001E83C0 File Offset: 0x001E65C0
	public override bool CanThrowCallback()
	{
		return true;
	}

	// Token: 0x06006831 RID: 26673 RVA: 0x001E83C4 File Offset: 0x001E65C4
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	// Token: 0x06006832 RID: 26674 RVA: 0x001E83C8 File Offset: 0x001E65C8
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006833 RID: 26675 RVA: 0x001E83CC File Offset: 0x001E65CC
	public override void OnLevelCompleteEvent()
	{
		if (this._levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value))
		{
			this.OnEnd();
		}
	}

	// Token: 0x06006834 RID: 26676 RVA: 0x001E8410 File Offset: 0x001E6610
	public override void OnEnd()
	{
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
