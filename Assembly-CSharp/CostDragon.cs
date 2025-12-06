using System;

// Token: 0x02000B0A RID: 2826
public class CostDragon
{
	// Token: 0x0600539E RID: 21406 RVA: 0x0017FCB4 File Offset: 0x0017DEB4
	public CostDragon(CostDragon.UseToBuy isGold, int quant)
	{
		this.costType = isGold;
		this._quantity = quant;
	}

	// Token: 0x17000969 RID: 2409
	// (get) Token: 0x0600539F RID: 21407 RVA: 0x0017FCCC File Offset: 0x0017DECC
	public CostDragon.UseToBuy CostType
	{
		get
		{
			return this.costType;
		}
	}

	// Token: 0x1700096A RID: 2410
	// (get) Token: 0x060053A0 RID: 21408 RVA: 0x0017FCD4 File Offset: 0x0017DED4
	public int Quantity
	{
		get
		{
			return this._quantity;
		}
	}

	// Token: 0x040043FF RID: 17407
	private CostDragon.UseToBuy costType;

	// Token: 0x04004400 RID: 17408
	private int _quantity;

	// Token: 0x02000B0B RID: 2827
	public enum UseToBuy
	{
		// Token: 0x04004402 RID: 17410
		COINS,
		// Token: 0x04004403 RID: 17411
		GEMS
	}
}
