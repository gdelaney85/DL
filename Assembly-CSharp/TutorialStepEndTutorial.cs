using System;

// Token: 0x02000D80 RID: 3456
public class TutorialStepEndTutorial : TutorialStep
{
	// Token: 0x0600681F RID: 26655 RVA: 0x001E7ED0 File Offset: 0x001E60D0
	public TutorialStepEndTutorial(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x06006820 RID: 26656 RVA: 0x001E7EDC File Offset: 0x001E60DC
	public override void OnBegin()
	{
		base.finish();
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.EndTutorial(this._stepData.RootTutorial);
		if (this._callbackEndTutorialEvent != null)
		{
			this._callbackEndTutorialEvent();
		}
		if (TutorialManager.Instance.GetTypeTutorial() != TutorialManager.Tutorials.FAST_TRACK)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		if (TutorialManager.Instance.GetTypeTutorial() != TutorialManager.Tutorials.PLAY_NODE_MAP && this._stepData.TypeTutorial != TutorialManager.Tutorials.DRAGON_UPGRADE)
		{
			UIController.Instance.UnlockCamera(false);
		}
		TutorialManager.Instance.FinishTutorial();
		ServiceLocator.Instance.AppEvents.TriggerMainTutorialFinished();
	}
}
