using System;

// Token: 0x02000DA0 RID: 3488
public class TutorialStepTapToSmallPotion : TutorialStep
{
	// Token: 0x060068D6 RID: 26838 RVA: 0x001EB0C8 File Offset: 0x001E92C8
	public TutorialStepTapToSmallPotion(TutorialStepData step) : base(step)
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

	// Token: 0x060068D7 RID: 26839 RVA: 0x001EB134 File Offset: 0x001E9334
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
	}

	// Token: 0x060068D8 RID: 26840 RVA: 0x001EB1B0 File Offset: 0x001E93B0
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x060068D9 RID: 26841 RVA: 0x001EB1B4 File Offset: 0x001E93B4
	public override void OnThrowEvent()
	{
		this._currentTaps++;
		this._tutorialScreen.FlipArrow();
		if (TutorialManager.Instance.TapsArrow == this._currentTaps)
		{
			TutorialManager.Instance.TapsArrow = 0;
			this.OnEnd();
		}
	}

	// Token: 0x060068DA RID: 26842 RVA: 0x001EB200 File Offset: 0x001E9400
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		this._tutorialScreen.ChangesInContainer(this._stepData, true);
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x040059A6 RID: 22950
	private int _currentTaps;
}
