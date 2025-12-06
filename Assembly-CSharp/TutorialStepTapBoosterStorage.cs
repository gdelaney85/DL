using System;
using UnityEngine;

// Token: 0x02000D89 RID: 3465
public class TutorialStepTapBoosterStorage : TutorialStep
{
	// Token: 0x0600684B RID: 26699 RVA: 0x001E8A24 File Offset: 0x001E6C24
	public TutorialStepTapBoosterStorage(TutorialStepData step) : base(step)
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

	// Token: 0x0600684C RID: 26700 RVA: 0x001E8A90 File Offset: 0x001E6C90
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		GUIMain.Instance.PauseGameWithPopup(true, true, POPUP_TYPE.BASE);
		if (!this.CheckHasBooster())
		{
			this.GiveItem();
		}
	}

	// Token: 0x0600684D RID: 26701 RVA: 0x001E8B48 File Offset: 0x001E6D48
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x0600684E RID: 26702 RVA: 0x001E8B50 File Offset: 0x001E6D50
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.BOOSTER_STORAGE && this._levelToTriggered == UserState.Instance.CurrentLevel && this._levelToTriggered == UserState.Instance.EpisodeMaxLevelReached;
	}

	// Token: 0x0600684F RID: 26703 RVA: 0x001E8B90 File Offset: 0x001E6D90
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x06006850 RID: 26704 RVA: 0x001E8BD8 File Offset: 0x001E6DD8
	private bool CheckHasBooster()
	{
		return UserState.Instance.GetItemUserStateById(0) != null && UserState.Instance.GetItemUserStateById(0).Count > 0;
	}

	// Token: 0x06006851 RID: 26705 RVA: 0x001E8C0C File Offset: 0x001E6E0C
	private void GiveItem()
	{
		UserState.Instance.AssignStorageItem(0, false, false, "Tutorial", string.Empty);
	}
}
