using System;

// Token: 0x02000D88 RID: 3464
public class TutorialStepTapAnyEpisodeCard : TutorialStepTapButtonScrollView
{
	// Token: 0x06006849 RID: 26697 RVA: 0x001E89D8 File Offset: 0x001E6BD8
	public TutorialStepTapAnyEpisodeCard(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x0600684A RID: 26698 RVA: 0x001E89E4 File Offset: 0x001E6BE4
	protected override void PrepareElementToPoint()
	{
		CampaignPhaseData episodePremiumToUnlock = TutorialManager.Instance.GetEpisodePremiumToUnlock();
		this._nameElementToPoint = this._stepData.NameElementToPoint + episodePremiumToUnlock.Order;
		this._elementToPoint = null;
	}
}
