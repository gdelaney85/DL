using System;

// Token: 0x02000CD8 RID: 3288
public class OnClosePopup : EventArgs
{
	// Token: 0x060060F7 RID: 24823 RVA: 0x001C2710 File Offset: 0x001C0910
	public OnClosePopup(ContainerDragonBook container)
	{
		this._container = container;
	}

	// Token: 0x17000B34 RID: 2868
	// (get) Token: 0x060060F8 RID: 24824 RVA: 0x001C2720 File Offset: 0x001C0920
	// (set) Token: 0x060060F9 RID: 24825 RVA: 0x001C2728 File Offset: 0x001C0928
	public ContainerDragonBook _container { get; set; }
}
