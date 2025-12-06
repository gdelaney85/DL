using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C0C RID: 3084
public class NetworkLobby4PlayersMatchmakingController : MonoBehaviour
{
	// Token: 0x06005C43 RID: 23619 RVA: 0x001A3FB4 File Offset: 0x001A21B4
	private void Start()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		this._nlm = new GameObject().AddComponent<NetworkLobbyMatchmaking>();
		this._nlm.ChangeDragonDelegate += this.ChangeDragon;
		this._nlm.SetDragonWaitingDelegate += this.SetDragonWaiting;
		this._nlm.SetLevelImageDelegate += this.SetImageForLevel;
		this.kTimeOut = GameData.Instance.GetGlobalSettingsByKey("multiplayer_lobby_timeout", 1f);
		this.kWaitTime = GameData.Instance.GetGlobalSettingsByKey("multiplayer_wait_time", 1f);
		this._nlm.Init();
	}

	// Token: 0x06005C44 RID: 23620 RVA: 0x001A4070 File Offset: 0x001A2270
	private void OnDestroy()
	{
		this.markedToDestroy = true;
		if (this._nlm)
		{
			this._nlm.ChangeDragonDelegate -= this.ChangeDragon;
			this._nlm.SetDragonWaitingDelegate -= this.SetDragonWaiting;
			this._nlm.SetLevelImageDelegate -= this.SetImageForLevel;
			UnityEngine.Object.Destroy(this._nlm.gameObject);
		}
	}

	// Token: 0x06005C45 RID: 23621 RVA: 0x001A40EC File Offset: 0x001A22EC
	private void ChangeDragon(int id, int dragonID, int skinID, string name, int level, PhotonPlayer player)
	{
		this._playersGUI[id].SetDragon(dragonID, skinID, name, level, player);
	}

	// Token: 0x06005C46 RID: 23622 RVA: 0x001A4114 File Offset: 0x001A2314
	private void SetDragonWaiting(int id)
	{
		this._playersGUI[id].SetWaiting();
	}

	// Token: 0x06005C47 RID: 23623 RVA: 0x001A4128 File Offset: 0x001A2328
	private void Update()
	{
		if (this.markedToDestroy || !this._nlm)
		{
			return;
		}
		if (!PhotonNetwork.connected)
		{
			this._timeOutCounter += Time.deltaTime;
			if (this._timeOutCounter > this.kTimeOut)
			{
				this._nlm.ShowPopupNoConnection();
			}
		}
		if (this._nlm.HasJoinedRoom)
		{
			this._timeOutWait += Time.deltaTime;
			float roomCreatedTime = NetworkGameInfo.Instance.RoomCreatedTime;
			float num = (float)PhotonNetwork.time - roomCreatedTime;
			float num2 = (num <= 0f) ? this._timeOutWait : num;
			float num3 = Mathf.Lerp(0f, 100f, num2 / this.kWaitTime);
			if (PhotonNetwork.isMasterClient && !this._nlm.HasStarted && (PhotonNetwork.room.playerCount == 4 || num3 >= 100f))
			{
				this.PrepareToStart();
			}
			if (!this._nlm.HasStarted)
			{
				this._progressLabel.SetText((int)num3 + "%", false);
				this._progressSprite.fillAmount = num3 / 100f;
			}
			else
			{
				this._progressLabel.SetText("100%", false);
				this._progressSprite.fillAmount = 1f;
			}
		}
	}

	// Token: 0x06005C48 RID: 23624 RVA: 0x001A4290 File Offset: 0x001A2490
	public void Close()
	{
		if (PhotonNetwork.connected)
		{
			if (PhotonNetwork.room != null)
			{
				PhotonNetwork.LeaveRoom();
			}
			PhotonNetwork.Disconnect();
		}
		NetworkGameInfo.Instance.ClearGameObjects();
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x06005C49 RID: 23625 RVA: 0x001A42D4 File Offset: 0x001A24D4
	private void SetImageForLevel()
	{
		this._levelFrame.gameObject.SetActive(true);
		LevelMpData levelMpById = GameData.Instance.GetLevelMpById(this._nlm.Level);
		if (levelMpById != null)
		{
			this._levelTexture.mainTexture = (Resources.Load(levelMpById.Thumbnail) as Texture);
		}
	}

	// Token: 0x06005C4A RID: 23626 RVA: 0x001A432C File Offset: 0x001A252C
	public void PrepareToStart()
	{
		this._nlm.PrepareToStart();
		this.LoadMultiplayerScene();
	}

	// Token: 0x06005C4B RID: 23627 RVA: 0x001A4340 File Offset: 0x001A2540
	private void LoadMultiplayerScene()
	{
		this._progressLabel.SetText("100%", false);
		this._progressSprite.fillAmount = 1f;
	}

	// Token: 0x06005C4C RID: 23628 RVA: 0x001A4364 File Offset: 0x001A2564
	private void CheckPlayersInRoom()
	{
		PhotonPlayer[] playerList = PhotonNetwork.playerList;
		for (int i = 0; i < playerList.Length; i++)
		{
			if (playerList[i].customProperties != null && playerList[i].customProperties.ContainsKey("DL_ID"))
			{
				int num = (int)playerList[i].customProperties["DL_ID"];
				if (num > 0 && this._playersGUI[num - 1].Player != playerList[i])
				{
					int dragonId;
					int skinId;
					int dragonLevel;
					if (playerList[i].isLocal)
					{
						dragonId = UserState.Instance.CurrentDragonID;
						skinId = UserState.Instance.GetCurrentSelectedSkin();
						dragonLevel = UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID);
					}
					else
					{
						dragonId = (int)playerList[i].customProperties["DRAGON_ID"];
						skinId = (int)playerList[i].customProperties["DRAGON_SKIN"];
						dragonLevel = (int)playerList[i].customProperties["DRAGON_LEVEL"];
					}
					this._playersGUI[num - 1].SetDragon(dragonId, skinId, string.Empty, dragonLevel, playerList[i]);
				}
			}
			else
			{
				this._playersGUI[i].SetWaiting();
			}
		}
	}

	// Token: 0x06005C4D RID: 23629 RVA: 0x001A44B4 File Offset: 0x001A26B4
	public void AdminChangeMap()
	{
	}

	// Token: 0x04004D06 RID: 19718
	private bool markedToDestroy;

	// Token: 0x04004D07 RID: 19719
	private float kTimeOut = 10f;

	// Token: 0x04004D08 RID: 19720
	private float kWaitTime = 10f;

	// Token: 0x04004D09 RID: 19721
	public List<NetworkGUIPlayerLobby> _playersGUI;

	// Token: 0x04004D0A RID: 19722
	public UILabel _progressLabel;

	// Token: 0x04004D0B RID: 19723
	public UITexture _progressSprite;

	// Token: 0x04004D0C RID: 19724
	public UISprite _levelFrame;

	// Token: 0x04004D0D RID: 19725
	public UITexture _levelTexture;

	// Token: 0x04004D0E RID: 19726
	public Texture Level1Texture;

	// Token: 0x04004D0F RID: 19727
	public Texture Level2Texture;

	// Token: 0x04004D10 RID: 19728
	public Texture Level3Texture;

	// Token: 0x04004D11 RID: 19729
	public GameObject RemoveEnergyObj;

	// Token: 0x04004D12 RID: 19730
	public GameObject RemoveEnergySprite;

	// Token: 0x04004D13 RID: 19731
	private float _timeOutCounter;

	// Token: 0x04004D14 RID: 19732
	private float _timeOutWait;

	// Token: 0x04004D15 RID: 19733
	private NetworkLobbyMatchmaking _nlm;

	// Token: 0x04004D16 RID: 19734
	public UIButton ChangeMapButton;
}
