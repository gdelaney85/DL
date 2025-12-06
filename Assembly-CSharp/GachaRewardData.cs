using System;

// Token: 0x02000B18 RID: 2840
public class GachaRewardData
{
	// Token: 0x06005415 RID: 21525 RVA: 0x001809E0 File Offset: 0x0017EBE0
	public GachaRewardData(int id, float chance, ResourceData reward, bool premium, float cost)
	{
		this.Id = id;
		this.Chance = chance;
		this.Reward = reward;
		this.Premium = premium;
		this.Cost = cost;
		this.Weight = 0f;
	}

	// Token: 0x170009B1 RID: 2481
	// (get) Token: 0x06005416 RID: 21526 RVA: 0x00180A24 File Offset: 0x0017EC24
	// (set) Token: 0x06005417 RID: 21527 RVA: 0x00180A2C File Offset: 0x0017EC2C
	public int Id { get; private set; }

	// Token: 0x170009B2 RID: 2482
	// (get) Token: 0x06005418 RID: 21528 RVA: 0x00180A38 File Offset: 0x0017EC38
	// (set) Token: 0x06005419 RID: 21529 RVA: 0x00180A40 File Offset: 0x0017EC40
	public float Chance { get; private set; }

	// Token: 0x170009B3 RID: 2483
	// (get) Token: 0x0600541A RID: 21530 RVA: 0x00180A4C File Offset: 0x0017EC4C
	// (set) Token: 0x0600541B RID: 21531 RVA: 0x00180A54 File Offset: 0x0017EC54
	public ResourceData Reward { get; private set; }

	// Token: 0x170009B4 RID: 2484
	// (get) Token: 0x0600541C RID: 21532 RVA: 0x00180A60 File Offset: 0x0017EC60
	// (set) Token: 0x0600541D RID: 21533 RVA: 0x00180A68 File Offset: 0x0017EC68
	public bool Premium { get; private set; }

	// Token: 0x170009B5 RID: 2485
	// (get) Token: 0x0600541E RID: 21534 RVA: 0x00180A74 File Offset: 0x0017EC74
	// (set) Token: 0x0600541F RID: 21535 RVA: 0x00180A7C File Offset: 0x0017EC7C
	public float Cost { get; private set; }

	// Token: 0x170009B6 RID: 2486
	// (get) Token: 0x06005420 RID: 21536 RVA: 0x00180A88 File Offset: 0x0017EC88
	// (set) Token: 0x06005421 RID: 21537 RVA: 0x00180A90 File Offset: 0x0017EC90
	public float Weight { get; set; }
}
