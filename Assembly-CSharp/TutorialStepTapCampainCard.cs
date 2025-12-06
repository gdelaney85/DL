using System;

// Token: 0x02000D8E RID: 3470
public class TutorialStepTapCampainCard : TutorialStep
{
	// Token: 0x06006862 RID: 26722 RVA: 0x001E8FE8 File Offset: 0x001E71E8
	public TutorialStepTapCampainCard(TutorialStepData step) : base(step)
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

	// Token: 0x06006863 RID: 26723 RVA: 0x001E9054 File Offset: 0x001E7254
	public override void OnBegin()
	{
		if (!UserState.Instance.ExistTutorial(this._stepData.RootTutorial))
		{
			TutorialManager.Instance.FinishTutorial();
			return;
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
		this._tutorialScreen.HideMentor();
		this._tutorialScreen.ForcePositionTextInWidget();
	}

	// Token: 0x06006864 RID: 26724 RVA: 0x001E910C File Offset: 0x001E730C
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FIRST_SESSION && UserState.Instance.FirstSession && this._levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x06006865 RID: 26725 RVA: 0x001E9160 File Offset: 0x001E7360
	public override bool CanSkipTutorial()
	{
		return this.CheckSkipTutorialFirstSession();
	}

	// Token: 0x06006866 RID: 26726 RVA: 0x001E9168 File Offset: 0x001E7368
	private bool CheckSkipTutorialFirstSession()
	{
		return this._stepData.TypeTutorial == TutorialManager.Tutorials.FIRST_SESSION && this._stepData.RootTutorial == this._stepData.TutorialId && GameData.Instance.GetGlobalByKey("first_level_tutorial", "0").Value.ToInt(0) < UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x06006867 RID: 26727 RVA: 0x001E91EC File Offset: 0x001E73EC
	public override void OnThrowEvent()
	{
		if (!UserState.Instance.ExistTutorial(this._stepData.RootTutorial))
		{
			return;
		}
		this.OnEnd();
	}

	// Token: 0x06006868 RID: 26728 RVA: 0x001E9210 File Offset: 0x001E7410
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		this._tutorialScreen.ChangesInContainer(this._stepData, true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
