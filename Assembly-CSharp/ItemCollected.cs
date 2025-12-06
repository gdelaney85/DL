using System;

// Token: 0x0200090E RID: 2318
public class ItemCollected
{
	// Token: 0x0600413C RID: 16700 RVA: 0x0011CCDC File Offset: 0x0011AEDC
	public ItemCollected(int id, ResourceData resource)
	{
		this.Id = id;
		this.Resource = resource;
	}

	// Token: 0x1700085E RID: 2142
	// (get) Token: 0x0600413D RID: 16701 RVA: 0x0011CCF4 File Offset: 0x0011AEF4
	// (set) Token: 0x0600413E RID: 16702 RVA: 0x0011CCFC File Offset: 0x0011AEFC
	public int Id { get; private set; }

	// Token: 0x1700085F RID: 2143
	// (get) Token: 0x0600413F RID: 16703 RVA: 0x0011CD08 File Offset: 0x0011AF08
	// (set) Token: 0x06004140 RID: 16704 RVA: 0x0011CD10 File Offset: 0x0011AF10
	public ResourceData Resource { get; private set; }
}
