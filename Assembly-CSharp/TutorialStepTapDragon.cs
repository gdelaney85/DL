using System;

// Token: 0x02000D92 RID: 3474
public class TutorialStepTapDragon : TutorialStep
{
	// Token: 0x06006879 RID: 26745 RVA: 0x001E97A4 File Offset: 0x001E79A4
	public TutorialStepTapDragon(TutorialStepData step) : base(step)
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

	// Token: 0x0600687A RID: 26746 RVA: 0x001E9810 File Offset: 0x001E7A10
	public override void OnBegin()
	{
		ServiceLocator.Instance.AllowSync(false);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x0600687B RID: 26747 RVA: 0x001E9884 File Offset: 0x001E7A84
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return this._levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x0600687C RID: 26748 RVA: 0x001E98C0 File Offset: 0x001E7AC0
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x0600687D RID: 26749 RVA: 0x001E98C8 File Offset: 0x001E7AC8
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
