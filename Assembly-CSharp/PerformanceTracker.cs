using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000D69 RID: 3433
public class PerformanceTracker : MonoBehaviour
{
	// Token: 0x06006708 RID: 26376 RVA: 0x001E37BC File Offset: 0x001E19BC
	private void Start()
	{
		base.StartCoroutine(this.FPS());
	}

	// Token: 0x06006709 RID: 26377 RVA: 0x001E37CC File Offset: 0x001E19CC
	private void Update()
	{
		this.accum += Time.timeScale / Time.deltaTime;
		this.frames++;
	}

	// Token: 0x0600670A RID: 26378 RVA: 0x001E3800 File Offset: 0x001E1A00
	private IEnumerator FPS()
	{
		for (;;)
		{
			int fps = (int)(this.accum / (float)this.frames);
			if (fps > 0)
			{
				this.min = Mathf.Min(this.min, fps);
				this.max = Mathf.Max(this.max, fps);
				this.total += fps;
				this.count++;
			}
			this.accum = 0f;
			this.frames = 0;
			yield return new WaitForSeconds(this.frequency);
		}
		yield break;
	}

	// Token: 0x0600670B RID: 26379 RVA: 0x001E381C File Offset: 0x001E1A1C
	public void SendReport()
	{
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			PerformanceTracker.SendReport(levelById.SceneName, (long)levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, this.min, this.max, (this.count <= 0) ? 60 : (this.total / this.count));
			return;
		}
		if (GameData.Instance.GameMode == GAMEMODE.MULTIPLAYER && NetworkGameInfo.IsValid)
		{
			LevelMpData levelMpById = GameData.Instance.GetLevelMpById(NetworkGameInfo.Instance.LevelId);
			if (levelMpById != null)
			{
				PerformanceTracker.SendReport(levelMpById.SceneName, (long)levelMpById.Id, levelMpById.Id, 0, GAMEMODE.MULTIPLAYER.ToString(), string.Empty, this.min, this.max, (this.count <= 0) ? 60 : (this.total / this.count));
				return;
			}
		}
		PerformanceTracker.SendReport(SceneManager.GetActiveScene().name, 0L, 0, 0, string.Empty, string.Empty, this.min, this.max, (this.count <= 0) ? 60 : (this.total / this.count));
	}

	// Token: 0x0600670C RID: 26380 RVA: 0x001E3978 File Offset: 0x001E1B78
	private static void SendReport(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int min, int max, int average)
	{
		EventTrackerHelper.StagePerformance(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, min, max, average);
	}

	// Token: 0x040058EF RID: 22767
	private float frequency = 0.5f;

	// Token: 0x040058F0 RID: 22768
	private float accum;

	// Token: 0x040058F1 RID: 22769
	private int frames;

	// Token: 0x040058F2 RID: 22770
	private int min = 60;

	// Token: 0x040058F3 RID: 22771
	private int max;

	// Token: 0x040058F4 RID: 22772
	private int total;

	// Token: 0x040058F5 RID: 22773
	private int count;
}
