using System;
using UnityEngine;

// Token: 0x02000D78 RID: 3448
public class TutorialStepBuyDragon : TutorialStep
{
	// Token: 0x060067F2 RID: 26610 RVA: 0x001E7958 File Offset: 0x001E5B58
	public TutorialStepBuyDragon(TutorialStepData step) : base(step)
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

	// Token: 0x060067F3 RID: 26611 RVA: 0x001E79C4 File Offset: 0x001E5BC4
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		text = text.Replace("%", GameData.Instance.GetDragonById(1).Name);
		GameObject gameObject = GameObject.Find(this._stepData.NameElementToPoint);
		gameObject = gameObject.GetComponent<ContainerDragonBook>().button.gameObject;
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, text, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, false, gameObject);
		this._tutorialScreen.ChangesInContainer(this._stepData, false);
	}

	// Token: 0x060067F4 RID: 26612 RVA: 0x001E7A80 File Offset: 0x001E5C80
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060067F5 RID: 26613 RVA: 0x001E7A88 File Offset: 0x001E5C88
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	// Token: 0x060067F6 RID: 26614 RVA: 0x001E7A8C File Offset: 0x001E5C8C
	public override void OnEnd()
	{
		UserState.Instance.EndTutorial(this._stepData.RootTutorial);
		this._tutorialScreen.ChangesInContainer(this._stepData, true);
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
