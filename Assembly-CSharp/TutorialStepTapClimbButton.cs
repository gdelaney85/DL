using System;

// Token: 0x02000D90 RID: 3472
public class TutorialStepTapClimbButton : TutorialStep
{
	// Token: 0x06006870 RID: 26736 RVA: 0x001E9588 File Offset: 0x001E7788
	public TutorialStepTapClimbButton(TutorialStepData step) : base(step)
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

	// Token: 0x06006871 RID: 26737 RVA: 0x001E95F4 File Offset: 0x001E77F4
	public override void OnBegin()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().EnableIgnoreInput(false);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		string text = this._stepData.NameElementToPoint;
		text += ((!ScreenResolution.Instance.IsMobile) ? "IPAD" : "IPHONE");
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, text, false, 1f, true, null);
	}

	// Token: 0x06006872 RID: 26738 RVA: 0x001E9694 File Offset: 0x001E7894
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006873 RID: 26739 RVA: 0x001E9698 File Offset: 0x001E7898
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006874 RID: 26740 RVA: 0x001E96A0 File Offset: 0x001E78A0
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
