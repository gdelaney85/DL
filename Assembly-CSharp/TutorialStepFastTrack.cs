using System;

// Token: 0x02000D81 RID: 3457
public class TutorialStepFastTrack : TutorialStep
{
	// Token: 0x06006821 RID: 26657 RVA: 0x001E7F88 File Offset: 0x001E6188
	public TutorialStepFastTrack(TutorialStepData step) : base(step)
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

	// Token: 0x06006822 RID: 26658 RVA: 0x001E7FF4 File Offset: 0x001E61F4
	public override void OnBegin()
	{
		ServiceLocator.Instance.AllowSync(false);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		UserState.Instance.AddLives(1, false);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
		this._tutorialScreen.HideMentor();
		this._tutorialScreen.ForcePositionTextInWidget();
	}

	// Token: 0x06006823 RID: 26659 RVA: 0x001E809C File Offset: 0x001E629C
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FAST_TRACK;
	}

	// Token: 0x06006824 RID: 26660 RVA: 0x001E80A4 File Offset: 0x001E62A4
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006825 RID: 26661 RVA: 0x001E80AC File Offset: 0x001E62AC
	public override void OnEnd()
	{
		TutorialManager.Instance.HideMentor();
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
