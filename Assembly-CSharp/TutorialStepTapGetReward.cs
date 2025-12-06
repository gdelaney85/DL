using System;
using UnityEngine;

// Token: 0x02000D95 RID: 3477
public class TutorialStepTapGetReward : TutorialStep
{
	// Token: 0x0600688A RID: 26762 RVA: 0x001E9CDC File Offset: 0x001E7EDC
	public TutorialStepTapGetReward(TutorialStepData step) : base(step)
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

	// Token: 0x0600688B RID: 26763 RVA: 0x001E9D48 File Offset: 0x001E7F48
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		GameObject objectToPoint = GameObject.Find(this._stepData.NameElementToPoint);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, objectToPoint);
	}

	// Token: 0x0600688C RID: 26764 RVA: 0x001E9DC4 File Offset: 0x001E7FC4
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x0600688D RID: 26765 RVA: 0x001E9DC8 File Offset: 0x001E7FC8
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x0600688E RID: 26766 RVA: 0x001E9DD0 File Offset: 0x001E7FD0
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
