using System;

// Token: 0x02000D76 RID: 3446
public class TutorialStepAttackBooster : TutorialStep
{
	// Token: 0x060067E9 RID: 26601 RVA: 0x001E7624 File Offset: 0x001E5824
	public TutorialStepAttackBooster(TutorialStepData step) : base(step)
	{
		this._typeButton = TutorialStep.TypeButton.ATTACK;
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

	// Token: 0x060067EA RID: 26602 RVA: 0x001E7694 File Offset: 0x001E5894
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string text = this._stepData.NameElementToPoint;
		text += ((!ScreenResolution.Instance.IsMobile) ? "IPAD" : "IPHONE");
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, text, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x060067EB RID: 26603 RVA: 0x001E7724 File Offset: 0x001E5924
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060067EC RID: 26604 RVA: 0x001E772C File Offset: 0x001E592C
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.BOOSTER_ATTACK && this._levelToTriggered >= UserState.Instance.EpisodeMaxLevelReached;
	}

	// Token: 0x060067ED RID: 26605 RVA: 0x001E7750 File Offset: 0x001E5950
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
