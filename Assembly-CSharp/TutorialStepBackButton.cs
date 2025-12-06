using System;

// Token: 0x02000D77 RID: 3447
public class TutorialStepBackButton : TutorialStep
{
	// Token: 0x060067EE RID: 26606 RVA: 0x001E7798 File Offset: 0x001E5998
	public TutorialStepBackButton(TutorialStepData step) : base(step)
	{
		this._typeButton = TutorialStep.TypeButton.BACK;
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			this._levelToTriggered = array[0].ToInt(0);
			this._typeTutorial = (TutorialManager.TypeTutorial)((int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]));
			if (array.Length > 2)
			{
				this._kSkipStepsTutorial = array[2].ToInt(0);
			}
		}
	}

	// Token: 0x060067EF RID: 26607 RVA: 0x001E7828 File Offset: 0x001E5A28
	public override void OnBegin()
	{
		if (this._stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_EPISODE && UserState.Instance.EpisodeMaxLevelReached == this._levelToTriggered)
		{
			TutorialManager.Instance.InitTutorial(this._kSkipStepsTutorial, this._callbackEndTutorialEvent);
			return;
		}
		ServiceLocator.Instance.AllowSync(false);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(1).Name, null);
		text = text.Replace("{0}", word);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, text, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x060067F0 RID: 26608 RVA: 0x001E7908 File Offset: 0x001E5B08
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060067F1 RID: 26609 RVA: 0x001E7910 File Offset: 0x001E5B10
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x04005969 RID: 22889
	private int _kSkipStepsTutorial = -1;
}
