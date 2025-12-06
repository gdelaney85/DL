using System;
using UnityEngine;

// Token: 0x02000DA6 RID: 3494
public class TutorialStepUseBoosterStorage : TutorialStep
{
	// Token: 0x060068F2 RID: 26866 RVA: 0x001EB958 File Offset: 0x001E9B58
	public TutorialStepUseBoosterStorage(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x060068F3 RID: 26867 RVA: 0x001EB964 File Offset: 0x001E9B64
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, false, null);
		this._tutorialScreen.ChangesInContainer(this._stepData, true);
	}

	// Token: 0x060068F4 RID: 26868 RVA: 0x001EBA10 File Offset: 0x001E9C10
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068F5 RID: 26869 RVA: 0x001EBA18 File Offset: 0x001E9C18
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		this._tutorialScreen.ChangesInContainer(this._stepData, true);
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
		GUIMain.Instance.PauseGameWithPopup(false, false, POPUP_TYPE.BASE);
	}
}
