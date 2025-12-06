using System;

// Token: 0x02000BD7 RID: 3031
public class HeartPowerUpItem : InmediatePowerUpItem
{
	// Token: 0x06005B1E RID: 23326 RVA: 0x0019EBC4 File Offset: 0x0019CDC4
	public HeartPowerUpItem(ItemData itemData) : base(itemData)
	{
	}

	// Token: 0x06005B1F RID: 23327 RVA: 0x0019EBD0 File Offset: 0x0019CDD0
	public override void Init()
	{
	}

	// Token: 0x06005B20 RID: 23328 RVA: 0x0019EBD4 File Offset: 0x0019CDD4
	public override void Update(float deltaTime)
	{
	}

	// Token: 0x17000AFD RID: 2813
	// (get) Token: 0x06005B21 RID: 23329 RVA: 0x0019EBD8 File Offset: 0x0019CDD8
	public override bool CanUseItem
	{
		get
		{
			return base.CanUseItem && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().IsDamaged;
		}
	}

	// Token: 0x06005B22 RID: 23330 RVA: 0x0019EC0C File Offset: 0x0019CE0C
	public override void ApplyPowerUp()
	{
		if (!this.CanUseItem)
		{
			return;
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().AddHeart(50);
	}
}
