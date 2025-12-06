using System;
using UnityEngine;

// Token: 0x02000D93 RID: 3475
public class TutorialStepTapDragonInGame : TutorialStep
{
	// Token: 0x0600687E RID: 26750 RVA: 0x001E9910 File Offset: 0x001E7B10
	public TutorialStepTapDragonInGame(TutorialStepData step) : base(step)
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

	// Token: 0x0600687F RID: 26751 RVA: 0x001E997C File Offset: 0x001E7B7C
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string nameElementToPoint = this._stepData.NameElementToPoint;
		this._tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		int id = (this._stepData.TypeTutorial != TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE) ? UserState.Instance.CurrentDragonID : 1;
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(id).Name, null);
		text = text.Replace("{0}", word);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, text, nameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
	}

	// Token: 0x06006880 RID: 26752 RVA: 0x001E9A7C File Offset: 0x001E7C7C
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006881 RID: 26753 RVA: 0x001E9A84 File Offset: 0x001E7C84
	public override void OnLevelCompleteEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006882 RID: 26754 RVA: 0x001E9A8C File Offset: 0x001E7C8C
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		this._tutorialScreen.ChangesInContainer(this._stepData, true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
