using System;

// Token: 0x02000D65 RID: 3429
public class DailybonusData
{
	// Token: 0x06006648 RID: 26184 RVA: 0x001E05E4 File Offset: 0x001DE7E4
	public DailybonusData()
	{
	}

	// Token: 0x06006649 RID: 26185 RVA: 0x001E05EC File Offset: 0x001DE7EC
	public DailybonusData(string uuid, bool processed, ResourceData reward, int day)
	{
		this.Uuid = uuid;
		this.Processed = processed;
		this.Reward = reward;
		this.Day = day;
		this.IsCurrent = false;
		this.IsNext = false;
	}

	// Token: 0x17000B79 RID: 2937
	// (get) Token: 0x0600664A RID: 26186 RVA: 0x001E062C File Offset: 0x001DE82C
	// (set) Token: 0x0600664B RID: 26187 RVA: 0x001E0634 File Offset: 0x001DE834
	public string Uuid { get; private set; }

	// Token: 0x17000B7A RID: 2938
	// (get) Token: 0x0600664C RID: 26188 RVA: 0x001E0640 File Offset: 0x001DE840
	// (set) Token: 0x0600664D RID: 26189 RVA: 0x001E0648 File Offset: 0x001DE848
	public bool Processed { get; private set; }

	// Token: 0x17000B7B RID: 2939
	// (get) Token: 0x0600664E RID: 26190 RVA: 0x001E0654 File Offset: 0x001DE854
	// (set) Token: 0x0600664F RID: 26191 RVA: 0x001E065C File Offset: 0x001DE85C
	public ResourceData Reward { get; private set; }

	// Token: 0x17000B7C RID: 2940
	// (get) Token: 0x06006650 RID: 26192 RVA: 0x001E0668 File Offset: 0x001DE868
	// (set) Token: 0x06006651 RID: 26193 RVA: 0x001E0670 File Offset: 0x001DE870
	public int Day { get; private set; }

	// Token: 0x17000B7D RID: 2941
	// (get) Token: 0x06006652 RID: 26194 RVA: 0x001E067C File Offset: 0x001DE87C
	// (set) Token: 0x06006653 RID: 26195 RVA: 0x001E0684 File Offset: 0x001DE884
	public bool IsCurrent { get; set; }

	// Token: 0x17000B7E RID: 2942
	// (get) Token: 0x06006654 RID: 26196 RVA: 0x001E0690 File Offset: 0x001DE890
	// (set) Token: 0x06006655 RID: 26197 RVA: 0x001E0698 File Offset: 0x001DE898
	public bool IsNext { get; set; }
}
