using System;

// Token: 0x02000B4A RID: 2890
public class MicroRewardGoldValuesData
{
	// Token: 0x060056E5 RID: 22245 RVA: 0x00188F10 File Offset: 0x00187110
	public MicroRewardGoldValuesData(int nodeId, int value)
	{
		this.NodeId = nodeId;
		this.Value = value;
	}

	// Token: 0x17000A76 RID: 2678
	// (get) Token: 0x060056E6 RID: 22246 RVA: 0x00188F28 File Offset: 0x00187128
	// (set) Token: 0x060056E7 RID: 22247 RVA: 0x00188F30 File Offset: 0x00187130
	public int NodeId { get; private set; }

	// Token: 0x17000A77 RID: 2679
	// (get) Token: 0x060056E8 RID: 22248 RVA: 0x00188F3C File Offset: 0x0018713C
	// (set) Token: 0x060056E9 RID: 22249 RVA: 0x00188F44 File Offset: 0x00187144
	public int Value { get; private set; }
}
