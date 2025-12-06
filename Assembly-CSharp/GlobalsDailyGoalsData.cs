using System;

// Token: 0x02000B2C RID: 2860
public class GlobalsDailyGoalsData
{
	// Token: 0x06005588 RID: 21896 RVA: 0x00185BE0 File Offset: 0x00183DE0
	public GlobalsDailyGoalsData(string name, string value)
	{
		this.Key = name;
		this.Value = value;
		this.Resource = null;
	}

	// Token: 0x06005589 RID: 21897 RVA: 0x00185C08 File Offset: 0x00183E08
	public GlobalsDailyGoalsData(string name, ResourceData resource)
	{
		this.Key = name;
		this.Value = string.Empty;
		this.Resource = resource;
	}

	// Token: 0x170009E4 RID: 2532
	// (get) Token: 0x0600558A RID: 21898 RVA: 0x00185C34 File Offset: 0x00183E34
	// (set) Token: 0x0600558B RID: 21899 RVA: 0x00185C3C File Offset: 0x00183E3C
	public string Key { get; private set; }

	// Token: 0x170009E5 RID: 2533
	// (get) Token: 0x0600558C RID: 21900 RVA: 0x00185C48 File Offset: 0x00183E48
	// (set) Token: 0x0600558D RID: 21901 RVA: 0x00185C50 File Offset: 0x00183E50
	public string Value { get; private set; }

	// Token: 0x170009E6 RID: 2534
	// (get) Token: 0x0600558E RID: 21902 RVA: 0x00185C5C File Offset: 0x00183E5C
	// (set) Token: 0x0600558F RID: 21903 RVA: 0x00185C64 File Offset: 0x00183E64
	public ResourceData Resource { get; private set; }

	// Token: 0x170009E7 RID: 2535
	// (get) Token: 0x06005590 RID: 21904 RVA: 0x00185C70 File Offset: 0x00183E70
	public int AsInt
	{
		get
		{
			return int.Parse(this.Value);
		}
	}
}
