using System;
using UnityEngine;

// Token: 0x02000D8A RID: 3466
public class TutorialStepTapButton : TutorialStep
{
	// Token: 0x06006852 RID: 26706 RVA: 0x001E8C28 File Offset: 0x001E6E28
	public TutorialStepTapButton(TutorialStepData step) : base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			this._levelToTriggered = array[0].ToInt(0);
		}
	}

	// Token: 0x06006853 RID: 26707 RVA: 0x001E8C74 File Offset: 0x001E6E74
	protected virtual void PrepareElementToPoint()
	{
		this._nameElementToPoint = this._stepData.NameElementToPoint;
		this._elementToPoint = null;
	}

	// Token: 0x06006854 RID: 26708 RVA: 0x001E8C90 File Offset: 0x001E6E90
	public override void OnBegin()
	{
		this.PrepareElementToPoint();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._nameElementToPoint, this._stepData.AppearMentor, 1f, true, this._elementToPoint);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
		this._canPressButton = true;
	}

	// Token: 0x06006855 RID: 26709 RVA: 0x001E8D18 File Offset: 0x001E6F18
	public override bool CanPressButton()
	{
		return this._canPressButton;
	}

	// Token: 0x06006856 RID: 26710 RVA: 0x001E8D20 File Offset: 0x001E6F20
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	// Token: 0x06006857 RID: 26711 RVA: 0x001E8D24 File Offset: 0x001E6F24
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006858 RID: 26712 RVA: 0x001E8D28 File Offset: 0x001E6F28
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006859 RID: 26713 RVA: 0x001E8D30 File Offset: 0x001E6F30
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x04005996 RID: 22934
	private bool _canPressButton;

	// Token: 0x04005997 RID: 22935
	protected string _nameElementToPoint;

	// Token: 0x04005998 RID: 22936
	protected GameObject _elementToPoint;
}
