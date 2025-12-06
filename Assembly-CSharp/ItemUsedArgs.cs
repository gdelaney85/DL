using System;

// Token: 0x02000CE4 RID: 3300
public class ItemUsedArgs : EventArgs
{
	// Token: 0x06006170 RID: 24944 RVA: 0x001C5400 File Offset: 0x001C3600
	public ItemUsedArgs(ItemData item)
	{
		this.Item = item;
	}

	// Token: 0x17000B40 RID: 2880
	// (get) Token: 0x06006171 RID: 24945 RVA: 0x001C5410 File Offset: 0x001C3610
	// (set) Token: 0x06006172 RID: 24946 RVA: 0x001C5418 File Offset: 0x001C3618
	public ItemData Item { get; private set; }
}
