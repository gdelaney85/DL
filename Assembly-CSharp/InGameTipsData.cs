using System;

// Token: 0x02000B31 RID: 2865
public class InGameTipsData
{
	// Token: 0x060055CE RID: 21966 RVA: 0x00186110 File Offset: 0x00184310
	public InGameTipsData(int id, string tip)
	{
		this.Id = id;
		this.Tip = tip;
	}

	// Token: 0x17000A02 RID: 2562
	// (get) Token: 0x060055CF RID: 21967 RVA: 0x00186128 File Offset: 0x00184328
	// (set) Token: 0x060055D0 RID: 21968 RVA: 0x00186130 File Offset: 0x00184330
	public int Id { get; private set; }

	// Token: 0x17000A03 RID: 2563
	// (get) Token: 0x060055D1 RID: 21969 RVA: 0x0018613C File Offset: 0x0018433C
	// (set) Token: 0x060055D2 RID: 21970 RVA: 0x00186144 File Offset: 0x00184344
	public string Tip { get; private set; }
}
