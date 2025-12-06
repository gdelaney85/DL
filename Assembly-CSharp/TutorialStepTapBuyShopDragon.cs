using System;

// Token: 0x02000D8D RID: 3469
public class TutorialStepTapBuyShopDragon : TutorialStep
{
	// Token: 0x0600685D RID: 26717 RVA: 0x001E8E58 File Offset: 0x001E7058
	public TutorialStepTapBuyShopDragon(TutorialStepData step) : base(step)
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

	// Token: 0x0600685E RID: 26718 RVA: 0x001E8EC4 File Offset: 0x001E70C4
	public override void OnBegin()
	{
		ServiceLocator.Instance.AllowSync(false);
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		text = text.Replace("{0}", ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(1).Name, null));
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, text, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
		int quantity = GameData.Instance.GetDragonById(1).Cost.Quantity;
		UserState.Instance.AddCoins(quantity, false, false, "Tutorial", "Dragon");
	}

	// Token: 0x0600685F RID: 26719 RVA: 0x001E8F94 File Offset: 0x001E7194
	public override bool CanSkipTutorial()
	{
		return false;
	}

	// Token: 0x06006860 RID: 26720 RVA: 0x001E8F98 File Offset: 0x001E7198
	public override void OnThrowEvent()
	{
		this.OnEnd();
	}

	// Token: 0x06006861 RID: 26721 RVA: 0x001E8FA0 File Offset: 0x001E71A0
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}
}
