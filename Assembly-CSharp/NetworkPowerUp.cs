using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C17 RID: 3095
public class NetworkPowerUp
{
	// Token: 0x06005CAC RID: 23724 RVA: 0x001A6A68 File Offset: 0x001A4C68
	public NetworkPowerUp(NetworkBoosterType type)
	{
		this._type = type;
	}

	// Token: 0x06005CAD RID: 23725 RVA: 0x001A6A78 File Offset: 0x001A4C78
	public NetworkBoosterType GetBoosterType()
	{
		return this._type;
	}

	// Token: 0x06005CAE RID: 23726 RVA: 0x001A6A80 File Offset: 0x001A4C80
	public void UsePowerUp(ProxyPlayer user)
	{
		if (user != null && !user.IsValidDragon())
		{
			return;
		}
		switch (this._type)
		{
		case NetworkBoosterType.MISSILE:
			this.LaunchMissile(user);
			break;
		case NetworkBoosterType.STORM:
			this.LaunchStorm(user);
			break;
		case NetworkBoosterType.TELEPORT:
			this.TeleportToNextPlayer(user);
			break;
		case NetworkBoosterType.TURBO:
			this.AddTurbo(user);
			break;
		case NetworkBoosterType.SHIELD:
			this.AddShield(user);
			break;
		case NetworkBoosterType.BOMB:
			MultiplayerGameController.instance.DropBomb(user);
			break;
		case NetworkBoosterType.SPIKEBALL:
			MultiplayerGameController.instance.DropSpikeBall(user);
			break;
		}
	}

	// Token: 0x06005CAF RID: 23727 RVA: 0x001A6B2C File Offset: 0x001A4D2C
	public ProxyPlayer GetMissileTarget(ProxyPlayer user)
	{
		ProxyPlayer result = null;
		if (IGameController.IGCInstance != null)
		{
			List<ProxyPlayer> list = MultiplayerGameController.instance.CurrentRanking();
			for (int i = 0; i < list.Count; i++)
			{
				ProxyPlayer proxyPlayer = list[i];
				if (proxyPlayer != user && proxyPlayer != null && proxyPlayer.IsValidDragon() && !MultiplayerGameController.instance.HasPlayerFinished(proxyPlayer))
				{
					result = proxyPlayer;
					break;
				}
			}
			return result;
		}
		return null;
	}

	// Token: 0x06005CB0 RID: 23728 RVA: 0x001A6BA8 File Offset: 0x001A4DA8
	private void LaunchMissile(ProxyPlayer user)
	{
		ProxyPlayer missileTarget = this.GetMissileTarget(user);
		if (missileTarget != null && missileTarget.GetDragon() != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("NetworkMissile"), user.GetDragon().transform.position, Quaternion.identity) as GameObject;
			if (gameObject != null)
			{
				float num = (!MultiplayerGameController.instance.IsNetWorkedGame()) ? 2f : ((float)(PhotonNetwork.time + 2.0));
				gameObject.GetComponent<NetworkMissile>().Configure(user.GetDragon().transform.position, missileTarget, (double)num);
			}
		}
	}

	// Token: 0x06005CB1 RID: 23729 RVA: 0x001A6C54 File Offset: 0x001A4E54
	private void LaunchStorm(ProxyPlayer user)
	{
		if (MultiplayerGameController.instance != null)
		{
			List<ProxyPlayer> stormTargets = MultiplayerGameController.instance.GetStormTargets(user);
			if (stormTargets != null && stormTargets.Count != 0)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("NetworkThunder"), user.GetDragon().transform.position, Quaternion.identity) as GameObject;
				if (gameObject != null)
				{
					float num = (!MultiplayerGameController.instance.IsNetWorkedGame()) ? 0.75f : ((float)(PhotonNetwork.time + 0.75));
					gameObject.GetComponent<NetworkThunder>().Configure(user.GetDragon().transform.position, stormTargets, (double)num);
				}
			}
		}
	}

	// Token: 0x06005CB2 RID: 23730 RVA: 0x001A6D0C File Offset: 0x001A4F0C
	private void TeleportToNextPlayer(ProxyPlayer user)
	{
		if (MultiplayerGameController.instance.IsNetWorkedGame())
		{
			if (user.GetDragon().DragonPhotonView.isMine)
			{
				ProxyPlayer teleportTarget = MultiplayerGameController.instance.GetTeleportTarget(user);
				if (teleportTarget != null && teleportTarget.GetDragon() != null)
				{
					user.GetDragon().CommandTeleport(teleportTarget.GetDragon().transform.position, false);
				}
			}
		}
		else
		{
			ProxyPlayer teleportTarget2 = MultiplayerGameController.instance.MultiplayerRace.GetTeleportTarget(user);
			if (teleportTarget2 != null && teleportTarget2.GetDragon() != null)
			{
				user.GetDragon().TeleportToPosition(teleportTarget2.GetDragon().transform.position, false);
			}
		}
	}

	// Token: 0x06005CB3 RID: 23731 RVA: 0x001A6DC8 File Offset: 0x001A4FC8
	private void AddTurbo(ProxyPlayer user)
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterTurbo", user.GetDragon().transform.position, 1f, null, 0f, null);
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(PowerUpType.TURBO, PowerUpCategory.NETWORK);
		if (!user.GetDragon().IsBot)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
			if (dragonOwnedById != null)
			{
				((PassivePowerUpItem)powerUpItem).AddExtraTime(powerUpItem.Duration * dragonOwnedById.StatBoosterDuration());
			}
		}
		user.GetDragon().PowerUpDragonController.PickedUpPowerUpWithId(powerUpItem, false);
	}

	// Token: 0x06005CB4 RID: 23732 RVA: 0x001A6E6C File Offset: 0x001A506C
	private void AddShield(ProxyPlayer user)
	{
		MasterAudio.PlaySound3DAtVector3AndForget("MPBoosterShieldOn", user.GetDragon().transform.position, 1f, null, 0f, null);
		PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(PowerUpType.SHIELD, PowerUpCategory.NETWORK);
		user.GetDragon().PowerUpDragonController.PickedUpPowerUpWithId(powerUpItem, false);
		float num = powerUpItem.Duration;
		if (!user.GetDragon().IsBot)
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
			if (dragonOwnedById != null)
			{
				num += powerUpItem.Duration * dragonOwnedById.StatBoosterDuration();
			}
		}
		user.GetDragon().PowerUpDragonController.RemoveShieldAfter(num);
	}

	// Token: 0x06005CB5 RID: 23733 RVA: 0x001A6F20 File Offset: 0x001A5120
	public string GetIconName()
	{
		if (this._type == NetworkBoosterType.MISSILE)
		{
			return "ic-nb-misile";
		}
		if (this._type == NetworkBoosterType.STORM)
		{
			return "ic-nb-storm";
		}
		if (this._type == NetworkBoosterType.TELEPORT)
		{
			return "ic-nb-teleport";
		}
		if (this._type == NetworkBoosterType.TURBO)
		{
			return "ic-nb-turbo";
		}
		if (this._type == NetworkBoosterType.SHIELD)
		{
			return "ic-nb-shield";
		}
		if (this._type == NetworkBoosterType.BOMB)
		{
			return "ic-nb-bomb";
		}
		if (this._type == NetworkBoosterType.SPIKEBALL)
		{
			return "ic-nb-spikeball";
		}
		return string.Empty;
	}

	// Token: 0x06005CB6 RID: 23734 RVA: 0x001A6FB0 File Offset: 0x001A51B0
	public string GetNameLocalized()
	{
		if (this._type == NetworkBoosterType.MISSILE)
		{
			return "tid_nbt_missile";
		}
		if (this._type == NetworkBoosterType.STORM)
		{
			return "tid_nbt_storm";
		}
		if (this._type == NetworkBoosterType.TELEPORT)
		{
			return "tid_nbt_teleport";
		}
		if (this._type == NetworkBoosterType.TURBO)
		{
			return "tid_nbt_turbo";
		}
		if (this._type == NetworkBoosterType.SHIELD)
		{
			return "tid_nbt_shield";
		}
		if (this._type == NetworkBoosterType.BOMB)
		{
			return "tid_nbt_bomb";
		}
		if (this._type == NetworkBoosterType.SPIKEBALL)
		{
			return "tid_nbt_spikeball";
		}
		return string.Empty;
	}

	// Token: 0x06005CB7 RID: 23735 RVA: 0x001A7040 File Offset: 0x001A5240
	public static NetworkBoosterType GetBoosterByString(string booster)
	{
		if (booster == "MISSILE")
		{
			return NetworkBoosterType.MISSILE;
		}
		if (booster == "STORM")
		{
			return NetworkBoosterType.STORM;
		}
		if (booster == "TELEPORT")
		{
			return NetworkBoosterType.TELEPORT;
		}
		if (booster == "TURBO")
		{
			return NetworkBoosterType.TURBO;
		}
		if (booster == "SHIELD")
		{
			return NetworkBoosterType.SHIELD;
		}
		if (booster == "BOMB")
		{
			return NetworkBoosterType.BOMB;
		}
		if (booster == "SPIKEBALL")
		{
			return NetworkBoosterType.SPIKEBALL;
		}
		Debug.LogError("Error getting booster type by string: " + booster);
		return NetworkBoosterType.NONE;
	}

	// Token: 0x04004D69 RID: 19817
	private NetworkBoosterType _type;
}
