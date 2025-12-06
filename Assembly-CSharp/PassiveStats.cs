using System;

// Token: 0x02000B09 RID: 2825
public class PassiveStats
{
	// Token: 0x06005398 RID: 21400 RVA: 0x0017FC2C File Offset: 0x0017DE2C
	public PassiveStats(float health, float attackDMG)
	{
		this.Health = health;
		this.AttackDMG = attackDMG;
	}

	// Token: 0x17000967 RID: 2407
	// (get) Token: 0x0600539A RID: 21402 RVA: 0x0017FC50 File Offset: 0x0017DE50
	// (set) Token: 0x06005399 RID: 21401 RVA: 0x0017FC44 File Offset: 0x0017DE44
	public float Health { get; private set; }

	// Token: 0x17000968 RID: 2408
	// (get) Token: 0x0600539C RID: 21404 RVA: 0x0017FC64 File Offset: 0x0017DE64
	// (set) Token: 0x0600539B RID: 21403 RVA: 0x0017FC58 File Offset: 0x0017DE58
	public float AttackDMG { get; private set; }

	// Token: 0x0600539D RID: 21405 RVA: 0x0017FC6C File Offset: 0x0017DE6C
	public float GetStat(STATS_DRAGON stat)
	{
		float result = 0f;
		if (stat != STATS_DRAGON.HEALTH)
		{
			if (stat == STATS_DRAGON.ATTACK_DMG)
			{
				result = this.AttackDMG;
			}
		}
		else
		{
			result = this.Health;
		}
		return result;
	}
}
