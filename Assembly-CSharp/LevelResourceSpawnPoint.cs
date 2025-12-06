using System;

// Token: 0x02000C77 RID: 3191
public class LevelResourceSpawnPoint : ISpawnerElement
{
	// Token: 0x06005F45 RID: 24389 RVA: 0x001B7C74 File Offset: 0x001B5E74
	protected override bool DestroyParent()
	{
		return true;
	}

	// Token: 0x06005F46 RID: 24390 RVA: 0x001B7C78 File Offset: 0x001B5E78
	private void Start()
	{
		this.SpawnCoinIfPicked();
	}
}
