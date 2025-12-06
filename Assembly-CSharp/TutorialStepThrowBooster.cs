using System;

// Token: 0x02000DA4 RID: 3492
public class TutorialStepThrowBooster : TutorialStep
{
	// Token: 0x060068EB RID: 26859 RVA: 0x001EB770 File Offset: 0x001E9970
	public TutorialStepThrowBooster(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x060068EC RID: 26860 RVA: 0x001EB77C File Offset: 0x001E997C
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint + SharedDataDragon.Instance.IdRecommendedItem, false, 1f, true, null);
		if (GameController.instance)
		{
			JoystickController joystickControllerRef = IGameController.IGCInstance.JoystickControllerRef;
			if (joystickControllerRef && joystickControllerRef.FireButton.gameObject.activeSelf)
			{
				joystickControllerRef.FireButton.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060068ED RID: 26861 RVA: 0x001EB83C File Offset: 0x001E9A3C
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068EE RID: 26862 RVA: 0x001EB844 File Offset: 0x001E9A44
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
