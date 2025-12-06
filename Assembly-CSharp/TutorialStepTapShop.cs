using System;

// Token: 0x02000D99 RID: 3481
public class TutorialStepTapShop : TutorialStep
{
	// Token: 0x0600689F RID: 26783 RVA: 0x001EA18C File Offset: 0x001E838C
	public TutorialStepTapShop(TutorialStepData step) : base(step)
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

	// Token: 0x060068A1 RID: 26785 RVA: 0x001EA204 File Offset: 0x001E8404
	public override void OnBegin()
	{
		ServiceLocator.Instance.AllowSync(false);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x060068A2 RID: 26786 RVA: 0x001EA278 File Offset: 0x001E8478
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x060068A3 RID: 26787 RVA: 0x001EA27C File Offset: 0x001E847C
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068A4 RID: 26788 RVA: 0x001EA284 File Offset: 0x001E8484
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		int nextStepId = this._stepData.NextStepId;
		if (GameData.Instance.GetGlobalByKey("tutorial_fast_track_direct_lobby", "0").AsBool)
		{
			nextStepId = TutorialStepTapShop.kIdEndTutorial;
		}
		TutorialManager.Instance.InitTutorial(nextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x040059A2 RID: 22946
	private static readonly int kIdEndTutorial = 62;
}
