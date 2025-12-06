using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000B14 RID: 2836
public class EndLevelInfo
{
	// Token: 0x170009A8 RID: 2472
	// (get) Token: 0x060053FC RID: 21500 RVA: 0x001804EC File Offset: 0x0017E6EC
	// (set) Token: 0x060053FB RID: 21499 RVA: 0x001804E4 File Offset: 0x0017E6E4
	public static EndLevelInfo Instance
	{
		get
		{
			if (EndLevelInfo._instance == null)
			{
				EndLevelInfo._instance = new EndLevelInfo();
			}
			return EndLevelInfo._instance;
		}
		set
		{
			EndLevelInfo._instance = value;
		}
	}

	// Token: 0x170009A9 RID: 2473
	// (get) Token: 0x060053FD RID: 21501 RVA: 0x00180508 File Offset: 0x0017E708
	public Dictionary<int, GamePlayDragonData> UsedDragonIDs
	{
		get
		{
			return this.usedDragonIDs;
		}
	}

	// Token: 0x170009AA RID: 2474
	// (get) Token: 0x060053FE RID: 21502 RVA: 0x00180510 File Offset: 0x0017E710
	public GamePlayExperienceController GamePlayeExperienceController
	{
		get
		{
			return this.gpec;
		}
	}

	// Token: 0x060053FF RID: 21503 RVA: 0x00180518 File Offset: 0x0017E718
	public void Init(GameController gc)
	{
		this.usedDragonIDs = gc.GetUsedDragons();
		this.gpec = gc.GamePlayExperienceController;
		this.GameMode = gc.GameMode;
		this.Coins = gc.GetCoins();
		this.ItemsCollected = this.GameMode.GetItemsCollected();
		this.TimeLevel = gc.GetTime();
		this.collectedItemsGenericCatched = gc.collectedItemsGenericCatched;
		this.collectedItemsCatched = gc.collectedItemsCatched;
		this.DragonsUsed = gc.GetUsedDragonsCount();
		this.SkinsUsed = gc._skinsUsed;
		this.EnemyKilled = gc._enemyKilledCounter;
		this.EnemyDamageAmount = gc._enemyDamageAmount;
		this.ItemPicked = gc._itemPickedCounter;
		this.ItempPotionHpPicked = gc._itemPickedPotionHpCounter;
		this.NumberOfItemsUsed = gc.NumberOfItemsUsed;
		this.PiecesLost = gc._piecesLostCounter;
		this.CurrentLife = gc.CurrentLife;
		this.LifePicked = gc._lifePickedCounter;
		this.CollectedBrick = gc.collectedBrick;
		this.lastScene = SceneManager.GetActiveScene().name;
		this.MultiplayerRacePosition = ((!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(gc.PlayerControllerProxyRef.GetDragon().playerID) : 0);
		this.GenerateEndTexture();
	}

	// Token: 0x06005400 RID: 21504 RVA: 0x00180664 File Offset: 0x0017E864
	private void UpdateQueueMaterial(Renderer[] arrend, int idQueue)
	{
		foreach (Renderer renderer in arrend)
		{
			for (int j = 0; j < renderer.sharedMaterials.Length; j++)
			{
				Material material = renderer.sharedMaterials[j];
				if (material != null && material.shader != null && material.shader.name.Contains("Custom/Diffuse Vertex Color"))
				{
					renderer.sharedMaterials[j].renderQueue = idQueue;
				}
			}
		}
	}

	// Token: 0x06005401 RID: 21505 RVA: 0x001806F8 File Offset: 0x0017E8F8
	public void GenerateEndTexture()
	{
		float num = RenderData.GetSettingUpdownSampleFactor();
		if (num == 0f)
		{
			num = 1f;
		}
		EndLevelInfo.s_backGround = new RenderTexture((int)((float)Screen.width * num), (int)((float)Screen.height * num), 16);
		Renderer[] arrend = (Renderer[])Resources.FindObjectsOfTypeAll(typeof(Renderer));
		int num2 = 3000;
		this.UpdateQueueMaterial(arrend, num2 - 1);
		foreach (Camera camera in Camera.allCameras)
		{
			if (!camera.name.Contains("GUILevel") && camera.name != "UI")
			{
				camera.targetTexture = EndLevelInfo.s_backGround;
				camera.Render();
				camera.targetTexture = null;
			}
		}
		this.UpdateQueueMaterial(arrend, -1);
	}

	// Token: 0x06005402 RID: 21506 RVA: 0x001807D8 File Offset: 0x0017E9D8
	private bool GenerateTextureShotPhoto(int width, int height, ref Texture2D screenShotPhoto)
	{
		Rect source = new Rect(0f, 0f, (float)width, (float)height);
		screenShotPhoto = new Texture2D(width, height, TextureFormat.RGB24, false);
		if (screenShotPhoto != null)
		{
			RenderTexture.active = EndLevelInfo.s_backGround;
			screenShotPhoto.ReadPixels(source, 0, 0);
			screenShotPhoto.Apply();
			EndLevelInfo.s_backGround.Destroy();
			EndLevelInfo.s_backGround = null;
			RenderTexture.active = null;
		}
		return screenShotPhoto != null;
	}

	// Token: 0x06005403 RID: 21507 RVA: 0x0018084C File Offset: 0x0017EA4C
	public Texture GetEndTexture(bool forceLoad = false)
	{
		Texture result;
		if (forceLoad || EndLevelInfo.s_backGround == null)
		{
			result = EndLevelInfo.s_backGround;
			EndLevelInfo.s_backGround = null;
			return result;
		}
		Texture2D result2 = null;
		if (this.GenerateTextureShotPhoto(EndLevelInfo.s_backGround.width, EndLevelInfo.s_backGround.height, ref result2))
		{
			return result2;
		}
		result = EndLevelInfo.s_backGround;
		EndLevelInfo.s_backGround = null;
		return result;
	}

	// Token: 0x06005404 RID: 21508 RVA: 0x001808B4 File Offset: 0x0017EAB4
	public bool ApplyXpToDragons(int dragonId)
	{
		bool result = this.gpec.ApplyXpToDragons(dragonId);
		if (this.usedDragonIDs.ContainsKey(dragonId))
		{
			this.usedDragonIDs[dragonId].UpdateLevel(UserState.Instance.GetDragonLevel(dragonId));
		}
		return result;
	}

	// Token: 0x04004452 RID: 17490
	private static EndLevelInfo _instance;

	// Token: 0x04004453 RID: 17491
	private Dictionary<int, GamePlayDragonData> usedDragonIDs = new Dictionary<int, GamePlayDragonData>();

	// Token: 0x04004454 RID: 17492
	private GamePlayExperienceController gpec;

	// Token: 0x04004455 RID: 17493
	public bool LevelCompleted;

	// Token: 0x04004456 RID: 17494
	public Dictionary<int, List<int>> collectedItemsCatched = new Dictionary<int, List<int>>();

	// Token: 0x04004457 RID: 17495
	public Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>> collectedItemsGenericCatched = new Dictionary<GameResourcesManager.ResourceType, List<ItemCollected>>();

	// Token: 0x04004458 RID: 17496
	public IGameMode GameMode;

	// Token: 0x04004459 RID: 17497
	public int Coins;

	// Token: 0x0400445A RID: 17498
	public int ItemsCollected;

	// Token: 0x0400445B RID: 17499
	public float TimeLevel;

	// Token: 0x0400445C RID: 17500
	public int DragonsUsed;

	// Token: 0x0400445D RID: 17501
	public int SkinsUsed;

	// Token: 0x0400445E RID: 17502
	public int EnemyKilled;

	// Token: 0x0400445F RID: 17503
	public int EnemyDamageAmount;

	// Token: 0x04004460 RID: 17504
	public int ItemPicked;

	// Token: 0x04004461 RID: 17505
	public int ItempPotionHpPicked;

	// Token: 0x04004462 RID: 17506
	public int NumberOfItemsUsed;

	// Token: 0x04004463 RID: 17507
	public int PiecesLost;

	// Token: 0x04004464 RID: 17508
	public int CurrentLife;

	// Token: 0x04004465 RID: 17509
	public int LifePicked;

	// Token: 0x04004466 RID: 17510
	public Dictionary<int, int> CollectedBrick;

	// Token: 0x04004467 RID: 17511
	public string lastScene;

	// Token: 0x04004468 RID: 17512
	public int MultiplayerRacePosition;

	// Token: 0x04004469 RID: 17513
	private static RenderTexture s_backGround;
}
