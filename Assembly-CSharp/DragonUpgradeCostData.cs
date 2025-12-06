using System;

// Token: 0x02000B10 RID: 2832
public class DragonUpgradeCostData
{
	// Token: 0x060053DA RID: 21466 RVA: 0x001802BC File Offset: 0x0017E4BC
	public DragonUpgradeCostData(int level, UpgradeCostDragon upgradeD)
	{
		this.Level = level;
		this.UpgradeCost = upgradeD;
	}

	// Token: 0x17000992 RID: 2450
	// (get) Token: 0x060053DB RID: 21467 RVA: 0x001802D4 File Offset: 0x0017E4D4
	// (set) Token: 0x060053DC RID: 21468 RVA: 0x001802DC File Offset: 0x0017E4DC
	public int Level { get; private set; }

	// Token: 0x04004431 RID: 17457
	public UpgradeCostDragon UpgradeCost;
}
