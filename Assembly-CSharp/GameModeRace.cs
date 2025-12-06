using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000914 RID: 2324
public class GameModeRace : IGameMode
{
	// Token: 0x17000868 RID: 2152
	// (get) Token: 0x060041D3 RID: 16851 RVA: 0x0011FB2C File Offset: 0x0011DD2C
	// (set) Token: 0x060041D4 RID: 16852 RVA: 0x0011FB34 File Offset: 0x0011DD34
	public float DistanceBetweenDragons { get; set; }

	// Token: 0x060041D5 RID: 16853 RVA: 0x0011FB40 File Offset: 0x0011DD40
	public override void PrepareLevel()
	{
		base.PrepareLevel();
		base.CanContinue = false;
		this.SpawnBot();
		this.SpawnEndLevelItem();
	}

	// Token: 0x060041D6 RID: 16854 RVA: 0x0011FB5C File Offset: 0x0011DD5C
	public override void UpdateGUI()
	{
		Vector3 vector = this.checkPoints.transform.GetChild(this.checkPointPlayer).InverseTransformPoint(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
		Vector3 vector2 = this.checkPoints.transform.GetChild(this.checkPointPlayer).InverseTransformPoint(GameController.instance.PlayerControllerProxyBotRef.GetDragon().transform.position);
		if (this._isPlayerFirst != (this.checkPointPlayer > this.checkPointBot || (this.checkPointPlayer == this.checkPointBot && vector.z >= vector2.z)))
		{
			this._isPlayerFirst = !this._isPlayerFirst;
			this.GUI.SetRacePosition(this._isPlayerFirst);
		}
		float num = (!this._isPlayerFirst) ? -1f : 1f;
		this.DistanceBetweenDragons = Mathf.Floor(Vector3.Distance(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, GameController.instance.PlayerControllerProxyBotRef.GetDragon().transform.position)) * num;
		this.GUI.SetRaceMetersDistance(this.DistanceBetweenDragons);
		this.GUI.SetCoins(GameController.instance.GetCoins());
	}

	// Token: 0x060041D7 RID: 16855 RVA: 0x0011FCC0 File Offset: 0x0011DEC0
	public override void GameStarts()
	{
		base.GameStarts();
		this.checkPoints = GameObject.FindGameObjectWithTag("CheckPoints");
		if (this.checkPoints == null)
		{
			this.checkPoints = GameObject.FindGameObjectWithTag("TriggersCamera");
		}
		if (this.checkPoints == null)
		{
			Debug.LogError("Faltan asignar los checkPoints con su Tag CheckPoints o TriggersCamera");
		}
	}

	// Token: 0x060041D8 RID: 16856 RVA: 0x0011FD20 File Offset: 0x0011DF20
	public override void GameLose(bool diePlayer)
	{
		if (diePlayer)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetLifePlayer().Dead = true;
		}
		GameController.instance.PlayerControllerProxyBotRef.GetDragon().DragonInputsController.IgnoreInput = true;
		base.GameLose(diePlayer);
	}

	// Token: 0x060041D9 RID: 16857 RVA: 0x0011FD70 File Offset: 0x0011DF70
	public override IGameMode.GameModeType GetGameMode()
	{
		return IGameMode.GameModeType.RACE;
	}

	// Token: 0x060041DA RID: 16858 RVA: 0x0011FD74 File Offset: 0x0011DF74
	public override string GetTextLoseGUI()
	{
		return "tid_grinding_fail_race_message";
	}

	// Token: 0x060041DB RID: 16859 RVA: 0x0011FD7C File Offset: 0x0011DF7C
	private void SpawnBot()
	{
		GameObject gameObject = GameObject.Find("SpawnBotPoint");
		if (gameObject)
		{
			this.SetupDragon(gameObject.GetComponent<SpawnBotInfo>());
			DragonData dragonById = GameData.Instance.GetDragonById(this.botDragonId);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(dragonById.PrefabName)) as GameObject;
			gameObject2.transform.position = gameObject.transform.position;
			gameObject2.transform.rotation = gameObject.transform.rotation;
			GameController.instance.PlayerControllerProxyBotRef = new ProxyPlayer(gameObject2.GetComponent<DragonCharacterController>());
			GameController.instance.PlayerControllerProxyBotRef.GetDragon().IsBot = true;
			GameController.instance.PlayerControllerProxyBotRef.GetDragon().DragonInputsController.IgnoreInput = true;
			GameController.instance.ProxyPlayers.Add(GameController.instance.PlayerControllerProxyBotRef);
			SkinEffect component = gameObject2.GetComponent<SkinEffect>();
			component.ApplySkin(this.botDragonId, this.botDragonSkinId, 1);
			gameObject2.tag = "PlayerBot";
		}
	}

	// Token: 0x060041DC RID: 16860 RVA: 0x0011FE80 File Offset: 0x0011E080
	private void SetupDragon(SpawnBotInfo spawnBotInfo)
	{
		DragonPrefabReferenceHelper.SetupDefaultDragon(ref this.botDragonId, ref this.botDragonSkinId);
		if (spawnBotInfo != null)
		{
			this.botDragonId = spawnBotInfo.DragonPrefabId;
			this.botDragonSkinId = spawnBotInfo.SkinId;
			DragonPrefabReferenceHelper.SetupDragonAndSkin(ref this.botDragonId, ref this.botDragonSkinId);
		}
	}

	// Token: 0x060041DD RID: 16861 RVA: 0x0011FED4 File Offset: 0x0011E0D4
	private void SpawnEndLevelItem()
	{
		GameObject gameObject = GameObject.Find("SpawnEndLevel");
		if (gameObject)
		{
			UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("RaceGoalZone", ResourcesFolderPathHelper.GAME_MODES)), gameObject.transform.position, Quaternion.identity);
		}
	}

	// Token: 0x060041DE RID: 16862 RVA: 0x0011FF24 File Offset: 0x0011E124
	public override void PlayLevelMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
		base.PlayLevelMusic();
	}

	// Token: 0x04003454 RID: 13396
	private bool _isPlayerFirst = true;

	// Token: 0x04003455 RID: 13397
	private GameObject checkPoints;

	// Token: 0x04003456 RID: 13398
	public int checkPointPlayer;

	// Token: 0x04003457 RID: 13399
	public int checkPointBot;

	// Token: 0x04003458 RID: 13400
	public int botDragonId;

	// Token: 0x04003459 RID: 13401
	public int botDragonSkinId;
}
