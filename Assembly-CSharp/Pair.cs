using System;

// Token: 0x02000BAD RID: 2989
public class Pair<T, U>
{
	// Token: 0x060059A3 RID: 22947 RVA: 0x00197EF4 File Offset: 0x001960F4
	public Pair()
	{
	}

	// Token: 0x060059A4 RID: 22948 RVA: 0x00197EFC File Offset: 0x001960FC
	public Pair(T first, U second)
	{
		this.First = first;
		this.Second = second;
	}

	// Token: 0x17000AE5 RID: 2789
	// (get) Token: 0x060059A5 RID: 22949 RVA: 0x00197F14 File Offset: 0x00196114
	// (set) Token: 0x060059A6 RID: 22950 RVA: 0x00197F1C File Offset: 0x0019611C
	public T First { get; set; }

	// Token: 0x17000AE6 RID: 2790
	// (get) Token: 0x060059A7 RID: 22951 RVA: 0x00197F28 File Offset: 0x00196128
	// (set) Token: 0x060059A8 RID: 22952 RVA: 0x00197F30 File Offset: 0x00196130
	public U Second { get; set; }
}
