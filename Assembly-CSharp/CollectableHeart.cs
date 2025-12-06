using System;

// Token: 0x02000C55 RID: 3157
public class CollectableHeart : SpawnableResource
{
	// Token: 0x06005E9A RID: 24218 RVA: 0x001B3C44 File Offset: 0x001B1E44
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.HEART;
	}

	// Token: 0x06005E9B RID: 24219 RVA: 0x001B3C48 File Offset: 0x001B1E48
	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.LIVES;
	}

	// Token: 0x06005E9C RID: 24220 RVA: 0x001B3C4C File Offset: 0x001B1E4C
	protected override void AddResource()
	{
		GameController.instance._lifePickedCounter++;
	}

	// Token: 0x06005E9D RID: 24221 RVA: 0x001B3C60 File Offset: 0x001B1E60
	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.LIVE);
	}
}
