using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x02000C0F RID: 3087
public class NetworkLobbyMatchmaking : MonoBehaviour
{
	// Token: 0x1400009A RID: 154
	// (add) Token: 0x06005C51 RID: 23633 RVA: 0x001A44E8 File Offset: 0x001A26E8
	// (remove) Token: 0x06005C52 RID: 23634 RVA: 0x001A4504 File Offset: 0x001A2704
	public event Function SetLevelImageDelegate;

	// Token: 0x1400009B RID: 155
	// (add) Token: 0x06005C53 RID: 23635 RVA: 0x001A4520 File Offset: 0x001A2720
	// (remove) Token: 0x06005C54 RID: 23636 RVA: 0x001A453C File Offset: 0x001A273C
	public event FunctionDragonParam ChangeDragonDelegate;

	// Token: 0x1400009C RID: 156
	// (add) Token: 0x06005C55 RID: 23637 RVA: 0x001A4558 File Offset: 0x001A2758
	// (remove) Token: 0x06005C56 RID: 23638 RVA: 0x001A4574 File Offset: 0x001A2774
	public event Function1param SetDragonWaitingDelegate;

	// Token: 0x1400009D RID: 157
	// (add) Token: 0x06005C57 RID: 23639 RVA: 0x001A4590 File Offset: 0x001A2790
	// (remove) Token: 0x06005C58 RID: 23640 RVA: 0x001A45AC File Offset: 0x001A27AC
	public event FunctionStringBool SetPlayerInvitedDelegate;

	// Token: 0x06005C59 RID: 23641 RVA: 0x001A45C8 File Offset: 0x001A27C8
	public string GetPlayerIDGivenPID(int photonID)
	{
		return this._momentPlayers[photonID].customProperties["PLAYERID"].ToString();
	}

	// Token: 0x06005C5A RID: 23642 RVA: 0x001A45E8 File Offset: 0x001A27E8
	private void SetPlayerInvited(string id, bool value)
	{
		if (this.SetPlayerInvitedDelegate != null)
		{
			this.SetPlayerInvitedDelegate(id, value);
		}
	}

	// Token: 0x06005C5B RID: 23643 RVA: 0x001A4604 File Offset: 0x001A2804
	private void SetDragonWaiting(int id)
	{
		if (this.SetDragonWaitingDelegate != null)
		{
			this.SetDragonWaitingDelegate(id);
		}
	}

	// Token: 0x06005C5C RID: 23644 RVA: 0x001A4620 File Offset: 0x001A2820
	private void ChangeDragon(int id, int dragonID, int skinID, string name, int level, PhotonPlayer player)
	{
		if (this.ChangeDragonDelegate != null)
		{
			this.ChangeDragonDelegate(id, dragonID, skinID, name, level, player);
		}
	}

	// Token: 0x06005C5D RID: 23645 RVA: 0x001A4644 File Offset: 0x001A2844
	private void SetLevelImage()
	{
		if (this.SetLevelImageDelegate != null)
		{
			this.SetLevelImageDelegate();
		}
	}

	// Token: 0x17000B14 RID: 2836
	// (get) Token: 0x06005C5E RID: 23646 RVA: 0x001A465C File Offset: 0x001A285C
	public bool HasJoinedRoom
	{
		get
		{
			return this._joinedRoom;
		}
	}

	// Token: 0x17000B15 RID: 2837
	// (get) Token: 0x06005C5F RID: 23647 RVA: 0x001A4664 File Offset: 0x001A2864
	public bool HasStarted
	{
		get
		{
			return this._starting;
		}
	}

	// Token: 0x17000B16 RID: 2838
	// (get) Token: 0x06005C60 RID: 23648 RVA: 0x001A466C File Offset: 0x001A286C
	public bool PopupShown
	{
		get
		{
			return this._popupShown;
		}
	}

	// Token: 0x17000B17 RID: 2839
	// (get) Token: 0x06005C61 RID: 23649 RVA: 0x001A4674 File Offset: 0x001A2874
	public int Level
	{
		get
		{
			return this._level;
		}
	}

	// Token: 0x06005C62 RID: 23650 RVA: 0x001A467C File Offset: 0x001A287C
	private void OnApplicationPause(bool status)
	{
		this._starting = false;
		PhotonNetwork.Disconnect();
	}

	// Token: 0x06005C63 RID: 23651 RVA: 0x001A468C File Offset: 0x001A288C
	public void Init()
	{
		PhotonNetwork.automaticallySyncScene = true;
		PhotonNetwork.autoJoinLobby = false;
		string asString = GameData.Instance.GetMultiplayerGlobalByKey("game_version").AsString;
		PhotonNetwork.ConnectUsingSettings(asString);
		this._starting = false;
		this._players = new PhotonPlayer[4];
		this._momentPlayers = new PhotonPlayer[4];
		this._dragonsInfo = new DragonInfo[4];
		for (int i = 0; i < this._dragonsInfo.Length; i++)
		{
			this._dragonsInfo[i] = new DragonInfo();
		}
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Combine(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(this.OnEventHandler));
		NetworkGameInfo.Instance.Init();
		this.Inited = false;
	}

	// Token: 0x06005C64 RID: 23652 RVA: 0x001A4744 File Offset: 0x001A2944
	private MPCategory GetOfflineCategory()
	{
		return MPCategory.BRONZE;
	}

	// Token: 0x06005C65 RID: 23653 RVA: 0x001A4754 File Offset: 0x001A2954
	public void OfflineInit()
	{
		PhotonNetwork.automaticallySyncScene = true;
		PhotonNetwork.autoJoinLobby = false;
		this._players = new PhotonPlayer[4];
		this._momentPlayers = new PhotonPlayer[4];
		this._dragonsInfo = new DragonInfo[4];
		for (int i = 0; i < this._dragonsInfo.Length; i++)
		{
			this._dragonsInfo[i] = new DragonInfo();
		}
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Combine(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(this.OnEventHandler));
		NetworkGameInfo.Instance.Init();
		this.AddPlayerToPlayersList(PhotonNetwork.player);
		this.AddBot("UNO");
		this.AddBot("DOS");
		this.AddBot("TRES");
		Debug.Log("NUM PLAYERS " + this._players.Length);
		MatchInfo matchInfo = default(MatchInfo);
		matchInfo.Category = this.GetOfflineCategory();
		matchInfo.Dragons = new int[4];
		matchInfo.Skins = new int[4];
		matchInfo.Names = new string[4];
		matchInfo.IsBot = new bool[4];
		matchInfo.PlayerIds = new long[4];
		matchInfo.DragonLevels = new int[4];
		NetworkGameInfo.Instance.Players = this._players;
		NetworkGameInfo.Instance.NameByID.Clear();
		NetworkGameInfo.Instance.BackendByID.Clear();
		for (int j = 0; j < 4; j++)
		{
			if (this._players[j] != null)
			{
				int num = (int)this._players[j].customProperties["DRAGON_ID"];
				int num2 = (int)this._players[j].customProperties["DRAGON_SKIN"];
				int num3 = (int)this._players[j].customProperties["DRAGON_LEVEL"];
				matchInfo.Dragons[j] = num;
				matchInfo.Skins[j] = num2;
				matchInfo.Names[j] = this._players[j].name;
				matchInfo.IsBot[j] = false;
				matchInfo.PlayerIds[j] = long.Parse(this._players[j].customProperties["PLAYERID"].ToString());
				matchInfo.DragonLevels[j] = num3;
				NetworkGameInfo.Instance.NameByID.Add(j, matchInfo.Names[j]);
				NetworkGameInfo.Instance.BackendByID.Add(j, matchInfo.PlayerIds[j]);
			}
			else
			{
				BotData randomBotData = GameData.Instance.GetRandomBotData(matchInfo.Category);
				this._dragonsInfo[j].dragonID = UnityEngine.Random.Range(0, GameData.Instance.GetAvailableDragonCount());
				this._dragonsInfo[j].skinID = UnityEngine.Random.Range(0, GameData.Instance.GetDragonSkinsByDragonId(this._dragonsInfo[j].dragonID).Count);
				this._dragonsInfo[j].playerName = NamesPool.GetRandomName();
				this._dragonsInfo[j].botData = randomBotData;
				this._dragonsInfo[j].dragonLevel = UnityEngine.Random.Range(randomBotData.MinLevel, randomBotData.MaxLevel);
				this.ChangeDragon(j, this._dragonsInfo[j].dragonID, this._dragonsInfo[j].skinID, this._dragonsInfo[j].playerName, this._dragonsInfo[j].dragonLevel, null);
				matchInfo.Dragons[j] = this._dragonsInfo[j].dragonID;
				matchInfo.Skins[j] = this._dragonsInfo[j].skinID;
				matchInfo.Names[j] = this._dragonsInfo[j].playerName;
				matchInfo.IsBot[j] = true;
				matchInfo.PlayerIds[j] = -1L;
				matchInfo.DragonLevels[j] = this._dragonsInfo[j].dragonLevel;
				NetworkGameInfo.Instance.NameByID.Add(j, matchInfo.Names[j]);
				NetworkGameInfo.Instance.BackendByID.Add(j, matchInfo.PlayerIds[j]);
				NetworkGameInfo.Instance.SetPlayerAsBot(j, true, randomBotData);
			}
		}
		NetworkGameInfo.Instance.SetupDragons(matchInfo.Dragons, matchInfo.Skins, matchInfo.DragonLevels);
		NetworkGameInfo.Instance.SetCategory(matchInfo.Category);
	}

	// Token: 0x06005C66 RID: 23654 RVA: 0x001A4B8C File Offset: 0x001A2D8C
	public void OfflinePrepareToStart()
	{
		this._starting = true;
	}

	// Token: 0x06005C67 RID: 23655 RVA: 0x001A4B98 File Offset: 0x001A2D98
	public void MakeRoomVisible()
	{
		if (PhotonNetwork.isMasterClient && PhotonNetwork.inRoom)
		{
			PhotonNetwork.room.visible = true;
		}
	}

	// Token: 0x06005C68 RID: 23656 RVA: 0x001A4BBC File Offset: 0x001A2DBC
	public void SetInitStartTime()
	{
		if (!PhotonNetwork.isMasterClient)
		{
			return;
		}
		this.MakeRoomVisible();
		ServiceLocator.Instance.SocialPictureReference.ClearTextures();
		PhotonNetwork.RaiseEvent(3, (float)PhotonNetwork.time, true, RaiseEventOptions.Default);
		this.OnEventHandler(3, (float)PhotonNetwork.time, 0);
		PhotonNetwork.LoadLevel("MultiplayerLobbyMatchmaking4Players");
	}

	// Token: 0x06005C69 RID: 23657 RVA: 0x001A4C20 File Offset: 0x001A2E20
	private void RoomInfoHandler(object content)
	{
		float[] array = (float[])content;
		NetworkGameInfo.Instance.RoomCreatedTime = array[0];
		this._level = (int)array[1];
		this.SetLevelImage();
		if (!this.HasStarted)
		{
			this.CheckPlayersInRoom();
		}
	}

	// Token: 0x06005C6A RID: 23658 RVA: 0x001A4C64 File Offset: 0x001A2E64
	private void DragonsSetHandler(object content)
	{
		NetworkGameInfo.Instance.Players = this._players;
		NetworkGameInfo.Instance.NameByID.Clear();
		NetworkGameInfo.Instance.BackendByID.Clear();
		MatchInfo matchInfo = (MatchInfo)content;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		for (int i = 0; i < 4; i++)
		{
			list.Add(matchInfo.Dragons[i]);
			list2.Add(matchInfo.Skins[i]);
			list3.Add(matchInfo.DragonLevels[i]);
			if (this._players[i] == null)
			{
				this.ChangeDragon(i, list[i], list2[i], matchInfo.Names[i], list3[i], null);
				NetworkGameInfo.Instance.NameByID.Add(i, matchInfo.Names[i]);
				NetworkGameInfo.Instance.SetPlayerAsBot(i, matchInfo.IsBot[i], null);
				NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
			}
			else
			{
				NetworkGameInfo.Instance.NameByID.Add(i, this._players[i].name);
				NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
			}
		}
		this._level = matchInfo.Level;
		NetworkGameInfo.Instance.LoadLevelTime = (float)matchInfo.LoadLevelTime;
		NetworkGameInfo.Instance.LevelId = matchInfo.Level;
		NetworkGameInfo.Instance.SetupDragons(list.ToArray(), list2.ToArray(), list3.ToArray());
		NetworkGameInfo.Instance.SetCategory(matchInfo.Category);
		this.SetLevelImage();
		this._starting = true;
		UIController.Instance.ShowSpin("Loading", 0, null);
	}

	// Token: 0x06005C6B RID: 23659 RVA: 0x001A4E40 File Offset: 0x001A3040
	private void EnterNetworkLobbyHandler(object content)
	{
		NetworkGameInfo.Instance.RoomCreatedTime = (float)content;
	}

	// Token: 0x06005C6C RID: 23660 RVA: 0x001A4E54 File Offset: 0x001A3054
	private void OnEventHandler(byte eventCode, object content, int sender)
	{
		if (eventCode == 1)
		{
			this.RoomInfoHandler(content);
		}
		else if (eventCode == 2)
		{
			this.DragonsSetHandler(content);
		}
		else if (eventCode == 3)
		{
			this.EnterNetworkLobbyHandler(content);
		}
	}

	// Token: 0x06005C6D RID: 23661 RVA: 0x001A4E98 File Offset: 0x001A3098
	private void JoinGame()
	{
		if (GameData.Instance.GetMultiplayerGlobalByKey("league_matchmaking").AsBool)
		{
			TypedLobby typedLobby = new TypedLobby("DLLobby", LobbyType.SqlLobby);
			string sqlLobbyFilter = string.Format("{0} = {1}", "C0", UserState.Instance.CurrentTournamentCategory);
			PhotonNetwork.JoinRandomRoom(null, 4, MatchmakingMode.FillRoom, typedLobby, sqlLobbyFilter, null);
		}
		else
		{
			PhotonNetwork.JoinRandomRoom();
		}
	}

	// Token: 0x06005C6E RID: 23662 RVA: 0x001A4F00 File Offset: 0x001A3100
	private void CreateRoom()
	{
		string toRoom = string.Concat(new object[]
		{
			"Room_",
			HttpConnectionManager.Instance.UserId,
			"_",
			TimeEx.GetTimeStamp()
		});
		this._toRoom = toRoom;
		NetworkLobbyMatchmaking.PreviousNameRoom = this._toRoom;
		this._level = GameData.Instance.GetLevelMultiplayerId(UserState.Instance.CurrentTournamentCategory);
		RoomOptions roomOptions = new RoomOptions();
		roomOptions.isOpen = true;
		roomOptions.maxPlayers = 4;
		roomOptions.customRoomProperties = new ExitGames.Client.Photon.Hashtable
		{
			{
				"C0",
				UserState.Instance.CurrentTournamentCategory
			}
		};
		roomOptions.customRoomPropertiesForLobby = new string[]
		{
			"C0"
		};
		TypedLobby typedLobby = new TypedLobby("DLLobby", LobbyType.SqlLobby);
		PhotonNetwork.CreateRoom(this._toRoom, roomOptions, typedLobby);
	}

	// Token: 0x06005C6F RID: 23663 RVA: 0x001A4FE0 File Offset: 0x001A31E0
	public void AddBot(string name)
	{
		int i;
		for (i = 0; i < this._players.Length; i++)
		{
			if (this._players[i] == null && this._dragonsInfo[i].playerName == string.Empty)
			{
				break;
			}
		}
		if (i >= this._players.Length)
		{
			return;
		}
		this._dragonsInfo[i].dragonID = UnityEngine.Random.Range(0, GameData.Instance.GetAvailableDragonCount());
		this._dragonsInfo[i].skinID = UnityEngine.Random.Range(0, GameData.Instance.GetDragonSkinsByDragonId(this._dragonsInfo[i].dragonID).Count);
		this._dragonsInfo[i].playerName = name;
		this.ChangeDragon(i, this._dragonsInfo[i].dragonID, this._dragonsInfo[i].skinID, this._dragonsInfo[i].playerName, this._dragonsInfo[i].dragonLevel, null);
	}

	// Token: 0x06005C70 RID: 23664 RVA: 0x001A50DC File Offset: 0x001A32DC
	public void PrepareToStart()
	{
		this._starting = true;
		MatchInfo matchInfo = default(MatchInfo);
		matchInfo.Category = (MPCategory)UserState.Instance.CurrentTournamentCategory;
		matchInfo.Dragons = new int[4];
		matchInfo.Skins = new int[4];
		matchInfo.Names = new string[4];
		matchInfo.IsBot = new bool[4];
		matchInfo.PlayerIds = new long[4];
		matchInfo.DragonLevels = new int[4];
		NetworkGameInfo.Instance.Players = this._players;
		NetworkGameInfo.Instance.NameByID.Clear();
		NetworkGameInfo.Instance.BackendByID.Clear();
		for (int i = 0; i < 4; i++)
		{
			if (this._players[i] != null)
			{
				int num = (int)this._players[i].customProperties["DRAGON_ID"];
				int num2 = (int)this._players[i].customProperties["DRAGON_SKIN"];
				int num3 = (int)this._players[i].customProperties["DRAGON_LEVEL"];
				matchInfo.Dragons[i] = num;
				matchInfo.Skins[i] = num2;
				matchInfo.DragonLevels[i] = num3;
				matchInfo.Names[i] = this._players[i].name;
				matchInfo.IsBot[i] = false;
				matchInfo.PlayerIds[i] = long.Parse(this._players[i].customProperties["PLAYERID"].ToString());
				NetworkGameInfo.Instance.NameByID.Add(i, matchInfo.Names[i]);
				NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
			}
			else
			{
				BotData botData = this._dragonsInfo[i].botData;
				if (this._dragonsInfo[i].playerName == string.Empty)
				{
					botData = GameData.Instance.GetRandomBotData(matchInfo.Category);
					this._dragonsInfo[i].dragonID = UnityEngine.Random.Range(0, GameData.Instance.GetAvailableDragonCount());
					this._dragonsInfo[i].skinID = UnityEngine.Random.Range(0, GameData.Instance.GetDragonSkinsByDragonId(this._dragonsInfo[i].dragonID).Count);
					this._dragonsInfo[i].playerName = NamesPool.GetRandomName();
					this._dragonsInfo[i].botData = botData;
					this._dragonsInfo[i].dragonLevel = UnityEngine.Random.Range(botData.MinLevel, botData.MaxLevel);
					this.ChangeDragon(i, this._dragonsInfo[i].dragonID, this._dragonsInfo[i].skinID, this._dragonsInfo[i].playerName, this._dragonsInfo[i].dragonLevel, null);
				}
				matchInfo.Dragons[i] = this._dragonsInfo[i].dragonID;
				matchInfo.Skins[i] = this._dragonsInfo[i].skinID;
				matchInfo.Names[i] = this._dragonsInfo[i].playerName;
				matchInfo.DragonLevels[i] = this._dragonsInfo[i].dragonLevel;
				matchInfo.IsBot[i] = true;
				matchInfo.PlayerIds[i] = -1L;
				NetworkGameInfo.Instance.NameByID.Add(i, matchInfo.Names[i]);
				NetworkGameInfo.Instance.SetPlayerAsBot(i, true, botData);
				NetworkGameInfo.Instance.BackendByID.Add(i, matchInfo.PlayerIds[i]);
			}
		}
		NetworkGameInfo.Instance.SetupDragons(matchInfo.Dragons, matchInfo.Skins, matchInfo.DragonLevels);
		NetworkGameInfo.Instance.SetCategory(matchInfo.Category);
		NetworkGameInfo.Instance.LevelId = this._level;
		matchInfo.Level = this._level;
		NetworkGameInfo.Instance.LoadLevelTime = (float)((int)PhotonNetwork.time) + 2f;
		matchInfo.LoadLevelTime = (int)NetworkGameInfo.Instance.LoadLevelTime;
		PhotonNetwork.RaiseEvent(2, matchInfo, true, RaiseEventOptions.Default);
		PhotonNetwork.room.open = false;
		base.StartCoroutine(this.WaitAndStart(2f));
		UIController.Instance.ShowSpin("Loading", 0, null);
	}

	// Token: 0x06005C71 RID: 23665 RVA: 0x001A5508 File Offset: 0x001A3708
	private IEnumerator WaitAndStart(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (PhotonNetwork.connected && this._starting)
		{
			string levelName = GameData.Instance.GetLevelMpById(this._level).SceneName;
			PhotonNetwork.PrepareLoadLevel(levelName);
			EventTrackerHelper.MultiplayerRaceLoading(NetworkGameInfo.Instance.BotCount());
			ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(levelName, true);
		}
		yield break;
	}

	// Token: 0x06005C72 RID: 23666 RVA: 0x001A5534 File Offset: 0x001A3734
	public void AddPlayerToPlayersList(PhotonPlayer player)
	{
		for (int i = 0; i < this._players.Length; i++)
		{
			if (this._players[i] == null)
			{
				this._players[i] = player;
				this._momentPlayers[i] = player;
				this.SetPhotonPlayerId(player, i + 1);
				return;
			}
		}
	}

	// Token: 0x06005C73 RID: 23667 RVA: 0x001A5584 File Offset: 0x001A3784
	private void RemovePlayerFromPlayersList(PhotonPlayer player)
	{
		for (int i = 0; i < this._players.Length; i++)
		{
			if (this._players[i] == player)
			{
				this.SetDragonWaiting(i);
				this._players[i] = null;
			}
		}
	}

	// Token: 0x06005C74 RID: 23668 RVA: 0x001A55C8 File Offset: 0x001A37C8
	private void RemoveMomentPlayerFromPlayersList(PhotonPlayer player)
	{
		for (int i = 0; i < this._momentPlayers.Length; i++)
		{
			if (this._momentPlayers[i] == player)
			{
				this.SetDragonWaiting(i);
				this._players[i] = null;
			}
		}
	}

	// Token: 0x06005C75 RID: 23669 RVA: 0x001A560C File Offset: 0x001A380C
	private void RemoveAllPlayersFromPlayersList()
	{
		for (int i = 0; i < this._players.Length; i++)
		{
			this._players[i] = null;
			this.SetDragonWaiting(i);
		}
	}

	// Token: 0x06005C76 RID: 23670 RVA: 0x001A5644 File Offset: 0x001A3844
	public static void SetPlayerDefaultProperties()
	{
		ExitGames.Client.Photon.Hashtable hashtable = new ExitGames.Client.Photon.Hashtable();
		hashtable.Add("DL_ID", -1);
		hashtable.Add("DRAGON_ID", UserState.Instance.CurrentDragonID);
		hashtable.Add("DRAGON_SKIN", UserState.Instance.GetCurrentSelectedSkin());
		hashtable.Add("DRAGON_LEVEL", UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID));
		hashtable.Add("PLAYERID", HttpConnectionManager.Instance.UserId.ToString());
		PhotonNetwork.player.SetCustomProperties(hashtable, null, false);
	}

	// Token: 0x06005C77 RID: 23671 RVA: 0x001A56EC File Offset: 0x001A38EC
	private void SetPhotonPlayerId(PhotonPlayer player, int id)
	{
		player.SetCustomProperties(new ExitGames.Client.Photon.Hashtable
		{
			{
				"DL_ID",
				id
			}
		}, null, false);
		int dragonID = (int)player.customProperties["DRAGON_ID"];
		int skinID = (int)player.customProperties["DRAGON_SKIN"];
		int level = (int)player.customProperties["DRAGON_LEVEL"];
		this.ChangeDragon(id - 1, dragonID, skinID, player.name, level, player);
	}

	// Token: 0x06005C78 RID: 23672 RVA: 0x001A5770 File Offset: 0x001A3970
	private void OnDestroy()
	{
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Remove(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(this.OnEventHandler));
		if (UIController.IsValid)
		{
			UIController.Instance.HideSpin();
		}
	}

	// Token: 0x06005C79 RID: 23673 RVA: 0x001A57B4 File Offset: 0x001A39B4
	private void OnConnectedToMaster()
	{
		PhotonNetwork.JoinLobby(new TypedLobby("DLLobby", LobbyType.SqlLobby));
	}

	// Token: 0x06005C7A RID: 23674 RVA: 0x001A57C8 File Offset: 0x001A39C8
	private void OnJoinedLobby()
	{
		PhotonNetwork.player.name = this.GetPlayerName();
		NetworkLobbyMatchmaking.SetPlayerDefaultProperties();
		NetworkGameInfo.Instance.RoomCreatedTime = (float)PhotonNetwork.time;
		this.JoinGame();
	}

	// Token: 0x06005C7B RID: 23675 RVA: 0x001A5800 File Offset: 0x001A3A00
	private string GetPlayerName()
	{
		return HttpConnectionManager.Instance.GetUserName();
	}

	// Token: 0x06005C7C RID: 23676 RVA: 0x001A581C File Offset: 0x001A3A1C
	private void OnCreatedRoom()
	{
	}

	// Token: 0x06005C7D RID: 23677 RVA: 0x001A5820 File Offset: 0x001A3A20
	private void OnJoinedRoom()
	{
		if (PhotonNetwork.isMasterClient)
		{
			NetworkGameInfo.Instance.RoomCreatedTime = (float)PhotonNetwork.time;
			this.RemoveAllPlayersFromPlayersList();
			this._players[0] = PhotonNetwork.player;
			this.SetPhotonPlayerId(PhotonNetwork.player, 1);
			this.SetLevelImage();
		}
		this._joinedRoom = true;
	}

	// Token: 0x06005C7E RID: 23678 RVA: 0x001A5874 File Offset: 0x001A3A74
	private PhotonPlayer[] GetSortedPlayers()
	{
		PhotonPlayer[] playerList = PhotonNetwork.playerList;
		PhotonPlayer[] array = new PhotonPlayer[PhotonNetwork.playerList.Length];
		Array.Copy(playerList, array, array.Length);
		Array.Sort<PhotonPlayer>(array, (PhotonPlayer x, PhotonPlayer y) => (x == null || y == null) ? 0 : x.ID.CompareTo(y.ID));
		Array.Copy(array, this._momentPlayers, Mathf.Min(array.Length, this._momentPlayers.Length));
		return array;
	}

	// Token: 0x06005C7F RID: 23679 RVA: 0x001A58E0 File Offset: 0x001A3AE0
	public bool CheckPlayersInRoom()
	{
		PhotonPlayer[] sortedPlayers = this.GetSortedPlayers();
		int num = 0;
		for (int i = 0; i < sortedPlayers.Length; i++)
		{
			if (sortedPlayers[i] != null && sortedPlayers[i].customProperties != null && sortedPlayers[i].customProperties.ContainsKey("DL_ID"))
			{
				int num2 = (int)sortedPlayers[i].customProperties["DL_ID"];
				if (num2 > 0)
				{
					int dragonID;
					int skinID;
					int level;
					if (sortedPlayers[i].isLocal)
					{
						dragonID = UserState.Instance.CurrentDragonID;
						skinID = UserState.Instance.GetCurrentSelectedSkin();
						level = UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID);
					}
					else
					{
						dragonID = (int)sortedPlayers[i].customProperties["DRAGON_ID"];
						skinID = (int)sortedPlayers[i].customProperties["DRAGON_SKIN"];
						level = (int)sortedPlayers[i].customProperties["DRAGON_LEVEL"];
					}
					this.ChangeDragon(i, dragonID, skinID, sortedPlayers[i].name, level, sortedPlayers[i]);
				}
				num++;
			}
			else
			{
				this.SetDragonWaiting(i);
			}
		}
		return num >= 4;
	}

	// Token: 0x06005C80 RID: 23680 RVA: 0x001A5A1C File Offset: 0x001A3C1C
	private void OnLeftRoom()
	{
		this._joinedRoom = false;
		for (int i = 0; i < 4; i++)
		{
			this.SetDragonWaiting(i);
		}
	}

	// Token: 0x06005C81 RID: 23681 RVA: 0x001A5A4C File Offset: 0x001A3C4C
	private void OnPhotonJoinRoomFailed()
	{
		this.CreateRoom();
	}

	// Token: 0x06005C82 RID: 23682 RVA: 0x001A5A54 File Offset: 0x001A3C54
	private void OnPhotonRandomJoinFailed()
	{
		this.CreateRoom();
	}

	// Token: 0x06005C83 RID: 23683 RVA: 0x001A5A5C File Offset: 0x001A3C5C
	private void OnPhotonPlayerConnected(PhotonPlayer player)
	{
		if (PhotonNetwork.isMasterClient)
		{
			this.AddPlayerToPlayersList(player);
			PhotonNetwork.RaiseEvent(1, new float[]
			{
				NetworkGameInfo.Instance.RoomCreatedTime,
				(float)this._level
			}, true, RaiseEventOptions.Default);
		}
	}

	// Token: 0x06005C84 RID: 23684 RVA: 0x001A5AA4 File Offset: 0x001A3CA4
	private void OnPhotonPlayerDisconnected(PhotonPlayer player)
	{
		if (PhotonNetwork.isMasterClient)
		{
			this.RemovePlayerFromPlayersList(player);
		}
		else
		{
			this.RemoveMomentPlayerFromPlayersList(player);
		}
	}

	// Token: 0x06005C85 RID: 23685 RVA: 0x001A5AC4 File Offset: 0x001A3CC4
	private void OnDisconnectedFromPhoton()
	{
		if (!this.ForceDisconnect)
		{
			this.ShowPopupNoConnection();
		}
	}

	// Token: 0x06005C86 RID: 23686 RVA: 0x001A5AD8 File Offset: 0x001A3CD8
	public void ShowPopupNoConnection()
	{
		if (!this._popupShown)
		{
			this._popupShown = true;
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.DisconnectFromLobby);
			MasterAudio.PlaySoundAndForget("EFErrorMessage", 1f, null, 0f, null);
			if (NodemapScenesController.Instance != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06005C87 RID: 23687 RVA: 0x001A5B40 File Offset: 0x001A3D40
	private void OnMasterClientSwitched(PhotonPlayer player)
	{
		if (player.isLocal)
		{
			for (int i = 0; i < 4; i++)
			{
				this.SetDragonWaiting(i);
			}
			this.RemoveAllPlayersFromPlayersList();
			this.SetupLocalPlayer();
			this.SetupRemotePlayers();
		}
		this._starting = false;
	}

	// Token: 0x06005C88 RID: 23688 RVA: 0x001A5B8C File Offset: 0x001A3D8C
	private void SetupLocalPlayer()
	{
		this._players[0] = PhotonNetwork.player;
		this.SetPhotonPlayerId(PhotonNetwork.player, 1);
		this.ChangeDragon(0, UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), string.Empty, UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID), PhotonNetwork.player);
	}

	// Token: 0x06005C89 RID: 23689 RVA: 0x001A5BEC File Offset: 0x001A3DEC
	private void SetupRemotePlayers()
	{
		foreach (PhotonPlayer photonPlayer in PhotonNetwork.playerList)
		{
			if (!photonPlayer.isLocal)
			{
				this.AddPlayerToPlayersList(photonPlayer);
			}
		}
	}

	// Token: 0x06005C8A RID: 23690 RVA: 0x001A5C2C File Offset: 0x001A3E2C
	public void AdminChangeNextLevel()
	{
		this._level = (this._level + 1) % GameData.Instance.GetLevelMpCount();
	}

	// Token: 0x04004D25 RID: 19749
	private const string RoomPropertyCategoryKey = "C0";

	// Token: 0x04004D26 RID: 19750
	private const string LobbyName = "DLLobby";

	// Token: 0x04004D27 RID: 19751
	public const int PlayerCount = 4;

	// Token: 0x04004D28 RID: 19752
	public static string PreviousNameRoom = string.Empty;

	// Token: 0x04004D29 RID: 19753
	private PhotonPlayer[] _players;

	// Token: 0x04004D2A RID: 19754
	private PhotonPlayer[] _momentPlayers;

	// Token: 0x04004D2B RID: 19755
	private DragonInfo[] _dragonsInfo;

	// Token: 0x04004D2C RID: 19756
	private int _level;

	// Token: 0x04004D2D RID: 19757
	private bool _joinedRoom;

	// Token: 0x04004D2E RID: 19758
	private bool _starting;

	// Token: 0x04004D2F RID: 19759
	private bool _popupShown;

	// Token: 0x04004D30 RID: 19760
	private string _toRoom;

	// Token: 0x04004D31 RID: 19761
	public bool ForceDisconnect;

	// Token: 0x04004D32 RID: 19762
	public bool Inited;
}
