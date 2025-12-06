using System;

// Token: 0x02000CD7 RID: 3287
public class OnTooltip : EventArgs
{
	// Token: 0x060060F4 RID: 24820 RVA: 0x001C26EC File Offset: 0x001C08EC
	public OnTooltip(ContainerDragonBook container)
	{
		this._container = container;
	}

	// Token: 0x17000B33 RID: 2867
	// (get) Token: 0x060060F5 RID: 24821 RVA: 0x001C26FC File Offset: 0x001C08FC
	// (set) Token: 0x060060F6 RID: 24822 RVA: 0x001C2704 File Offset: 0x001C0904
	public ContainerDragonBook _container { get; set; }
}
