using System;

// Token: 0x02000D96 RID: 3478
public class TutorialStepTapPlay : TutorialStep
{
	// Token: 0x0600688F RID: 26767 RVA: 0x001E9E18 File Offset: 0x001E8018
	public TutorialStepTapPlay(TutorialStepData step) : base(step)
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

	// Token: 0x06006890 RID: 26768 RVA: 0x001E9E84 File Offset: 0x001E8084
	public override void OnBegin()
	{
		ServiceLocator.Instance.AllowSync(false);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x06006891 RID: 26769 RVA: 0x001E9EF8 File Offset: 0x001E80F8
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.PLAY_NODE_MAP && this._levelToTriggered == UserState.Instance.EpisodeMaxLevelReached;
	}

	// Token: 0x06006892 RID: 26770 RVA: 0x001E9F18 File Offset: 0x001E8118
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006893 RID: 26771 RVA: 0x001E9F1C File Offset: 0x001E811C
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006894 RID: 26772 RVA: 0x001E9F24 File Offset: 0x001E8124
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
