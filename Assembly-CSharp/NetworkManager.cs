using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C10 RID: 3088
public class NetworkManager : MonoBehaviour
{
	// Token: 0x17000B18 RID: 2840
	// (get) Token: 0x06005C8D RID: 23693 RVA: 0x001A5C90 File Offset: 0x001A3E90
	private NetworkGoalsGUI GoalsGUI
	{
		get
		{
			if (!this._goalsGUI)
			{
				this._goalsGUI = UnityEngine.Object.FindObjectOfType<NetworkGoalsGUI>();
			}
			return this._goalsGUI;
		}
	}

	// Token: 0x06005C8E RID: 23694 RVA: 0x001A5CB4 File Offset: 0x001A3EB4
	private void OnApplicationPause(bool status)
	{
		PhotonNetwork.Disconnect();
	}

	// Token: 0x06005C8F RID: 23695 RVA: 0x001A5CBC File Offset: 0x001A3EBC
	private void Start()
	{
		this._playersReady = new List<int>();
		if (NetworkGameInfo.IsValid && NetworkGameInfo.Instance.Players != null)
		{
			for (int i = 0; i < NetworkGameInfo.Instance.Players.Length; i++)
			{
				if (NetworkGameInfo.Instance.Players[i] == null && this.GoalsGUI != null)
				{
					this.GoalsGUI.SetPlayerReadyAfter(i + 1, UnityEngine.Random.Range(0.5f, 1f));
				}
			}
		}
	}

	// Token: 0x06005C90 RID: 23696 RVA: 0x001A5D4C File Offset: 0x001A3F4C
	private void Update()
	{
		float num = this.KMaxTimeWait - ((float)PhotonNetwork.time - NetworkGameInfo.Instance.LoadLevelTime);
		if (this.GoalsGUI != null)
		{
			this._goalsGUI.SetTimeLeft(Mathf.Max(0f, Mathf.Min(num + 1f, this.KMaxTimeWait)));
		}
		if (!this._started && PhotonNetwork.isMasterClient && GUIMultiplayerMessages.instance != null && (this._playersReady.Count == PhotonNetwork.room.playerCount || num < 0f))
		{
			NetworkGameController.instance.PrepareStartGame();
			this._started = true;
		}
	}

	// Token: 0x06005C91 RID: 23697 RVA: 0x001A5E08 File Offset: 0x001A4008
	private void OnDisconnectedFromPhoton()
	{
		base.StartCoroutine(this.ShowPopUpDisconnected(2f));
	}

	// Token: 0x06005C92 RID: 23698 RVA: 0x001A5E1C File Offset: 0x001A401C
	public void ReadyToStart()
	{
		int num = (int)PhotonNetwork.player.customProperties["DL_ID"];
		this._playersReady.Add(num);
		if (this.GoalsGUI)
		{
			this.GoalsGUI.SetPlayerReady(num);
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().ShoutReadyToStart();
	}

	// Token: 0x06005C93 RID: 23699 RVA: 0x001A5E80 File Offset: 0x001A4080
	public void OpponentReady(int id)
	{
		if (!this._playersReady.Contains(id))
		{
			this._playersReady.Add(id);
		}
		if (this.GoalsGUI)
		{
			this.GoalsGUI.SetPlayerReady(id);
		}
	}

	// Token: 0x06005C94 RID: 23700 RVA: 0x001A5EC8 File Offset: 0x001A40C8
	private IEnumerator ShowPopUpDisconnected(float time)
	{
		yield return new WaitForSeconds(time);
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionMultiplayer);
		yield break;
	}

	// Token: 0x06005C95 RID: 23701 RVA: 0x001A5EEC File Offset: 0x001A40EC
	private void OnMasterClientSwitched(PhotonPlayer newMasterClient)
	{
		if (PhotonNetwork.isMasterClient)
		{
			this._started = false;
			if (NetworkGameController.instance)
			{
				this._started = NetworkGameController.instance.gameStarted;
				NetworkGameController.instance.ResetMasterConfig();
			}
		}
	}

	// Token: 0x04004D38 RID: 19768
	private List<int> _playersReady;

	// Token: 0x04004D39 RID: 19769
	private bool _started;

	// Token: 0x04004D3A RID: 19770
	private float KMaxTimeWait = 30f;

	// Token: 0x04004D3B RID: 19771
	private NetworkGoalsGUI _goalsGUI;

	// Token: 0x04004D3C RID: 19772
	private NetworkLobbyMatchmaking _nlm;
}
