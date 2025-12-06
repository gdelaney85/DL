using System;
using System.Collections.Generic;

// Token: 0x02000B2B RID: 2859
public class GlobalData
{
	// Token: 0x06005580 RID: 21888 RVA: 0x00185B14 File Offset: 0x00183D14
	public GlobalData(string name, string value)
	{
		this.Name = name;
		this.Value = value;
	}

	// Token: 0x170009DD RID: 2525
	// (get) Token: 0x06005581 RID: 21889 RVA: 0x00185B2C File Offset: 0x00183D2C
	public bool AsBool
	{
		get
		{
			return bool.Parse(this.Value);
		}
	}

	// Token: 0x170009DE RID: 2526
	// (get) Token: 0x06005582 RID: 21890 RVA: 0x00185B3C File Offset: 0x00183D3C
	public float AsFloat
	{
		get
		{
			return float.Parse(this.Value);
		}
	}

	// Token: 0x170009DF RID: 2527
	// (get) Token: 0x06005583 RID: 21891 RVA: 0x00185B4C File Offset: 0x00183D4C
	public int AsInt
	{
		get
		{
			return int.Parse(this.Value);
		}
	}

	// Token: 0x170009E0 RID: 2528
	// (get) Token: 0x06005584 RID: 21892 RVA: 0x00185B5C File Offset: 0x00183D5C
	public long AsLong
	{
		get
		{
			return long.Parse(this.Value);
		}
	}

	// Token: 0x170009E1 RID: 2529
	// (get) Token: 0x06005585 RID: 21893 RVA: 0x00185B6C File Offset: 0x00183D6C
	public string AsString
	{
		get
		{
			return this.Value;
		}
	}

	// Token: 0x170009E2 RID: 2530
	// (get) Token: 0x06005586 RID: 21894 RVA: 0x00185B74 File Offset: 0x00183D74
	public double AsDouble
	{
		get
		{
			return double.Parse(this.Value);
		}
	}

	// Token: 0x170009E3 RID: 2531
	// (get) Token: 0x06005587 RID: 21895 RVA: 0x00185B84 File Offset: 0x00183D84
	public List<int> AsIntList
	{
		get
		{
			List<string> list = new List<string>(this.Value.Split(new char[]
			{
				','
			}));
			List<int> list2 = new List<int>();
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(int.Parse(list[i]));
			}
			return list2;
		}
	}

	// Token: 0x04004624 RID: 17956
	public string Name;

	// Token: 0x04004625 RID: 17957
	public string Value;
}
