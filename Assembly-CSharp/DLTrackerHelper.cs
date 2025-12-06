using System;
using System.Collections.Generic;

// Token: 0x02000D6B RID: 3435
public static class DLTrackerHelper
{
	// Token: 0x0600676B RID: 26475 RVA: 0x001E4AD8 File Offset: 0x001E2CD8
	public static void StageCompletedDragons(Dictionary<int, GamePlayDragonData> dragons)
	{
		string stageId = string.Empty;
		long stageUniqueId = -1L;
		int stageNodeId = -1;
		int stageEpisodeId = -1;
		string stageType = string.Empty;
		string stageSubType = string.Empty;
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			stageId = levelById.Name;
			stageUniqueId = (long)levelById.Id;
			stageNodeId = levelById.NodeId;
			stageEpisodeId = levelById.lvlworld;
			stageType = GameData.Instance.GameModeString;
			stageSubType = levelById.CampaignId;
		}
		foreach (KeyValuePair<int, GamePlayDragonData> keyValuePair in dragons)
		{
			DLTrackerHelper.StageCompletedDragon(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, keyValuePair.Value);
			DLTrackerHelper.StageCompletedEnemies(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, keyValuePair.Value.Id, keyValuePair.Value.SkinId, keyValuePair.Value.EnemiesKilled);
		}
	}

	// Token: 0x0600676C RID: 26476 RVA: 0x001E4BE8 File Offset: 0x001E2DE8
	private static void StageCompletedDragon(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, GamePlayDragonData dragon)
	{
		EventTrackerHelper.DragonStageCompleted(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragon.Id, dragon.Name, dragon.StartLevel, dragon.EndLevel, dragon.LevelUp, dragon.SkinId, dragon.DamageTaken, dragon.HP, dragon.DamageDealt);
	}

	// Token: 0x0600676D RID: 26477 RVA: 0x001E4C44 File Offset: 0x001E2E44
	private static void StageCompletedEnemies(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int dragonId, int skinId, Dictionary<EnemyType, int> enemies)
	{
		foreach (KeyValuePair<EnemyType, int> keyValuePair in enemies)
		{
			DLTrackerHelper.StageCompletedEnemy(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragonId, skinId, keyValuePair.Key, keyValuePair.Value);
		}
	}

	// Token: 0x0600676E RID: 26478 RVA: 0x001E4CC0 File Offset: 0x001E2EC0
	private static void StageCompletedEnemy(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int dragonId, int skinId, EnemyType enemyType, int amount)
	{
		EventTrackerHelper.EnemyStageCompleted(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, dragonId, skinId, enemyType.ToString(), amount);
	}
}
