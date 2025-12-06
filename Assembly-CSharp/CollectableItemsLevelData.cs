using System;

// Token: 0x02000AFB RID: 2811
public class CollectableItemsLevelData
{
	// Token: 0x06005346 RID: 21318 RVA: 0x0017ED4C File Offset: 0x0017CF4C
	public CollectableItemsLevelData(int lvlId, int collectableItemId, int spawnPoint)
	{
		this._lvlId = lvlId;
		this._collectableItemId = collectableItemId;
		this._spawnPoint = spawnPoint;
	}

	// Token: 0x17000951 RID: 2385
	// (get) Token: 0x06005347 RID: 21319 RVA: 0x0017ED6C File Offset: 0x0017CF6C
	public int lvlId
	{
		get
		{
			return this._lvlId;
		}
	}

	// Token: 0x17000952 RID: 2386
	// (get) Token: 0x06005348 RID: 21320 RVA: 0x0017ED74 File Offset: 0x0017CF74
	public int CollectableItemId
	{
		get
		{
			return this._collectableItemId;
		}
	}

	// Token: 0x17000953 RID: 2387
	// (get) Token: 0x06005349 RID: 21321 RVA: 0x0017ED7C File Offset: 0x0017CF7C
	public int SpawnPoint
	{
		get
		{
			return this._spawnPoint;
		}
	}

	// Token: 0x040043CF RID: 17359
	private int _lvlId;

	// Token: 0x040043D0 RID: 17360
	private int _collectableItemId;

	// Token: 0x040043D1 RID: 17361
	private int _spawnPoint;
}
