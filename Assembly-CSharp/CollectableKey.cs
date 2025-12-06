using System;

// Token: 0x02000C5A RID: 3162
public class CollectableKey : SpawnableResource
{
	// Token: 0x06005EB8 RID: 24248 RVA: 0x001B4548 File Offset: 0x001B2748
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.KEY;
	}

	// Token: 0x06005EB9 RID: 24249 RVA: 0x001B454C File Offset: 0x001B274C
	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.KEY;
	}

	// Token: 0x06005EBA RID: 24250 RVA: 0x001B4550 File Offset: 0x001B2750
	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.KEY);
	}
}
