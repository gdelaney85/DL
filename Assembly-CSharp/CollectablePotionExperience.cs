using System;

// Token: 0x02000C5C RID: 3164
public class CollectablePotionExperience : SpawnableResource
{
	// Token: 0x06005EC2 RID: 24258 RVA: 0x001B46E8 File Offset: 0x001B28E8
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.POTION_EXPERIENCE;
	}

	// Token: 0x06005EC3 RID: 24259 RVA: 0x001B46EC File Offset: 0x001B28EC
	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.POTION_EXPERIENCE;
	}
}
