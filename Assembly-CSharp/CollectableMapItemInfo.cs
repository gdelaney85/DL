using System;

// Token: 0x02000C56 RID: 3158
public struct CollectableMapItemInfo
{
	// Token: 0x06005E9E RID: 24222 RVA: 0x001B3C70 File Offset: 0x001B1E70
	public CollectableMapItemInfo(int itemId, int spawnPoint)
	{
		this.ItemId = itemId;
		this.SpawnPoint = spawnPoint;
	}

	// Token: 0x17000B29 RID: 2857
	// (get) Token: 0x06005E9F RID: 24223 RVA: 0x001B3C80 File Offset: 0x001B1E80
	// (set) Token: 0x06005EA0 RID: 24224 RVA: 0x001B3C88 File Offset: 0x001B1E88
	public int ItemId { get; private set; }

	// Token: 0x17000B2A RID: 2858
	// (get) Token: 0x06005EA1 RID: 24225 RVA: 0x001B3C94 File Offset: 0x001B1E94
	// (set) Token: 0x06005EA2 RID: 24226 RVA: 0x001B3C9C File Offset: 0x001B1E9C
	public int SpawnPoint { get; private set; }
}
