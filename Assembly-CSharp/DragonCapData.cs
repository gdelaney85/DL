using System;

// Token: 0x02000B03 RID: 2819
public class DragonCapData
{
	// Token: 0x0600537C RID: 21372 RVA: 0x0017F8D8 File Offset: 0x0017DAD8
	public DragonCapData(int tier, int maxLevel, int upgradeTime, int upgradeCost)
	{
		this.TierCap = tier;
		this.MaxLevel = maxLevel;
		this.UpgradeTime = upgradeTime;
		this.UpgradeCost = upgradeCost;
	}

	// Token: 0x1700095F RID: 2399
	// (get) Token: 0x0600537E RID: 21374 RVA: 0x0017F90C File Offset: 0x0017DB0C
	// (set) Token: 0x0600537F RID: 21375 RVA: 0x0017F914 File Offset: 0x0017DB14
	public int MaxLevel { get; private set; }

	// Token: 0x17000960 RID: 2400
	// (get) Token: 0x06005380 RID: 21376 RVA: 0x0017F920 File Offset: 0x0017DB20
	// (set) Token: 0x06005381 RID: 21377 RVA: 0x0017F928 File Offset: 0x0017DB28
	public int TierCap { get; private set; }

	// Token: 0x17000961 RID: 2401
	// (get) Token: 0x06005382 RID: 21378 RVA: 0x0017F934 File Offset: 0x0017DB34
	// (set) Token: 0x06005383 RID: 21379 RVA: 0x0017F93C File Offset: 0x0017DB3C
	public int UpgradeTime { get; private set; }

	// Token: 0x17000962 RID: 2402
	// (get) Token: 0x06005384 RID: 21380 RVA: 0x0017F948 File Offset: 0x0017DB48
	// (set) Token: 0x06005385 RID: 21381 RVA: 0x0017F950 File Offset: 0x0017DB50
	public int UpgradeCost { get; private set; }

	// Token: 0x040043E7 RID: 17383
	public static readonly int DefaultEvolutionTime;
}
