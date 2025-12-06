using System;

// Token: 0x02000B66 RID: 2918
public class SpawnResourceData
{
	// Token: 0x06005839 RID: 22585 RVA: 0x0019187C File Offset: 0x0018FA7C
	public SpawnResourceData(int levelID, int resourceId, ResourceData resourceToSpawn)
	{
		this.LevelID = levelID;
		this.ResourceId = resourceId;
		this.ResourceToSpawn = resourceToSpawn;
	}

	// Token: 0x17000AC2 RID: 2754
	// (get) Token: 0x0600583A RID: 22586 RVA: 0x001918A4 File Offset: 0x0018FAA4
	// (set) Token: 0x0600583B RID: 22587 RVA: 0x001918AC File Offset: 0x0018FAAC
	public int LevelID { get; private set; }

	// Token: 0x17000AC3 RID: 2755
	// (get) Token: 0x0600583C RID: 22588 RVA: 0x001918B8 File Offset: 0x0018FAB8
	// (set) Token: 0x0600583D RID: 22589 RVA: 0x001918C0 File Offset: 0x0018FAC0
	public int ResourceId { get; private set; }

	// Token: 0x17000AC4 RID: 2756
	// (get) Token: 0x0600583E RID: 22590 RVA: 0x001918CC File Offset: 0x0018FACC
	// (set) Token: 0x0600583F RID: 22591 RVA: 0x001918D4 File Offset: 0x0018FAD4
	public ResourceData ResourceToSpawn { get; private set; }

	// Token: 0x0400499C RID: 18844
	public const int ItemSpawnedInvalidId = -1;
}
