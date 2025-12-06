using System;
using UnityEngine;

// Token: 0x02000D8F RID: 3471
public class TutorialStepTapChangeDragon : TutorialStep
{
	// Token: 0x06006869 RID: 26729 RVA: 0x001E9268 File Offset: 0x001E7468
	public TutorialStepTapChangeDragon(TutorialStepData step) : base(step)
	{
		string parameters = step.Parameters;
		ServiceLocator.Instance.AllowSync(false);
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			this._levelToTriggered = array[0].ToInt(0);
			this._typeTutorial = (TutorialManager.TypeTutorial)((int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]));
			if (array.Length > 2)
			{
				this._alternativeTutorialBuyDragonStep = array[2].ToInt(0);
			}
			if (array.Length > 3)
			{
				this._skipTutorialDragon = array[3].ToInt(0);
				this._skiTutorial = true;
			}
		}
	}

	// Token: 0x0600686A RID: 26730 RVA: 0x001E9324 File Offset: 0x001E7524
	public override void OnBegin()
	{
		if (TutorialManager.Instance.skipTutorialChangeDragon && (this._stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || this._stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND))
		{
			if (this._callbackEndTutorialEvent != null)
			{
				this._callbackEndTutorialEvent();
				this._callbackEndTutorialEvent = null;
			}
			TutorialManager.Instance.skipTutorialChangeDragon = false;
			TutorialManager.Instance.CreateScreenBlocked();
			return;
		}
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x0600686B RID: 26731 RVA: 0x001E9424 File Offset: 0x001E7624
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x0600686C RID: 26732 RVA: 0x001E9428 File Offset: 0x001E7628
	private void OnFinishStep()
	{
		if (this._tutorialScreen == null)
		{
			return;
		}
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(false);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		this._tutorialScreen = null;
	}

	// Token: 0x0600686D RID: 26733 RVA: 0x001E9480 File Offset: 0x001E7680
	public override void OnThrowEvent()
	{
		int num = 0;
		num = ((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num)) ? UserState.Instance.CurrentDragonID : num);
		if ((this._stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || this._stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND) && this._alternativeTutorialBuyDragonStep == UserState.Instance.EpisodeMaxLevelReached && num == 1)
		{
			this.OnFinishStep();
		}
		else
		{
			this._skiTutorial = false;
			this.OnEnd();
		}
	}

	// Token: 0x0600686E RID: 26734 RVA: 0x001E9510 File Offset: 0x001E7710
	public override void OnLevelCompleteEvent()
	{
		this.OnEnd();
	}

	// Token: 0x0600686F RID: 26735 RVA: 0x001E9518 File Offset: 0x001E7718
	public override void OnEnd()
	{
		if (this._tutorialScreen != null)
		{
			this._tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen(true);
		}
		base.finish();
		int stepID = (!this._skiTutorial) ? this._stepData.NextStepId : this._skipTutorialDragon;
		TutorialManager.Instance.InitTutorial(stepID, this._callbackEndTutorialEvent);
	}

	// Token: 0x0400599E RID: 22942
	private int _alternativeTutorialBuyDragonStep = -1;

	// Token: 0x0400599F RID: 22943
	private int _skipTutorialDragon = -1;

	// Token: 0x040059A0 RID: 22944
	private bool _skiTutorial;
}
