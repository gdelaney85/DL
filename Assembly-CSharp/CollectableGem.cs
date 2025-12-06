using System;

// Token: 0x02000C53 RID: 3155
public class CollectableGem : SpawnableResource
{
	// Token: 0x06005E95 RID: 24213 RVA: 0x001B3C1C File Offset: 0x001B1E1C
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.GEM;
	}

	// Token: 0x06005E96 RID: 24214 RVA: 0x001B3C20 File Offset: 0x001B1E20
	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.GEMS;
	}

	// Token: 0x06005E97 RID: 24215 RVA: 0x001B3C24 File Offset: 0x001B1E24
	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.GEM);
	}
}
