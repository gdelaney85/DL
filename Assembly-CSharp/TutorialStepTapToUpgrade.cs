using System;
using UnityEngine;

// Token: 0x02000DA1 RID: 3489
public class TutorialStepTapToUpgrade : TutorialStep
{
	// Token: 0x060068DB RID: 26843 RVA: 0x001EB258 File Offset: 0x001E9458
	public TutorialStepTapToUpgrade(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x060068DC RID: 26844 RVA: 0x001EB264 File Offset: 0x001E9464
	public override void OnBegin()
	{
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name, null);
		text = text.Replace("{0}", word);
		if (this._stepData.TypeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE)
		{
			this.AddResources();
		}
		this._tutorialScreen.ReloadInfoScene(this._stepData, true, text, this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x060068DD RID: 26845 RVA: 0x001EB31C File Offset: 0x001E951C
	private void AddResources()
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		int currentLevelExperience = dragonOwnedById.GetCurrentLevelExperience();
		int nextLevelExperience = dragonOwnedById.GetNextLevelExperience();
		int num = dragonOwnedById.GetNextLevelExperience() / 2;
		this._maxTaps = Mathf.CeilToInt((float)(nextLevelExperience - currentLevelExperience) / (float)num);
		UserState.Instance.AddCoins(this._maxTaps * num, false, false, "Tutorial", "Dragon_Upgrade");
	}

	// Token: 0x060068DE RID: 26846 RVA: 0x001EB388 File Offset: 0x001E9588
	private void UpdateDragonUpgradeStep()
	{
		this._currentTaps++;
		if (this._currentTaps == this._maxTaps)
		{
			this.OnEnd();
		}
		else
		{
			this._tutorialScreen.FlipArrow();
		}
	}

	// Token: 0x060068DF RID: 26847 RVA: 0x001EB3C0 File Offset: 0x001E95C0
	public override void OnThrowEvent()
	{
		if (this._stepData.TypeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE)
		{
			this.UpdateDragonUpgradeStep();
		}
		else
		{
			this.OnEnd();
		}
	}

	// Token: 0x060068E0 RID: 26848 RVA: 0x001EB3E4 File Offset: 0x001E95E4
	public override void OnEnd()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(true);
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x040059A7 RID: 22951
	private int _maxTaps;

	// Token: 0x040059A8 RID: 22952
	private int _currentTaps;
}
