using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200091F RID: 2335
public class MultiplayerGameController : MonoBehaviour
{
	// Token: 0x17000880 RID: 2176
	// (get) Token: 0x060042B8 RID: 17080 RVA: 0x0012397C File Offset: 0x00121B7C
	// (set) Token: 0x060042B9 RID: 17081 RVA: 0x00123984 File Offset: 0x00121B84
	public GameModeMultiplayerLikeRace MultiplayerRace { get; private set; }

	// Token: 0x060042BA RID: 17082 RVA: 0x00123990 File Offset: 0x00121B90
	public bool IsMultiplayerGame()
	{
		return this.MultiplayerRace != null;
	}

	// Token: 0x060042BB RID: 17083 RVA: 0x001239A0 File Offset: 0x00121BA0
	public bool IsNetWorkedGame()
	{
		return PhotonNetwork.connected;
	}

	// Token: 0x060042BC RID: 17084 RVA: 0x001239A8 File Offset: 0x00121BA8
	private void Awake()
	{
		MultiplayerGameController.instance = this;
		if (GameData.Instance.GameMode == GAMEMODE.MULTIPLAYER)
		{
			if (this.IsNetWorkedGame())
			{
				base.gameObject.AddComponent<NetworkManager>();
				base.gameObject.AddComponent<NetworkGameController>();
			}
		}
		else
		{
			this.MultiplayerRace = base.gameObject.AddComponent<GameModeMultiplayerLikeRace>();
			base.gameObject.AddComponent<GameController>();
			GameController.instance.GameMode = this.MultiplayerRace;
		}
	}

	// Token: 0x060042BD RID: 17085 RVA: 0x00123A20 File Offset: 0x00121C20
	public void PlayerReachesGoalZone(ProxyPlayer dragon)
	{
		if (this.IsNetWorkedGame())
		{
			NetworkGameController.instance.PlayerReachesGoalZone(dragon);
		}
		else
		{
			this.MultiplayerRace.PlayerReachesGoalZone(dragon);
		}
	}

	// Token: 0x060042BE RID: 17086 RVA: 0x00123A54 File Offset: 0x00121C54
	public int GetCurrentRankPosition(ProxyPlayer dragon)
	{
		if (this.IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetCurrentRankPosition(dragon);
		}
		return this.MultiplayerRace.GetCurrentRankPosition(dragon);
	}

	// Token: 0x060042BF RID: 17087 RVA: 0x00123A84 File Offset: 0x00121C84
	public void Hit(string hitSource)
	{
		if (this.IsNetWorkedGame())
		{
			NetworkGameController.instance.Hit(hitSource);
		}
		else
		{
			this.MultiplayerRace.Hit(hitSource);
		}
	}

	// Token: 0x060042C0 RID: 17088 RVA: 0x00123AB8 File Offset: 0x00121CB8
	public void SlowPlayer(ProxyPlayer target, float time)
	{
		if (this.IsNetWorkedGame() && NetworkGameController.instance != null)
		{
			NetworkGameController.instance.SlowPlayer(target, time);
		}
		else if (this.MultiplayerRace != null)
		{
			this.MultiplayerRace.SlowPlayer(target, time);
		}
	}

	// Token: 0x060042C1 RID: 17089 RVA: 0x00123B10 File Offset: 0x00121D10
	public ProxyPlayer GetNextPlayerOrNull(ProxyPlayer user)
	{
		if (this.IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetNextPlayerOrNull(user);
		}
		return this.MultiplayerRace.GetNextPlayerOrNull(user);
	}

	// Token: 0x060042C2 RID: 17090 RVA: 0x00123B40 File Offset: 0x00121D40
	public List<ProxyPlayer> GetStormTargets(ProxyPlayer user)
	{
		if (this.IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetStormTargets(user);
		}
		return this.MultiplayerRace.GetStormTargets(user);
	}

	// Token: 0x060042C3 RID: 17091 RVA: 0x00123B70 File Offset: 0x00121D70
	public ProxyPlayer GetTeleportTarget(ProxyPlayer user)
	{
		if (this.IsNetWorkedGame())
		{
			return NetworkGameController.instance.GetTeleportTarget(user);
		}
		return this.MultiplayerRace.GetTeleportTarget(user);
	}

	// Token: 0x060042C4 RID: 17092 RVA: 0x00123BA0 File Offset: 0x00121DA0
	public bool HasPlayerFinished(ProxyPlayer player)
	{
		if (this.IsNetWorkedGame())
		{
			return NetworkGameController.instance.HasPlayerFinished(player);
		}
		return this.MultiplayerRace.HasPlayerFinished(player);
	}

	// Token: 0x060042C5 RID: 17093 RVA: 0x00123BD0 File Offset: 0x00121DD0
	public void DropBomb(ProxyPlayer user)
	{
		if (this.IsNetWorkedGame())
		{
			if (user.GetDragon().DragonPhotonView.isMine)
			{
				user.GetDragon().DropBomb();
			}
		}
		else
		{
			user.GetDragon().DropBomb();
		}
	}

	// Token: 0x060042C6 RID: 17094 RVA: 0x00123C18 File Offset: 0x00121E18
	public void DropSpikeBall(ProxyPlayer user)
	{
		if (this.IsNetWorkedGame())
		{
			if (user.GetDragon().DragonPhotonView.isMine)
			{
				user.GetDragon().DropSpikeBall();
			}
		}
		else
		{
			user.GetDragon().DropSpikeBall();
		}
	}

	// Token: 0x060042C7 RID: 17095 RVA: 0x00123C60 File Offset: 0x00121E60
	public List<ProxyPlayer> CurrentRanking()
	{
		if (this.IsNetWorkedGame())
		{
			return NetworkGameController.instance.CurrentRanking;
		}
		return this.MultiplayerRace.CurrentRanking;
	}

	// Token: 0x060042C8 RID: 17096 RVA: 0x00123C84 File Offset: 0x00121E84
	public void SetPlayerCheckpoint(int playerId, int checkpointId)
	{
		if (this.IsNetWorkedGame())
		{
			if (NetworkGameController.instance)
			{
				NetworkGameController.instance.SetPlayerCheckpoint(playerId, checkpointId);
			}
		}
		else if (this.MultiplayerRace)
		{
			this.MultiplayerRace.SetPlayerCheckpoint(playerId, checkpointId);
		}
	}

	// Token: 0x040034F7 RID: 13559
	public static MultiplayerGameController instance;
}
