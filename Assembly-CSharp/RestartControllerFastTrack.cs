using System;
using UnityEngine;

// Token: 0x02000924 RID: 2340
public class RestartControllerFastTrack : IRestartController
{
	// Token: 0x0600432D RID: 17197 RVA: 0x00125DFC File Offset: 0x00123FFC
	public override void RestartPlayer(ProxyPlayer player, bool waterDeath, int damage = 0)
	{
		StateMachineRestartDragon stateMachineRestartDragon = base.gameObject.AddComponent<StateMachineRestartDragon>();
		base.SaveStateGame(player, true);
		stateMachineRestartDragon.AddCallback(0f, delegate
		{
			this.PrepareDead(player, waterDeath, damage);
		});
		stateMachineRestartDragon.AddCallback(0.3f, delegate
		{
			this.RestoreCameraOrientative(player);
		});
	}

	// Token: 0x0600432E RID: 17198 RVA: 0x00125E74 File Offset: 0x00124074
	public override void Revive(ProxyPlayer player)
	{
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
			player.GetDragon().GetCollisionController().InfiniteInmune(false);
		});
	}

	// Token: 0x0600432F RID: 17199 RVA: 0x00125F28 File Offset: 0x00124128
	protected override void RestorePositionDead(DragonCharacterController dcc)
	{
		Transform transform = UnityEngine.Object.FindObjectOfType<SpawnPlayer>().transform;
		dcc.DragonSafePositionController.RestorePositionDead(transform.position, transform.rotation);
		base.RestorePositionDead(dcc);
	}

	// Token: 0x06004330 RID: 17200 RVA: 0x00125F60 File Offset: 0x00124160
	protected override void PrepareRestorePosition(ProxyPlayer player)
	{
		player.GetDragon().SetAnimatorBool("live", true);
		this.RestorePositionDead(player.GetDragon());
		if (IGameController.IGCInstance.Is2DLevel)
		{
			player.GetDragon().transform.Rotate(Vector3.up * 90f);
		}
		base.CheckRestoreCamera(player, false);
	}

	// Token: 0x06004331 RID: 17201 RVA: 0x00125FC0 File Offset: 0x001241C0
	protected override void PrepareRevive(ProxyPlayer player)
	{
		player.GetDragon().DragonSafePositionController.IsInWater = false;
		player.GetDragon().SetAnimatorBool("live", true);
		CameraHelper.RestoreParametersCameraScrolling();
	}
}
