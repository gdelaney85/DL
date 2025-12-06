using System;

// Token: 0x02000CDF RID: 3295
public class OnChangeSkin : EventArgs
{
	// Token: 0x06006133 RID: 24883 RVA: 0x001C3CB0 File Offset: 0x001C1EB0
	public OnChangeSkin(ContainerSelectSkin container)
	{
		this._container = container;
	}

	// Token: 0x17000B37 RID: 2871
	// (get) Token: 0x06006134 RID: 24884 RVA: 0x001C3CC0 File Offset: 0x001C1EC0
	// (set) Token: 0x06006135 RID: 24885 RVA: 0x001C3CC8 File Offset: 0x001C1EC8
	public ContainerSelectSkin _container { get; set; }
}
