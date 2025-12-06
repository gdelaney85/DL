using System;

// Token: 0x02000BD8 RID: 3032
public abstract class InmediatePowerUpItem : PowerUpItem
{
	// Token: 0x06005B23 RID: 23331 RVA: 0x0019EC44 File Offset: 0x0019CE44
	public InmediatePowerUpItem(ItemData itemData) : base(itemData)
	{
	}

	// Token: 0x06005B24 RID: 23332
	public abstract void ApplyPowerUp();
}
