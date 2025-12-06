using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000DC1 RID: 3521
public class TestEpisodeNodes : MonoBehaviour
{
	// Token: 0x06006B8D RID: 27533 RVA: 0x001F9F90 File Offset: 0x001F8190
	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06006B8E RID: 27534 RVA: 0x001F9FA0 File Offset: 0x001F81A0
	private void Start()
	{
		this._episodeLevels = new List<LevelData>();
		foreach (LevelData item in GameData.Instance.LevelsEpisodes.GetAllLevels())
		{
			this._episodeLevels.Add(item);
		}
		this._index = 0;
	}

	// Token: 0x06006B8F RID: 27535 RVA: 0x001FA028 File Offset: 0x001F8228
	private void Update()
	{
		if (!this._waiting)
		{
			switch (this._step)
			{
			case TestEpisodeNodes.TestEpisodeStep.LOAD_LEVEL:
				this.LoadLevel();
				break;
			case TestEpisodeNodes.TestEpisodeStep.LOADING_LEVEL:
				this.LoadingLevel();
				break;
			case TestEpisodeNodes.TestEpisodeStep.LEVEL_STARTED:
				this.LevelStarted();
				break;
			case TestEpisodeNodes.TestEpisodeStep.LEVEL_FINISH:
				this.LevelFinished();
				break;
			case TestEpisodeNodes.TestEpisodeStep.BACK_TO_START:
				this.BackToStart();
				break;
			}
		}
	}

	// Token: 0x06006B90 RID: 27536 RVA: 0x001FA0A4 File Offset: 0x001F82A4
	private void LoadLevel()
	{
		if (this._index < this._episodeLevels.Count)
		{
			LevelData levelData = this._episodeLevels[this._index];
			if (levelData.LevelGameType != LevelData.GameType.REWARD)
			{
				SharedDataDragon.Instance.ShowItemsInSpecificLevel = false;
				ServiceLocator.Instance.SocialPictureReference.ClearTextures();
				string sceneName = levelData.SceneName;
				Debug.Log("Loading Level: " + sceneName);
				ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(sceneName, true);
				this._step = TestEpisodeNodes.TestEpisodeStep.LOADING_LEVEL;
			}
			else
			{
				this._index++;
				this.LoadLevel();
			}
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06006B91 RID: 27537 RVA: 0x001FA158 File Offset: 0x001F8358
	private void LoadingLevel()
	{
		GUIGoals goals = UnityEngine.Object.FindObjectOfType<GUIGoals>();
		if (goals != null)
		{
			this._waiting = true;
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 1f;
			waitForSecondsUpdate.Callback = delegate()
			{
				goals.StartLevel();
				this._step = TestEpisodeNodes.TestEpisodeStep.LEVEL_STARTED;
				this._waiting = false;
			};
		}
	}

	// Token: 0x06006B92 RID: 27538 RVA: 0x001FA1C0 File Offset: 0x001F83C0
	private void LevelStarted()
	{
		if (IGameController.IGCInstance && IGameController.IGCInstance.LevelStarted)
		{
			FinalCoin finalCoin = UnityEngine.Object.FindObjectOfType<FinalCoin>();
			if (finalCoin != null)
			{
				DragonCharacterController dragon = GameController.instance.PlayerControllerProxyRef.GetDragon();
				dragon.transform.position = finalCoin.transform.position + Vector3.up;
				this._step = TestEpisodeNodes.TestEpisodeStep.LEVEL_FINISH;
			}
			RaceGoalZone raceGoalZone = UnityEngine.Object.FindObjectOfType<RaceGoalZone>();
			if (raceGoalZone != null)
			{
				DragonCharacterController dragon2 = GameController.instance.PlayerControllerProxyRef.GetDragon();
				dragon2.transform.position = raceGoalZone.transform.position + Vector3.up;
				this._step = TestEpisodeNodes.TestEpisodeStep.LEVEL_FINISH;
			}
		}
	}

	// Token: 0x06006B93 RID: 27539 RVA: 0x001FA280 File Offset: 0x001F8480
	private void LevelFinished()
	{
		GUILevelWinController guiwin = UnityEngine.Object.FindObjectOfType<GUILevelWinController>();
		if (guiwin != null)
		{
			this._waiting = true;
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 1f;
			waitForSecondsUpdate.Callback = delegate()
			{
				guiwin.Next();
				this._step = TestEpisodeNodes.TestEpisodeStep.BACK_TO_START;
				this._waiting = false;
			};
		}
	}

	// Token: 0x06006B94 RID: 27540 RVA: 0x001FA2E8 File Offset: 0x001F84E8
	private void BackToStart()
	{
		NodeMapController x = UnityEngine.Object.FindObjectOfType<NodeMapController>();
		InitScreenUIController x2 = UnityEngine.Object.FindObjectOfType<InitScreenUIController>();
		if (x != null)
		{
			this.LogicAfterLevelSucceed();
		}
		else if (x2 != null)
		{
			this.LogicAfterLevelSucceed();
		}
	}

	// Token: 0x06006B95 RID: 27541 RVA: 0x001FA32C File Offset: 0x001F852C
	private void LogicAfterLevelSucceed()
	{
		this._index++;
		if (this._index < this._episodeLevels.Count)
		{
			this._waiting = true;
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.5f;
			waitForSecondsUpdate.Callback = delegate()
			{
				this._step = TestEpisodeNodes.TestEpisodeStep.LOAD_LEVEL;
				this._waiting = false;
			};
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04005AAA RID: 23210
	private List<LevelData> _episodeLevels;

	// Token: 0x04005AAB RID: 23211
	private int _index;

	// Token: 0x04005AAC RID: 23212
	private TestEpisodeNodes.TestEpisodeStep _step;

	// Token: 0x04005AAD RID: 23213
	private bool _waiting;

	// Token: 0x02000DC2 RID: 3522
	private enum TestEpisodeStep
	{
		// Token: 0x04005AAF RID: 23215
		LOAD_LEVEL,
		// Token: 0x04005AB0 RID: 23216
		LOADING_LEVEL,
		// Token: 0x04005AB1 RID: 23217
		LEVEL_STARTED,
		// Token: 0x04005AB2 RID: 23218
		LEVEL_FINISH,
		// Token: 0x04005AB3 RID: 23219
		BACK_TO_START
	}
}
