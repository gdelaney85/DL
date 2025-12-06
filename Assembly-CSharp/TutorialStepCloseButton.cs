using System;

// Token: 0x02000D79 RID: 3449
public class TutorialStepCloseButton : TutorialStep
{
	// Token: 0x060067F7 RID: 26615 RVA: 0x001E7AF8 File Offset: 0x001E5CF8
	public TutorialStepCloseButton(TutorialStepData step) : base(step)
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

	// Token: 0x060067F8 RID: 26616 RVA: 0x001E7B64 File Offset: 0x001E5D64
	public override void OnBegin()
	{
		ServiceLocator.Instance.AllowSync(false);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x060067F9 RID: 26617 RVA: 0x001E7BD8 File Offset: 0x001E5DD8
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060067FA RID: 26618 RVA: 0x001E7BE0 File Offset: 0x001E5DE0
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
