using System;

// Token: 0x02000D9D RID: 3485
public class TutorialStepTapSkipParticleEvolve : TutorialStepTapSkipParticle
{
	// Token: 0x060068CD RID: 26829 RVA: 0x001EAF9C File Offset: 0x001E919C
	public TutorialStepTapSkipParticleEvolve(TutorialStepData step) : base(step)
	{
	}

	// Token: 0x060068CE RID: 26830 RVA: 0x001EAFA8 File Offset: 0x001E91A8
	protected override ResourceData[] GetResources()
	{
		int costByDragon = GameData.Instance.GetCostByDragon(SharedDataDragon.Instance.dragonToUpgrade);
		ResourceData[] array = new ResourceData[1];
		ResourceData resourceData = new ResourceData("c", costByDragon, 0, 0);
		array[0] = resourceData;
		return array;
	}
}
