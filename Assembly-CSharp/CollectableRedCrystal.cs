using System;
using DarkTonic.MasterAudio;

// Token: 0x02000C5D RID: 3165
public class CollectableRedCrystal : SpawnableResource
{
	// Token: 0x06005EC5 RID: 24261 RVA: 0x001B46F8 File Offset: 0x001B28F8
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.RED_CRYSTAL;
	}

	// Token: 0x06005EC6 RID: 24262 RVA: 0x001B46FC File Offset: 0x001B28FC
	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.RED_CRYSTAL;
	}

	// Token: 0x06005EC7 RID: 24263 RVA: 0x001B4700 File Offset: 0x001B2900
	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.RED_CRYSTAL);
	}

	// Token: 0x06005EC8 RID: 24264 RVA: 0x001B4710 File Offset: 0x001B2910
	protected override void PlayCatchSound()
	{
		MasterAudio.PlaySoundAndForget("GPSpecialGem", 1f, null, 0f, null);
	}
}
