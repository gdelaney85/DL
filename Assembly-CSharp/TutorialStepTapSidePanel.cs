using System;

// Token: 0x02000D9A RID: 3482
public class TutorialStepTapSidePanel : TutorialStep
{
	// Token: 0x060068A5 RID: 26789 RVA: 0x001EA2F0 File Offset: 0x001E84F0
	public TutorialStepTapSidePanel(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x060068A6 RID: 26790 RVA: 0x001EA2FC File Offset: 0x001E84FC
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, true, 1.1f, true, null);
		this._tutorialScreen.EnabledCamera(false);
	}

	// Token: 0x060068A7 RID: 26791 RVA: 0x001EA368 File Offset: 0x001E8568
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068A8 RID: 26792 RVA: 0x001EA370 File Offset: 0x001E8570
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
