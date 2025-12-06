using System;

// Token: 0x02000BDB RID: 3035
public class LifePowerUpItem : PowerUpItem
{
	// Token: 0x06005B3D RID: 23357 RVA: 0x0019F0EC File Offset: 0x0019D2EC
	public LifePowerUpItem(ItemData itemData) : base(itemData)
	{
	}

	// Token: 0x06005B3E RID: 23358 RVA: 0x0019F0F8 File Offset: 0x0019D2F8
	public override void Init()
	{
	}

	// Token: 0x06005B3F RID: 23359 RVA: 0x0019F0FC File Offset: 0x0019D2FC
	public override void Update(float deltaTime)
	{
	}

	// Token: 0x17000B03 RID: 2819
	// (get) Token: 0x06005B40 RID: 23360 RVA: 0x0019F100 File Offset: 0x0019D300
	public override int Amount
	{
		get
		{
			return UserState.Instance.Lives;
		}
	}

	// Token: 0x17000B04 RID: 2820
	// (get) Token: 0x06005B41 RID: 23361 RVA: 0x0019F10C File Offset: 0x0019D30C
	public override bool CanBuyItem
	{
		get
		{
			return base.CanBuyItem;
		}
	}

	// Token: 0x17000B05 RID: 2821
	// (get) Token: 0x06005B42 RID: 23362 RVA: 0x0019F114 File Offset: 0x0019D314
	public override bool ShopButtonCanBuyItem
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005B43 RID: 23363 RVA: 0x0019F118 File Offset: 0x0019D318
	public override bool BuyItem()
	{
		return UserState.Instance.BuyLifeItem(base.Id, "Store", string.Empty);
	}
}
