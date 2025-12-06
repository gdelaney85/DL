using System;

// Token: 0x02000D91 RID: 3473
public class TutorialStepTapDailyGoal : TutorialStep
{
	// Token: 0x06006875 RID: 26741 RVA: 0x001E96E8 File Offset: 0x001E78E8
	public TutorialStepTapDailyGoal(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x06006876 RID: 26742 RVA: 0x001E96F4 File Offset: 0x001E78F4
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, true, 1.1f, true, null);
	}

	// Token: 0x06006877 RID: 26743 RVA: 0x001E9754 File Offset: 0x001E7954
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006878 RID: 26744 RVA: 0x001E975C File Offset: 0x001E795C
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
