using System;

// Token: 0x02000B06 RID: 2822
public class BoosterCostInfo
{
	// Token: 0x0600538D RID: 21389 RVA: 0x0017FB40 File Offset: 0x0017DD40
	public BoosterCostInfo(int level, float percent, ResourceData cost)
	{
		this.Level = level;
		this.Percent = percent;
		this.Cost = cost;
	}

	// Token: 0x17000963 RID: 2403
	// (get) Token: 0x0600538F RID: 21391 RVA: 0x0017FB74 File Offset: 0x0017DD74
	// (set) Token: 0x0600538E RID: 21390 RVA: 0x0017FB68 File Offset: 0x0017DD68
	public int Level { get; private set; }

	// Token: 0x17000964 RID: 2404
	// (get) Token: 0x06005391 RID: 21393 RVA: 0x0017FB88 File Offset: 0x0017DD88
	// (set) Token: 0x06005390 RID: 21392 RVA: 0x0017FB7C File Offset: 0x0017DD7C
	public float Percent { get; private set; }

	// Token: 0x17000965 RID: 2405
	// (get) Token: 0x06005393 RID: 21395 RVA: 0x0017FB9C File Offset: 0x0017DD9C
	// (set) Token: 0x06005392 RID: 21394 RVA: 0x0017FB90 File Offset: 0x0017DD90
	public ResourceData Cost { get; private set; }
}
