using System;

// Token: 0x02000B15 RID: 2837
public class GachaRewardListData
{
	// Token: 0x06005405 RID: 21509 RVA: 0x001808FC File Offset: 0x0017EAFC
	public GachaRewardListData(int id, string icon, string amount, string resource)
	{
		this.Id = id;
		this.Icon = icon;
		this.Amount = amount;
		this.Resource = resource;
	}

	// Token: 0x170009AB RID: 2475
	// (get) Token: 0x06005406 RID: 21510 RVA: 0x0018092C File Offset: 0x0017EB2C
	// (set) Token: 0x06005407 RID: 21511 RVA: 0x00180934 File Offset: 0x0017EB34
	public int Id { get; private set; }

	// Token: 0x170009AC RID: 2476
	// (get) Token: 0x06005408 RID: 21512 RVA: 0x00180940 File Offset: 0x0017EB40
	// (set) Token: 0x06005409 RID: 21513 RVA: 0x00180948 File Offset: 0x0017EB48
	public string Icon { get; private set; }

	// Token: 0x170009AD RID: 2477
	// (get) Token: 0x0600540A RID: 21514 RVA: 0x00180954 File Offset: 0x0017EB54
	// (set) Token: 0x0600540B RID: 21515 RVA: 0x0018095C File Offset: 0x0017EB5C
	public string Amount { get; private set; }

	// Token: 0x170009AE RID: 2478
	// (get) Token: 0x0600540C RID: 21516 RVA: 0x00180968 File Offset: 0x0017EB68
	// (set) Token: 0x0600540D RID: 21517 RVA: 0x00180970 File Offset: 0x0017EB70
	public string Resource { get; private set; }
}
