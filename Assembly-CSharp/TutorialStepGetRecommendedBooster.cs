using System;
using UnityEngine;

// Token: 0x02000D82 RID: 3458
public class TutorialStepGetRecommendedBooster : TutorialStep
{
	// Token: 0x06006826 RID: 26662 RVA: 0x001E80E8 File Offset: 0x001E62E8
	public TutorialStepGetRecommendedBooster(TutorialStepData step) : base(step)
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

	// Token: 0x06006827 RID: 26663 RVA: 0x001E8154 File Offset: 0x001E6354
	public override void OnBegin()
	{
		if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead)
		{
			TutorialManager.Instance.InitTutorial(132, this._callbackEndTutorialEvent);
			return;
		}
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, word, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(true);
		GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick(false);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInputInAction = true;
	}

	// Token: 0x06006828 RID: 26664 RVA: 0x001E8268 File Offset: 0x001E6468
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006829 RID: 26665 RVA: 0x001E8270 File Offset: 0x001E6470
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		if (typeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE)
		{
			int itemId = 8;
			if (!this.CheckHasBooster(itemId))
			{
				this.GiveItem(itemId);
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600682A RID: 26666 RVA: 0x001E82A0 File Offset: 0x001E64A0
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x0600682B RID: 26667 RVA: 0x001E82E8 File Offset: 0x001E64E8
	private bool CheckHasBooster(int itemId)
	{
		return UserState.Instance.GetItemUserStateById(itemId) != null && UserState.Instance.GetItemUserStateById(itemId).Count > 0;
	}

	// Token: 0x0600682C RID: 26668 RVA: 0x001E831C File Offset: 0x001E651C
	private void GiveItem(int itemId)
	{
		UserState.Instance.AssignStorageItem(itemId, false, false, "Tutorial", string.Empty);
	}
}
