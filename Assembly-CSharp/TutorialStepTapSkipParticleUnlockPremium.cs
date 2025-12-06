using System;

// Token: 0x02000D9E RID: 3486
public class TutorialStepTapSkipParticleUnlockPremium : TutorialStepTapSkipParticle
{
	// Token: 0x060068CF RID: 26831 RVA: 0x001EAFE4 File Offset: 0x001E91E4
	public TutorialStepTapSkipParticleUnlockPremium(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x060068D0 RID: 26832 RVA: 0x001EAFF0 File Offset: 0x001E91F0
	protected override ResourceData[] GetResources()
	{
		return TutorialManager.Instance.GetEpisodePremiumToUnlock().CostPremiumEpisodes;
	}
}
