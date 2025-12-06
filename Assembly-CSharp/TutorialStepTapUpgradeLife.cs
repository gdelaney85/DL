using System;

// Token: 0x02000DA3 RID: 3491
public class TutorialStepTapUpgradeLife : TutorialStep
{
	// Token: 0x060068E7 RID: 26855 RVA: 0x001EB634 File Offset: 0x001E9834
	public TutorialStepTapUpgradeLife(TutorialStepData step) : base(step)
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

	// Token: 0x060068E8 RID: 26856 RVA: 0x001EB6A0 File Offset: 0x001E98A0
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		UserState.Instance.AddCoins(1, false, false, "Tutorial", "Dragon_Upgrade");
	}

	// Token: 0x060068E9 RID: 26857 RVA: 0x001EB720 File Offset: 0x001E9920
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068EA RID: 26858 RVA: 0x001EB728 File Offset: 0x001E9928
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
