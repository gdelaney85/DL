using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000926 RID: 2342
public class RestartControllerSinglePlayer : IRestartController
{
	// Token: 0x0600433A RID: 17210 RVA: 0x001261D8 File Offset: 0x001243D8
	public override void Init()
	{
		SpawnPlayer spawnPlayer = UnityEngine.Object.FindObjectOfType<SpawnPlayer>();
		if (spawnPlayer)
		{
			base.RotationSpawnPlayer = spawnPlayer.gameObject;
		}
		base.Init();
	}

	// Token: 0x0600433B RID: 17211 RVA: 0x00126208 File Offset: 0x00124408
	public override void RestartPlayer(ProxyPlayer player, bool waterDeath, int damage = 0)
	{
		StateMachineRestartDragon stateMachineRestartDragon = base.gameObject.AddComponent<StateMachineRestartDragon>();
		GameObject particle = null;
		base.SaveStateGame(player, true);
		stateMachineRestartDragon.AddCallback(0f, delegate
		{
			this.PrepareDead(player, waterDeath, damage);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			this.RestoreCameraOrientative(player);
		});
		stateMachineRestartDragon.AddCallback(1f, delegate
		{
			this.PrepareRestorePosition(player);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			this.AppearDragonInTerrain(player, ref particle, true);
		});
		stateMachineRestartDragon.AddCallback(0.5f, delegate
		{
			this.UnlockPlayer(player, particle, true);
		});
	}

	// Token: 0x0600433C RID: 17212 RVA: 0x001262CC File Offset: 0x001244CC
	public override void Revive(ProxyPlayer player)
	{
		if (GameController.instance != null)
		{
			GameController.instance.ThrowEventPMaker("Revive");
		}
		StateMachineRestartDragon stateMachineRestartDragon = base.gameObject.AddComponent<StateMachineRestartDragon>();
		GameObject particle = null;
		base.SaveStateGame(player, false);
		stateMachineRestartDragon.AddCallback(0f, delegate
		{
			this.PrepareRevive(player);
		});
		stateMachineRestartDragon.AddCallback((!CameraHelper.IsCameraScroll()) ? 0f : 0.5f, delegate
		{
			this.PrepareRestorePosition(player);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			this.AppearDragonInTerrain(player, ref particle, true);
		});
		stateMachineRestartDragon.AddCallback(0.5f, delegate
		{
			this.UnlockPlayer(player, particle, true);
		});
	}

	// Token: 0x0600433D RID: 17213 RVA: 0x0012639C File Offset: 0x0012459C
	protected override void SoundRespawn(ProxyPlayer player)
	{
		if (player == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			MasterAudio.PlaySoundAndForget("GPRespawn", 1f, null, 0f, null);
		}
	}

	// Token: 0x0600433E RID: 17214 RVA: 0x001263D8 File Offset: 0x001245D8
	protected override void RestorePositionDead(DragonCharacterController dcc)
	{
		base.RestorePositionDead(dcc);
	}

	// Token: 0x0600433F RID: 17215 RVA: 0x001263E4 File Offset: 0x001245E4
	protected override void PrepareRestorePosition(ProxyPlayer player)
	{
		if (base.HaveToRespawn(player))
		{
			player.GetDragon().SetAnimatorBool("live", true);
			player.GetDragon().ResetAnimatorTrigger("Death");
			if (base.TeleportReturnRevive)
			{
				player.GetDragon().GetInputController().IgnoreInput = true;
				base.TeleportReturnRevive.ResetRoomByDead();
				base.TeleportReturnRevive = null;
				base.ForceZoneUnsafeBySecretRoom = false;
			}
			this.RestorePositionDead(player.GetDragon());
			if (IGameController.IGCInstance.Is2DLevel)
			{
				if (base.RotationSpawnPlayer)
				{
					player.GetDragon().transform.rotation = base.RotationSpawnPlayer.transform.rotation;
				}
				player.GetDragon().transform.Rotate(Vector3.up * 90f);
			}
			base.CheckRestoreCamera(player, true);
			base.UpdateBots(player);
		}
		else
		{
			UIController.Instance.HideBlockScreen();
		}
	}

	// Token: 0x06004340 RID: 17216 RVA: 0x001264E0 File Offset: 0x001246E0
	protected override void PrepareRevive(ProxyPlayer player)
	{
		bool flag = !player.GetDragon().DragonSafePositionController.IsInWater && CameraController.Instance && !base.TeleportReturnRevive && !IGameController.IGCInstance.Is2DLevel;
		if (flag)
		{
			CameraController.Instance.SavePositionDead();
		}
		player.GetDragon().GetCollisionController().TemporallyInmuneInGUIScene(3f);
		player.GetDragon().DragonSafePositionController.IsInWater = false;
		player.GetDragon().SetAnimatorBool("live", true);
		CameraHelper.RestoreParametersCameraScrolling();
	}
}
