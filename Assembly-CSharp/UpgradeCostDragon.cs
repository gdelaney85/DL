using System;

// Token: 0x02000B0E RID: 2830
public class UpgradeCostDragon
{
	// Token: 0x060053D7 RID: 21463 RVA: 0x00180294 File Offset: 0x0017E494
	public UpgradeCostDragon(UpgradeCostDragon.UseToUpgrade isGold, int cost)
	{
		this._isGold = isGold;
		this._cost = cost;
	}

	// Token: 0x17000990 RID: 2448
	// (get) Token: 0x060053D8 RID: 21464 RVA: 0x001802AC File Offset: 0x0017E4AC
	public UpgradeCostDragon.UseToUpgrade isGold
	{
		get
		{
			return this._isGold;
		}
	}

	// Token: 0x17000991 RID: 2449
	// (get) Token: 0x060053D9 RID: 21465 RVA: 0x001802B4 File Offset: 0x0017E4B4
	public int Cost
	{
		get
		{
			return this._cost;
		}
	}

	// Token: 0x0400442C RID: 17452
	private UpgradeCostDragon.UseToUpgrade _isGold;

	// Token: 0x0400442D RID: 17453
	private int _cost;

	// Token: 0x02000B0F RID: 2831
	public enum UseToUpgrade
	{
		// Token: 0x0400442F RID: 17455
		COINS,
		// Token: 0x04004430 RID: 17456
		GEMS
	}
}
