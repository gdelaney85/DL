using System;
using UnityEngine;

// Token: 0x02000AF5 RID: 2805
public class BotData
{
	// Token: 0x060052ED RID: 21229 RVA: 0x0017E824 File Offset: 0x0017CA24
	public BotData(int chance, int minBoosterTime, int maxBoosterTime, int pathNormalChance, int pathBoosterChance, int minLevel, int maxLevel)
	{
		this.Chance = chance;
		this.MinBoosterTime = minBoosterTime;
		this.MaxBoosterTime = maxBoosterTime;
		this.PathNormalChance = pathNormalChance;
		this.PathBoosterChance = pathBoosterChance;
		this.MinLevel = minLevel;
		this.MaxLevel = maxLevel;
	}

	// Token: 0x17000924 RID: 2340
	// (get) Token: 0x060052EE RID: 21230 RVA: 0x0017E86C File Offset: 0x0017CA6C
	// (set) Token: 0x060052EF RID: 21231 RVA: 0x0017E874 File Offset: 0x0017CA74
	public int Chance { get; private set; }

	// Token: 0x17000925 RID: 2341
	// (get) Token: 0x060052F0 RID: 21232 RVA: 0x0017E880 File Offset: 0x0017CA80
	// (set) Token: 0x060052F1 RID: 21233 RVA: 0x0017E888 File Offset: 0x0017CA88
	public int MinBoosterTime { get; private set; }

	// Token: 0x17000926 RID: 2342
	// (get) Token: 0x060052F2 RID: 21234 RVA: 0x0017E894 File Offset: 0x0017CA94
	// (set) Token: 0x060052F3 RID: 21235 RVA: 0x0017E89C File Offset: 0x0017CA9C
	public int MaxBoosterTime { get; private set; }

	// Token: 0x17000927 RID: 2343
	// (get) Token: 0x060052F4 RID: 21236 RVA: 0x0017E8A8 File Offset: 0x0017CAA8
	// (set) Token: 0x060052F5 RID: 21237 RVA: 0x0017E8B0 File Offset: 0x0017CAB0
	public int PathNormalChance { get; private set; }

	// Token: 0x17000928 RID: 2344
	// (get) Token: 0x060052F6 RID: 21238 RVA: 0x0017E8BC File Offset: 0x0017CABC
	// (set) Token: 0x060052F7 RID: 21239 RVA: 0x0017E8C4 File Offset: 0x0017CAC4
	public int PathBoosterChance { get; private set; }

	// Token: 0x17000929 RID: 2345
	// (get) Token: 0x060052F8 RID: 21240 RVA: 0x0017E8D0 File Offset: 0x0017CAD0
	// (set) Token: 0x060052F9 RID: 21241 RVA: 0x0017E8D8 File Offset: 0x0017CAD8
	public int MinLevel { get; private set; }

	// Token: 0x1700092A RID: 2346
	// (get) Token: 0x060052FA RID: 21242 RVA: 0x0017E8E4 File Offset: 0x0017CAE4
	// (set) Token: 0x060052FB RID: 21243 RVA: 0x0017E8EC File Offset: 0x0017CAEC
	public int MaxLevel { get; private set; }

	// Token: 0x060052FC RID: 21244 RVA: 0x0017E8F8 File Offset: 0x0017CAF8
	public int GetRandomPath()
	{
		int num = UnityEngine.Random.Range(0, this.PathNormalChance + this.PathBoosterChance);
		if (num < this.PathNormalChance)
		{
			return 0;
		}
		return 1;
	}
}
