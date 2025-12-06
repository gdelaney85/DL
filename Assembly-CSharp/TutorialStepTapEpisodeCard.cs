using System;
using UnityEngine;

// Token: 0x02000D94 RID: 3476
public class TutorialStepTapEpisodeCard : TutorialStep
{
	// Token: 0x06006883 RID: 26755 RVA: 0x001E9AE4 File Offset: 0x001E7CE4
	public TutorialStepTapEpisodeCard(TutorialStepData step) : base(step)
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

	// Token: 0x06006884 RID: 26756 RVA: 0x001E9B50 File Offset: 0x001E7D50
	public override void OnBegin()
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
		this._canPressButton = true;
		if (this._stepData.TypeTutorial == TutorialManager.Tutorials.FIRST_SESSION)
		{
			this._tutorialScreen.HideMentor();
			this._tutorialScreen.ForcePositionTextInWidget();
			this._tutorialScreen.ChangeDepthArrow(400);
		}
	}

	// Token: 0x06006885 RID: 26757 RVA: 0x001E9C0C File Offset: 0x001E7E0C
	public override bool CanPressButton()
	{
		return this._canPressButton;
	}

	// Token: 0x06006886 RID: 26758 RVA: 0x001E9C14 File Offset: 0x001E7E14
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	// Token: 0x06006887 RID: 26759 RVA: 0x001E9C18 File Offset: 0x001E7E18
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006888 RID: 26760 RVA: 0x001E9C1C File Offset: 0x001E7E1C
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006889 RID: 26761 RVA: 0x001E9C24 File Offset: 0x001E7E24
	public override void OnEnd()
	{
		if (this._stepData.TypeTutorial != TutorialManager.Tutorials.FIRST_SESSION)
		{
			this._tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen(true);
			this._tutorialScreen.ChangesInContainer(this._stepData, true);
		}
		else
		{
			GameData.Instance.GameMode = GAMEMODE.EPISODE;
			GameData.Instance.SelectLevelContainerForCurrentGameMode(GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
			Handheld.PlayFullScreenMovie("DLTutorial_android.mp4", Color.black, FullScreenMovieControlMode.CancelOnInput);
			TutorialManager.Instance.HideMentor();
		}
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x040059A1 RID: 22945
	private bool _canPressButton;
}
