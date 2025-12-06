using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B26 RID: 2854
public class GameplayElementsValues
{
	// Token: 0x06005574 RID: 21876 RVA: 0x00185768 File Offset: 0x00183968
	public GameplayElementsValues(Dictionary<string, GameplayElementsValues.EnemyValues> baseEnemyData, Dictionary<string, GameplayElementsValues.TrapValues> baseTrapData, Dictionary<int, GameplayElementsValues.GameplayBalancingValues> episodesLevelBalancing)
	{
		this._baseEnemyData = baseEnemyData;
		this._baseTrapData = baseTrapData;
		this._episodesLevelBalancing = episodesLevelBalancing;
	}

	// Token: 0x06005575 RID: 21877 RVA: 0x00185788 File Offset: 0x00183988
	public GameplayElementsValues.EnemyValues GetEnemyValues(GAMEMODE gameMode, int level, string enemyIdentifier, string enemyName)
	{
		GameplayElementsValues.GameplayBalancingValues gameplayBalancingValues = null;
		if (gameMode == GAMEMODE.EPISODE)
		{
			if (!this._episodesLevelBalancing.ContainsKey(level))
			{
				this.LogWarning("Could not find balancing values for episodes level: " + level);
			}
			gameplayBalancingValues = this._episodesLevelBalancing[level];
		}
		if (gameplayBalancingValues != null)
		{
			GameplayElementsValues.EnemyValues enemyValues = null;
			if (gameplayBalancingValues.SpecificEnemyData.ContainsKey(enemyIdentifier))
			{
				enemyValues = gameplayBalancingValues.SpecificEnemyData[enemyIdentifier];
			}
			if (gameplayBalancingValues.SpecificEnemyData.ContainsKey(enemyName))
			{
				enemyValues = gameplayBalancingValues.SpecificEnemyData[enemyName];
			}
			if (enemyValues != null)
			{
				return enemyValues;
			}
		}
		if (this._baseEnemyData.ContainsKey(enemyIdentifier))
		{
			GameplayElementsValues.EnemyValues values = this._baseEnemyData[enemyIdentifier];
			GameplayElementsValues.EnemyValues enemyValues2 = new GameplayElementsValues.EnemyValues(values);
			if (gameplayBalancingValues != null)
			{
				enemyValues2.Health = (int)Mathf.Round((float)enemyValues2.Health * gameplayBalancingValues.EnemyHealthMultiplier);
				enemyValues2.Damage = (int)Mathf.Round((float)enemyValues2.Damage * gameplayBalancingValues.EnemyDamageMultiplier);
			}
			return enemyValues2;
		}
		this.LogWarning("Could not find base values for enemy identifier: " + enemyIdentifier);
		return null;
	}

	// Token: 0x06005576 RID: 21878 RVA: 0x001858A8 File Offset: 0x00183AA8
	public GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty GetLevelDifficulty(GAMEMODE gameMode, int level)
	{
		if (gameMode != GAMEMODE.EPISODE)
		{
			return GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.MEDIUM;
		}
		if (!this._episodesLevelBalancing.ContainsKey(level))
		{
			this.LogWarning("Could not find balancing values for episodes level: " + level);
		}
		return this._episodesLevelBalancing[level].Difficulty;
	}

	// Token: 0x06005577 RID: 21879 RVA: 0x00185900 File Offset: 0x00183B00
	public GameplayElementsValues.TrapValues GetTrapValues(GAMEMODE gameMode, int level, string trapIdentifier, string trapName)
	{
		if (!this._baseTrapData.ContainsKey(trapIdentifier))
		{
			this.LogWarning("Could not find base values for trap identifier: " + trapIdentifier);
			return null;
		}
		GameplayElementsValues.TrapValues trapValues = this._baseTrapData[trapIdentifier];
		if (gameMode != GAMEMODE.EPISODE)
		{
			return trapValues;
		}
		if (!this._episodesLevelBalancing.ContainsKey(level))
		{
			this.LogWarning("Could not find balancing values for episodes level: " + level);
			return trapValues;
		}
		GameplayElementsValues.GameplayBalancingValues gameplayBalancingValues = this._episodesLevelBalancing[level];
		GameplayElementsValues.TrapValues trapValues2 = null;
		if (gameplayBalancingValues.SpecificTrapData.ContainsKey(trapIdentifier))
		{
			trapValues2 = gameplayBalancingValues.SpecificTrapData[trapIdentifier];
		}
		if (gameplayBalancingValues.SpecificTrapData.ContainsKey(trapName))
		{
			trapValues2 = gameplayBalancingValues.SpecificTrapData[trapName];
		}
		GameplayElementsValues.TrapValues trapValues3 = new GameplayElementsValues.TrapValues(trapValues);
		if (trapValues2 != null)
		{
			if (trapValues2.Damage >= 0)
			{
				trapValues3.Damage = trapValues2.Damage;
			}
		}
		else
		{
			trapValues3.Damage = (int)Mathf.Round((float)trapValues3.Damage * gameplayBalancingValues.TrapDamageMultiplier);
		}
		return trapValues3;
	}

	// Token: 0x06005578 RID: 21880 RVA: 0x00185A14 File Offset: 0x00183C14
	private void LogWarning(object message)
	{
	}

	// Token: 0x04004613 RID: 17939
	private Dictionary<string, GameplayElementsValues.EnemyValues> _baseEnemyData;

	// Token: 0x04004614 RID: 17940
	private Dictionary<string, GameplayElementsValues.TrapValues> _baseTrapData;

	// Token: 0x04004615 RID: 17941
	private Dictionary<int, GameplayElementsValues.GameplayBalancingValues> _episodesLevelBalancing;

	// Token: 0x02000B27 RID: 2855
	public class EnemyValues
	{
		// Token: 0x06005579 RID: 21881 RVA: 0x00185A18 File Offset: 0x00183C18
		public EnemyValues()
		{
			this.Health = -1;
			this.Damage = -1;
		}

		// Token: 0x0600557A RID: 21882 RVA: 0x00185A30 File Offset: 0x00183C30
		public EnemyValues(int health, int damage)
		{
			this.Health = health;
			this.Damage = damage;
		}

		// Token: 0x0600557B RID: 21883 RVA: 0x00185A48 File Offset: 0x00183C48
		public EnemyValues(GameplayElementsValues.EnemyValues values)
		{
			this.Health = values.Health;
			this.Damage = values.Damage;
		}

		// Token: 0x04004616 RID: 17942
		public int Health;

		// Token: 0x04004617 RID: 17943
		public int Damage;
	}

	// Token: 0x02000B28 RID: 2856
	public class TrapValues
	{
		// Token: 0x0600557C RID: 21884 RVA: 0x00185A68 File Offset: 0x00183C68
		public TrapValues()
		{
			this.Damage = -1;
		}

		// Token: 0x0600557D RID: 21885 RVA: 0x00185A78 File Offset: 0x00183C78
		public TrapValues(int damage)
		{
			this.Damage = damage;
		}

		// Token: 0x0600557E RID: 21886 RVA: 0x00185A88 File Offset: 0x00183C88
		public TrapValues(GameplayElementsValues.TrapValues values)
		{
			this.Damage = values.Damage;
		}

		// Token: 0x04004618 RID: 17944
		public int Damage;
	}

	// Token: 0x02000B29 RID: 2857
	public class GameplayBalancingValues
	{
		// Token: 0x0600557F RID: 21887 RVA: 0x00185A9C File Offset: 0x00183C9C
		public GameplayBalancingValues(float enemyHealth, float enemyDamage, float trapDamage, Dictionary<string, GameplayElementsValues.EnemyValues> specificEnemies, Dictionary<string, GameplayElementsValues.TrapValues> specificTraps, string difficulty)
		{
			this.EnemyHealthMultiplier = enemyHealth;
			this.EnemyDamageMultiplier = enemyDamage;
			this.TrapDamageMultiplier = trapDamage;
			this.SpecificEnemyData = specificEnemies;
			this.SpecificTrapData = specificTraps;
			if (Enum.IsDefined(typeof(GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty), difficulty))
			{
				this.Difficulty = (GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty)((int)Enum.Parse(typeof(GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty), difficulty, true));
			}
			else
			{
				this.Difficulty = GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty.MEDIUM;
			}
		}

		// Token: 0x04004619 RID: 17945
		public float EnemyHealthMultiplier;

		// Token: 0x0400461A RID: 17946
		public float EnemyDamageMultiplier;

		// Token: 0x0400461B RID: 17947
		public float TrapDamageMultiplier;

		// Token: 0x0400461C RID: 17948
		public Dictionary<string, GameplayElementsValues.EnemyValues> SpecificEnemyData;

		// Token: 0x0400461D RID: 17949
		public Dictionary<string, GameplayElementsValues.TrapValues> SpecificTrapData;

		// Token: 0x0400461E RID: 17950
		public GameplayElementsValues.GameplayBalancingValues.GameplayDifficulty Difficulty;

		// Token: 0x02000B2A RID: 2858
		public enum GameplayDifficulty
		{
			// Token: 0x04004620 RID: 17952
			EASY,
			// Token: 0x04004621 RID: 17953
			MEDIUM,
			// Token: 0x04004622 RID: 17954
			HARD,
			// Token: 0x04004623 RID: 17955
			EXPERT
		}
	}
}
