using System;

// Token: 0x02000D86 RID: 3462
public class TutorialStepRebuildFactory : TutorialStep
{
	// Token: 0x06006841 RID: 26689 RVA: 0x001E8844 File Offset: 0x001E6A44
	public TutorialStepRebuildFactory(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x06006842 RID: 26690 RVA: 0x001E8850 File Offset: 0x001E6A50
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, string.Empty, this._stepData.NameElementToPoint, false, 1.1f, false, null);
	}

	// Token: 0x06006843 RID: 26691 RVA: 0x001E8898 File Offset: 0x001E6A98
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006844 RID: 26692 RVA: 0x001E88A0 File Offset: 0x001E6AA0
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
