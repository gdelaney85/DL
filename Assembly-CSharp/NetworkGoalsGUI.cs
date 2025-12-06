using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C0A RID: 3082
public class NetworkGoalsGUI : MonoBehaviour
{
	// Token: 0x06005C31 RID: 23601 RVA: 0x001A37F4 File Offset: 0x001A19F4
	public void Start()
	{
		this.ReadyToStart();
	}

	// Token: 0x06005C32 RID: 23602 RVA: 0x001A37FC File Offset: 0x001A19FC
	public void ReadyToStart()
	{
		this.TouchToStartLabel.SetKey("Waiting", false);
		NetworkManager networkManager = UnityEngine.Object.FindObjectOfType<NetworkManager>();
		if (networkManager)
		{
			networkManager.ReadyToStart();
		}
		if (PhotonNetwork.connected)
		{
			UserState.Instance.LifeLost("MultiPlayer");
		}
	}

	// Token: 0x06005C33 RID: 23603 RVA: 0x001A384C File Offset: 0x001A1A4C
	public void OpponentsReady()
	{
		this.OpponentReadyLabel.SetKey("tid_multiplayer_all_opponents_ready", false);
	}

	// Token: 0x06005C34 RID: 23604 RVA: 0x001A3860 File Offset: 0x001A1A60
	public void GameStart()
	{
		this.TouchToStartLabel.SetKey("StartGame", false);
	}

	// Token: 0x06005C35 RID: 23605 RVA: 0x001A3874 File Offset: 0x001A1A74
	public void SetPlayerReady(int id)
	{
		this.PlayersReady.SetPlayerReady(id);
	}

	// Token: 0x06005C36 RID: 23606 RVA: 0x001A3884 File Offset: 0x001A1A84
	public void SetPlayerReadyAfter(int id, float seconds)
	{
		base.StartCoroutine(this.SetPlayerReadyAfterSeconds(id, seconds));
	}

	// Token: 0x06005C37 RID: 23607 RVA: 0x001A3898 File Offset: 0x001A1A98
	private IEnumerator SetPlayerReadyAfterSeconds(int id, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		this.PlayersReady.SetPlayerReady(id);
		yield break;
	}

	// Token: 0x06005C38 RID: 23608 RVA: 0x001A38D0 File Offset: 0x001A1AD0
	public void SetTimeLeft(float time)
	{
		this.StartCooldownLabel.SetText((int)time + string.Empty, false);
	}

	// Token: 0x04004CE9 RID: 19689
	public UILabel TouchToStartLabel;

	// Token: 0x04004CEA RID: 19690
	public UILabel OpponentReadyLabel;

	// Token: 0x04004CEB RID: 19691
	public NetworkPlayersReadyGUI PlayersReady;

	// Token: 0x04004CEC RID: 19692
	public UILabel StartCooldownLabel;
}
