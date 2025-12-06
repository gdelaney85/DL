using System;

// Token: 0x02000B37 RID: 2871
public class Treasure
{
	// Token: 0x06005622 RID: 22050 RVA: 0x001872E0 File Offset: 0x001854E0
	public Treasure(string treasure, int quant)
	{
		this.selectTreasure(treasure);
		this._quantity = quant;
	}

	// Token: 0x06005623 RID: 22051 RVA: 0x001872F8 File Offset: 0x001854F8
	private void selectTreasure(string treasure)
	{
		if (treasure == "d")
		{
			this._isGold = Treasure.UseToBuy.DRAGONS;
		}
		else if ("c".Equals(treasure))
		{
			this._isGold = Treasure.UseToBuy.GEMS;
		}
		else if (treasure == "i")
		{
			this._isGold = Treasure.UseToBuy.LIVES;
		}
		else if ("g".Equals(treasure))
		{
			this._isGold = Treasure.UseToBuy.COINS;
		}
	}

	// Token: 0x17000A1F RID: 2591
	// (get) Token: 0x06005624 RID: 22052 RVA: 0x00187370 File Offset: 0x00185570
	public Treasure.UseToBuy isGold
	{
		get
		{
			return this._isGold;
		}
	}

	// Token: 0x17000A20 RID: 2592
	// (get) Token: 0x06005625 RID: 22053 RVA: 0x00187378 File Offset: 0x00185578
	public int Quantity
	{
		get
		{
			return this._quantity;
		}
	}

	// Token: 0x0400468A RID: 18058
	private Treasure.UseToBuy _isGold;

	// Token: 0x0400468B RID: 18059
	private int _quantity;

	// Token: 0x02000B38 RID: 2872
	public enum UseToBuy
	{
		// Token: 0x0400468D RID: 18061
		COINS,
		// Token: 0x0400468E RID: 18062
		GEMS,
		// Token: 0x0400468F RID: 18063
		LIVES,
		// Token: 0x04004690 RID: 18064
		DRAGONS
	}
}
