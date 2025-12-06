using System;

// Token: 0x02000D84 RID: 3460
public class TutorialStepOpenDragon : TutorialStep
{
	// Token: 0x06006835 RID: 26677 RVA: 0x001E8440 File Offset: 0x001E6640
	public TutorialStepOpenDragon(TutorialStepData step) : base(step)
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

	// Token: 0x06006836 RID: 26678 RVA: 0x001E84AC File Offset: 0x001E66AC
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name, null);
		text = text.Replace("{0}", word);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, text, this._stepData.NameElementToPoint + UserState.Instance.CurrentDragonID.ToString(), this._stepData.AppearMentor, 1f, true, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
	}

	// Token: 0x06006837 RID: 26679 RVA: 0x001E8578 File Offset: 0x001E6778
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006838 RID: 26680 RVA: 0x001E857C File Offset: 0x001E677C
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006839 RID: 26681 RVA: 0x001E8584 File Offset: 0x001E6784
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.DRAGON_BUY && this._levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x0600683A RID: 26682 RVA: 0x001E85C8 File Offset: 0x001E67C8
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		this._tutorialScreen.ChangesInContainer(this._stepData, true);
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
