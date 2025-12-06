using System;
using UnityEngine;

// Token: 0x02000D97 RID: 3479
public class TutorialStepTapRecommendedBooster : TutorialStep
{
	// Token: 0x06006895 RID: 26773 RVA: 0x001E9F6C File Offset: 0x001E816C
	public TutorialStepTapRecommendedBooster(TutorialStepData step) : base(step)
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

	// Token: 0x06006896 RID: 26774 RVA: 0x001E9FD8 File Offset: 0x001E81D8
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x06006897 RID: 26775 RVA: 0x001EA070 File Offset: 0x001E8270
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006898 RID: 26776 RVA: 0x001EA078 File Offset: 0x001E8278
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE;
	}

	// Token: 0x06006899 RID: 26777 RVA: 0x001EA080 File Offset: 0x001E8280
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(false);
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
