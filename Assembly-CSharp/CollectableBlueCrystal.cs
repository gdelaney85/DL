using System;
using DarkTonic.MasterAudio;

// Token: 0x02000C51 RID: 3153
public class CollectableBlueCrystal : SpawnableResource
{
	// Token: 0x06005E8B RID: 24203 RVA: 0x001B39B8 File Offset: 0x001B1BB8
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.BLUE_CRYSTAL;
	}

	// Token: 0x06005E8C RID: 24204 RVA: 0x001B39BC File Offset: 0x001B1BBC
	protected override GameResourcesManager.ResourceType GetResourcetype()
	{
		return GameResourcesManager.ResourceType.BLUE_CRYSTAL;
	}

	// Token: 0x06005E8D RID: 24205 RVA: 0x001B39C0 File Offset: 0x001B1BC0
	protected override void AddExperience()
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BLUE_CRYSTAL);
	}

	// Token: 0x06005E8E RID: 24206 RVA: 0x001B39D0 File Offset: 0x001B1BD0
	protected override void PlayCatchSound()
	{
		MasterAudio.PlaySoundAndForget("GPSpecialGem", 1f, null, 0f, null);
	}
}
