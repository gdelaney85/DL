using System;

// Token: 0x02000CD6 RID: 3286
public class OnChangeDragon : EventArgs
{
	// Token: 0x060060F1 RID: 24817 RVA: 0x001C26C8 File Offset: 0x001C08C8
	public OnChangeDragon(ContainerDragonBook container)
	{
		this._container = container;
	}

	// Token: 0x17000B32 RID: 2866
	// (get) Token: 0x060060F2 RID: 24818 RVA: 0x001C26D8 File Offset: 0x001C08D8
	// (set) Token: 0x060060F3 RID: 24819 RVA: 0x001C26E0 File Offset: 0x001C08E0
	public ContainerDragonBook _container { get; set; }
}
