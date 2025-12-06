using System;
using System.Collections.Generic;

// Token: 0x02000B21 RID: 2849
public class GamePlayDragonData
{
	// Token: 0x06005544 RID: 21828 RVA: 0x00184F9C File Offset: 0x0018319C
	public GamePlayDragonData(int id, string name, int startLevel, int hp, int skinId)
	{
		this.Id = id;
		this.Name = name;
		this.StartLevel = startLevel;
		this.EndLevel = startLevel;
		this.DamageTaken = 0;
		this.HP = hp;
		this.DamageDealt = 0;
		this.SkinId = skinId;
		this.LevelUp = false;
		this.EnemiesKilled = new Dictionary<EnemyType, int>();
	}

	// Token: 0x06005545 RID: 21829 RVA: 0x00184FFC File Offset: 0x001831FC
	public void UpdateDamageTaken(int hp, int damage)
	{
		this.HP = hp;
		this.DamageTaken += damage;
	}

	// Token: 0x06005546 RID: 21830 RVA: 0x00185014 File Offset: 0x00183214
	public void UpdateDamageDealt(int damage)
	{
		this.DamageDealt += damage;
	}

	// Token: 0x06005547 RID: 21831 RVA: 0x00185024 File Offset: 0x00183224
	public void UpdateLevel(int level)
	{
		this.EndLevel = level;
		this.LevelUp = (this.StartLevel != this.EndLevel);
	}

	// Token: 0x06005548 RID: 21832 RVA: 0x00185044 File Offset: 0x00183244
	public void EnemyKilled(EnemyType enemyType)
	{
		if (this.EnemiesKilled.ContainsKey(enemyType))
		{
			Dictionary<EnemyType, int> enemiesKilled;
			Dictionary<EnemyType, int> dictionary = enemiesKilled = this.EnemiesKilled;
			int num = enemiesKilled[enemyType];
			dictionary[enemyType] = num + 1;
		}
		else
		{
			this.EnemiesKilled.Add(enemyType, 1);
		}
	}

	// Token: 0x040045DF RID: 17887
	public int Id;

	// Token: 0x040045E0 RID: 17888
	public int StartLevel;

	// Token: 0x040045E1 RID: 17889
	public int EndLevel;

	// Token: 0x040045E2 RID: 17890
	public int DamageTaken;

	// Token: 0x040045E3 RID: 17891
	public int HP;

	// Token: 0x040045E4 RID: 17892
	public int DamageDealt;

	// Token: 0x040045E5 RID: 17893
	public int SkinId;

	// Token: 0x040045E6 RID: 17894
	public bool LevelUp;

	// Token: 0x040045E7 RID: 17895
	public string Name;

	// Token: 0x040045E8 RID: 17896
	public Dictionary<EnemyType, int> EnemiesKilled;
}
