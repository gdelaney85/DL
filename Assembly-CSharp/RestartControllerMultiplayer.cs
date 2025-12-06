using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000925 RID: 2341
public class RestartControllerMultiplayer : IRestartController
{
	// Token: 0x06004333 RID: 17203 RVA: 0x00125FFC File Offset: 0x001241FC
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
		stateMachineRestartDragon.AddCallback(1f, delegate
		{
			this.AppearDragonInTerrain(player, ref particle, false);
		});
		stateMachineRestartDragon.AddCallback(0.5f, delegate
		{
			this.UnlockPlayer(player, particle, false);
		});
	}

	// Token: 0x06004334 RID: 17204 RVA: 0x001260C0 File Offset: 0x001242C0
	public override void Revive(ProxyPlayer player)
	{
	}

	// Token: 0x06004335 RID: 17205 RVA: 0x001260C4 File Offset: 0x001242C4
	protected override void SoundRespawn(ProxyPlayer player)
	{
		if (player == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			MasterAudio.PlaySoundAndForget("GPRespawn", 1f, null, 0f, null);
		}
	}

	// Token: 0x06004336 RID: 17206 RVA: 0x00126100 File Offset: 0x00124300
	protected override void RestorePositionDead(DragonCharacterController dcc)
	{
		base.RestorePositionDead(dcc);
	}

	// Token: 0x06004337 RID: 17207 RVA: 0x0012610C File Offset: 0x0012430C
	protected override void PrepareDead(ProxyPlayer player, bool waterDeath, int damage)
	{
		bool needChangeCamera = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (player.GetDragon() == base.GetComponent<DragonCharacterController>())
		{
			MasterAudio.PlaySoundAndForget("GPDragonDeath", 1f, null, 0f, null);
		}
		if (waterDeath)
		{
			base.CreateParticlesWater(player);
		}
		CameraHelper.PrepareCamerasByWaterDead(player, needChangeCamera);
		CameraHelper.PrepareWaterCamera(player, true);
	}

	// Token: 0x06004338 RID: 17208 RVA: 0x00126184 File Offset: 0x00124384
	protected override void PrepareRestorePosition(ProxyPlayer player)
	{
		if (player.GetDragon() == null)
		{
			return;
		}
		player.GetDragon().SetAnimatorBool("live", true);
		this.RestorePositionDead(player.GetDragon());
		base.UpdateBots(player);
		base.CheckRestoreCamera(player, false);
	}
}
