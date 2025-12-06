using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x0200091D RID: 2333
public class IRestartController : MonoBehaviour
{
	// Token: 0x17000879 RID: 2169
	// (get) Token: 0x06004266 RID: 16998 RVA: 0x00121680 File Offset: 0x0011F880
	// (set) Token: 0x06004265 RID: 16997 RVA: 0x00121674 File Offset: 0x0011F874
	public bool ForceZoneUnsafeBySecretRoom { get; set; }

	// Token: 0x1700087A RID: 2170
	// (get) Token: 0x06004268 RID: 17000 RVA: 0x00121694 File Offset: 0x0011F894
	// (set) Token: 0x06004267 RID: 16999 RVA: 0x00121688 File Offset: 0x0011F888
	public RoomController TeleportReturnRevive { get; set; }

	// Token: 0x1700087B RID: 2171
	// (get) Token: 0x0600426A RID: 17002 RVA: 0x001216A8 File Offset: 0x0011F8A8
	// (set) Token: 0x06004269 RID: 17001 RVA: 0x0012169C File Offset: 0x0011F89C
	public Vector3 LastSafePosition { get; set; }

	// Token: 0x1700087C RID: 2172
	// (get) Token: 0x0600426C RID: 17004 RVA: 0x001216BC File Offset: 0x0011F8BC
	// (set) Token: 0x0600426B RID: 17003 RVA: 0x001216B0 File Offset: 0x0011F8B0
	public Quaternion LastSafeRotation { get; set; }

	// Token: 0x1700087D RID: 2173
	// (get) Token: 0x0600426E RID: 17006 RVA: 0x001216D0 File Offset: 0x0011F8D0
	// (set) Token: 0x0600426D RID: 17005 RVA: 0x001216C4 File Offset: 0x0011F8C4
	public Quaternion RotationDefaultCamera { get; set; }

	// Token: 0x1700087E RID: 2174
	// (get) Token: 0x06004270 RID: 17008 RVA: 0x001216E4 File Offset: 0x0011F8E4
	// (set) Token: 0x0600426F RID: 17007 RVA: 0x001216D8 File Offset: 0x0011F8D8
	public GameObject RotationSpawnPlayer { get; set; }

	// Token: 0x06004271 RID: 17009 RVA: 0x001216EC File Offset: 0x0011F8EC
	public virtual void Init()
	{
		this.ForceZoneUnsafeBySecretRoom = false;
		this.LastSafePosition = Vector3.zero;
		this.LastSafeRotation = Quaternion.identity;
		this.RotationDefaultCamera = Quaternion.identity;
	}

	// Token: 0x06004272 RID: 17010 RVA: 0x00121724 File Offset: 0x0011F924
	public virtual void RestartPlayer(ProxyPlayer player, bool waterDeath, int damage = 0)
	{
	}

	// Token: 0x06004273 RID: 17011 RVA: 0x00121728 File Offset: 0x0011F928
	public virtual void Revive(ProxyPlayer player)
	{
	}

	// Token: 0x06004274 RID: 17012 RVA: 0x0012172C File Offset: 0x0011F92C
	protected virtual void PrepareRevive(ProxyPlayer player)
	{
	}

	// Token: 0x06004275 RID: 17013 RVA: 0x00121730 File Offset: 0x0011F930
	public void SetForcePosition(Transform safePositionOverride)
	{
		this._safePositionOverride = safePositionOverride;
	}

	// Token: 0x06004276 RID: 17014 RVA: 0x0012173C File Offset: 0x0011F93C
	public void ResetPosition()
	{
		this.RestorePositionDead(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon());
	}

	// Token: 0x06004277 RID: 17015 RVA: 0x00121754 File Offset: 0x0011F954
	public void StopTimerByDead()
	{
		if (this.TeleportReturnRevive)
		{
			this.TeleportReturnRevive.StopTimer();
		}
	}

	// Token: 0x06004278 RID: 17016 RVA: 0x00121774 File Offset: 0x0011F974
	protected virtual void RestorePositionDead(DragonCharacterController dcc)
	{
		dcc.transform.rotation = dcc.DragonSafePositionController.GetSafeRotation();
		this.RestorePosition(dcc);
		dcc.transform.setPositionInGround();
		dcc.DragonMovementController.ResetMovement();
	}

	// Token: 0x06004279 RID: 17017 RVA: 0x001217B4 File Offset: 0x0011F9B4
	protected void RestorePosition(DragonCharacterController dcc)
	{
		Vector3 vector = dcc.DragonSafePositionController.GetSafePosition();
		Vector3 a = (!IGameController.IGCInstance.Is2DLevel) ? dcc.transform.forward : Vector3.right;
		Vector3 position = vector - a * 2f;
		dcc.transform.position = position;
		if (!PhysicsHelper.IsCollisionTerrain(dcc.transform, 0f) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f) || !dcc.DragonSafePositionController.DragonIsInsideSafeZone(true))
		{
			position = vector + a * 2f;
			dcc.transform.position = position;
			if (!PhysicsHelper.IsCollisionTerrain(dcc.transform, 0f) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f) || !dcc.DragonSafePositionController.DragonIsInsideSafeZone(true))
			{
				dcc.transform.position = vector;
			}
		}
		if (IGameController.IGCInstance.ForceRespawnWithoutOffset)
		{
			dcc.transform.position = vector;
		}
		if (!PhysicsHelper.IsGroundCollision(vector, 2f))
		{
			bool minDistanceSafepositions = dcc.DragonSafePositionController.GetMinDistanceSafepositions(ref vector);
			if (minDistanceSafepositions)
			{
				vector = PhysicsHelper.GetGroundCollision(vector);
				dcc.transform.position = vector;
			}
		}
		if (this._safePositionOverride != null)
		{
			dcc.transform.position = this._safePositionOverride.transform.position;
			dcc.transform.rotation = this._safePositionOverride.transform.rotation;
		}
	}

	// Token: 0x0600427A RID: 17018 RVA: 0x0012194C File Offset: 0x0011FB4C
	protected void UpdateBots(ProxyPlayer player)
	{
		if (player.GetDragon().IsBot)
		{
			player.GetDragon().GetComponent<DragonMovementControllerBot>().ResetPathInPosition();
		}
	}

	// Token: 0x0600427B RID: 17019 RVA: 0x0012197C File Offset: 0x0011FB7C
	protected void SaveStateGame(ProxyPlayer player, bool saveCamera)
	{
		bool isInWater = player.GetDragon().DragonSafePositionController.IsInWater;
		player.GetDragon().DragonSafePositionController.IsInWater = true;
		player.GetDragon().GetInputController().IgnoreInput = true;
		if (CameraController.Instance && (saveCamera || !isInWater))
		{
			CameraController.Instance.SavePositionDead();
		}
	}

	// Token: 0x0600427C RID: 17020 RVA: 0x001219E4 File Offset: 0x0011FBE4
	protected virtual void PrepareDead(ProxyPlayer player, bool waterDeath, int damage)
	{
		if (player.GetDragon() == null)
		{
			return;
		}
		bool needChangeCamera = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		int lifes = PrototypeHelper.GetLifes(player);
		if (lifes > 0)
		{
			if (player.GetDragon() == base.GetComponent<DragonCharacterController>())
			{
				MasterAudio.PlaySoundAndForget("GPDragonDeath", 1f, null, 0f, null);
			}
			if (waterDeath)
			{
				this.CreateParticlesWater(player);
			}
			bool takeDamage = !PrototypeHelper.IsRaceType() && waterDeath;
			this.CheckTakeDamage(player, takeDamage, damage);
			CameraHelper.PrepareCamerasByWaterDead(player, needChangeCamera);
		}
		CameraHelper.PrepareWaterCamera(player, true);
	}

	// Token: 0x0600427D RID: 17021 RVA: 0x00121A94 File Offset: 0x0011FC94
	protected void RestoreCameraOrientative(ProxyPlayer player)
	{
		if (player.GetDragon() == null)
		{
			return;
		}
		bool needChangeCamera = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		CameraHelper.RestoreKinematicCamera(needChangeCamera);
	}

	// Token: 0x0600427E RID: 17022 RVA: 0x00121AD4 File Offset: 0x0011FCD4
	protected virtual void PrepareRestorePosition(ProxyPlayer player)
	{
	}

	// Token: 0x0600427F RID: 17023 RVA: 0x00121AD8 File Offset: 0x0011FCD8
	protected bool HaveToRespawn(ProxyPlayer player)
	{
		int lifes = PrototypeHelper.GetLifes(player);
		return lifes >= 1 || UserState.Instance.CurrentLevel == 1;
	}

	// Token: 0x06004280 RID: 17024 RVA: 0x00121B04 File Offset: 0x0011FD04
	protected void AppearDragonInTerrain(ProxyPlayer player, ref GameObject particle, bool needCheckLive)
	{
		if (player.GetDragon() == null)
		{
			return;
		}
		if (!needCheckLive || this.HaveToRespawn(player))
		{
			particle = (UnityEngine.Object.Instantiate(ResourcesEx.Load("tornado_spawn"), player.GetDragon().transform.position, Quaternion.identity) as GameObject);
			if (player != null)
			{
				this.SoundRespawn(player);
			}
			player.GetDragon().DragonSafePositionController.IsInWater = false;
			UIController.Instance.HideBlockScreen();
		}
	}

	// Token: 0x06004281 RID: 17025 RVA: 0x00121B88 File Offset: 0x0011FD88
	protected virtual void SoundRespawn(ProxyPlayer player)
	{
	}

	// Token: 0x06004282 RID: 17026 RVA: 0x00121B8C File Offset: 0x0011FD8C
	protected void UnlockPlayer(ProxyPlayer player, GameObject particle, bool needCheckLife)
	{
		if (player.GetDragon() == null)
		{
			return;
		}
		if (!needCheckLife || this.HaveToRespawn(player))
		{
			if (particle != null)
			{
				particle.GetComponentInChildren<ParticleSystem>().Stop();
				UnityEngine.Object.Destroy(particle, 1f);
			}
			if (player != null)
			{
				player.GetDragon().GetInputController().IgnoreInput = false;
			}
		}
	}

	// Token: 0x06004283 RID: 17027 RVA: 0x00121BF8 File Offset: 0x0011FDF8
	protected void CheckRestoreCamera(ProxyPlayer player, bool needCheckLife)
	{
		if (!needCheckLife || this.HaveToRespawn(player))
		{
			bool flag = player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (flag)
			{
				if (!CameraController.Instance)
				{
					base.StartCoroutine(this.ResetCamera(player));
				}
				else
				{
					CameraController.Instance.RestorePositionDead(false);
				}
			}
			CameraHelper.RestoreTriggerCameraOld(flag);
			CameraHelper.PrepareWaterCamera(player, false);
		}
	}

	// Token: 0x06004284 RID: 17028 RVA: 0x00121C74 File Offset: 0x0011FE74
	protected IEnumerator ResetCamera(ProxyPlayer player)
	{
		yield return new WaitForSeconds(0.4f);
		Vector3 eulerAngles = this.RotationDefaultCamera.eulerAngles;
		eulerAngles.z = 0f;
		Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
		if (Camera.main.transform.GetComponent<CameraOrientativeTrigger>())
		{
			Camera.main.transform.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = true;
		}
		yield break;
	}

	// Token: 0x06004285 RID: 17029 RVA: 0x00121C90 File Offset: 0x0011FE90
	private void CheckTakeDamage(ProxyPlayer player, bool takeDamage, int damage)
	{
		if (takeDamage)
		{
			player.GetDragon().GetCollisionController().FellIntoWater(damage);
		}
	}

	// Token: 0x06004286 RID: 17030 RVA: 0x00121CAC File Offset: 0x0011FEAC
	protected void CreateParticlesWater(ProxyPlayer player)
	{
		GameObject obj = UnityEngine.Object.Instantiate(ResourcesEx.Load("deathWater"), player.GetDragon().transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject;
		GameObject obj2 = UnityEngine.Object.Instantiate(ResourcesEx.Load("water_explosion"), player.GetDragon().transform.position, player.GetDragon().transform.rotation) as GameObject;
		UnityEngine.Object.Destroy(obj2, 5f);
		UnityEngine.Object.Destroy(obj, 5f);
	}

	// Token: 0x040034B6 RID: 13494
	private const float kOfffsetRaycast = 2f;

	// Token: 0x040034B7 RID: 13495
	protected const float kTimeDelayPreparation = 0f;

	// Token: 0x040034B8 RID: 13496
	protected const float kTimeDelayCameraOriented = 0.3f;

	// Token: 0x040034B9 RID: 13497
	protected const float kTimeDelayRestorePosition = 1f;

	// Token: 0x040034BA RID: 13498
	protected const float kTimeDelayAppearParticle = 0.3f;

	// Token: 0x040034BB RID: 13499
	protected const float kTimeDelayUnlockControls = 0.5f;

	// Token: 0x040034BC RID: 13500
	protected const float kTimeDelayRevive = 0.5f;

	// Token: 0x040034BD RID: 13501
	private Transform _safePositionOverride;
}
