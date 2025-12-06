using System;

// Token: 0x02000B17 RID: 2839
public class GachaRewardDataFirstTry
{
	// Token: 0x06005410 RID: 21520 RVA: 0x001809A0 File Offset: 0x0017EBA0
	public GachaRewardDataFirstTry(int id, ResourceData rewardFree)
	{
		this.Id = id;
		this.RewardFree = rewardFree;
	}

	// Token: 0x170009AF RID: 2479
	// (get) Token: 0x06005411 RID: 21521 RVA: 0x001809B8 File Offset: 0x0017EBB8
	// (set) Token: 0x06005412 RID: 21522 RVA: 0x001809C0 File Offset: 0x0017EBC0
	public int Id { get; private set; }

	// Token: 0x170009B0 RID: 2480
	// (get) Token: 0x06005413 RID: 21523 RVA: 0x001809CC File Offset: 0x0017EBCC
	// (set) Token: 0x06005414 RID: 21524 RVA: 0x001809D4 File Offset: 0x0017EBD4
	public ResourceData RewardFree { get; private set; }
}
