using System;

// Token: 0x02000DA2 RID: 3490
public class TutorialStepTapUpgradeDragon : TutorialStep
{
	// Token: 0x060068E1 RID: 26849 RVA: 0x001EB42C File Offset: 0x001E962C
	public TutorialStepTapUpgradeDragon(TutorialStepData step) : base(step)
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

	// Token: 0x060068E2 RID: 26850 RVA: 0x001EB498 File Offset: 0x001E9698
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		word.Replace("%", GameData.Instance.GetLevelById(1).Name);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint + UserState.Instance.CurrentDragonID, true, 1f, true, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
	}

	// Token: 0x060068E3 RID: 26851 RVA: 0x001EB53C File Offset: 0x001E973C
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE && this._levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x060068E4 RID: 26852 RVA: 0x001EB580 File Offset: 0x001E9780
	public override bool CanSkipTutorial()
	{
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			DragonData dragonById = GameData.Instance.GetDragonById(i);
			if (UserState.Instance.IsDragonOwned(dragonById.Id) && UserState.Instance.GetDragonLevel(dragonById.Id) > 1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060068E5 RID: 26853 RVA: 0x001EB5E4 File Offset: 0x001E97E4
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068E6 RID: 26854 RVA: 0x001EB5EC File Offset: 0x001E97EC
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
