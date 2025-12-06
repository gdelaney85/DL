using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000BF0 RID: 3056
public class WallCannonGenericTrap : ActivationBaseItem
{
	// Token: 0x06005BB8 RID: 23480 RVA: 0x001A11BC File Offset: 0x0019F3BC
	public override void ActivateItem()
	{
		this._deltaTime = 0f;
		this._numThrowsByBurst = 0;
		this._phaseShoot = WallCannonGenericTrap.PhaseShoot.INITIAL_DELAY;
		base.ActivateItem();
	}

	// Token: 0x06005BB9 RID: 23481 RVA: 0x001A11E0 File Offset: 0x0019F3E0
	public override void DeactivateItem()
	{
		base.DeactivateItem();
	}

	// Token: 0x06005BBA RID: 23482 RVA: 0x001A11E8 File Offset: 0x0019F3E8
	private void Start()
	{
		this.InitCannon();
	}

	// Token: 0x06005BBB RID: 23483 RVA: 0x001A11F0 File Offset: 0x0019F3F0
	protected virtual void Init()
	{
		this.SpawnerAnchor = base.transform.FindChild("FireballSpawner").gameObject;
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.WALL_CANNONS);
		this.Ball = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(this.NameObjectToShoot, ResourcesFolderPathHelper.PROJECTILES)) as GameObject);
		this.Ball.CreatePool(1);
	}

	// Token: 0x06005BBC RID: 23484 RVA: 0x001A1250 File Offset: 0x0019F450
	private void InitCannon()
	{
		this.Init();
		if (this.Trigger)
		{
			this.Trigger.AddActivateItem(this);
		}
		else
		{
			this.ActivateItem();
		}
	}

	// Token: 0x06005BBD RID: 23485 RVA: 0x001A1280 File Offset: 0x0019F480
	private void OnEnable()
	{
		this._deltaTime = 0f;
		this._numThrowsByBurst = 0;
		this._phaseShoot = WallCannonGenericTrap.PhaseShoot.INITIAL_DELAY;
	}

	// Token: 0x06005BBE RID: 23486 RVA: 0x001A129C File Offset: 0x0019F49C
	private void Update()
	{
		if (!this._isEnabled)
		{
			return;
		}
		this.UpdateState();
	}

	// Token: 0x06005BBF RID: 23487 RVA: 0x001A12B0 File Offset: 0x0019F4B0
	protected void UpdateState()
	{
		switch (this._phaseShoot)
		{
		case WallCannonGenericTrap.PhaseShoot.INITIAL_DELAY:
			this.UpdateStateInitialDelay();
			break;
		case WallCannonGenericTrap.PhaseShoot.SHOOT_CHARGE:
			this.UpdateStateShootCharge();
			break;
		case WallCannonGenericTrap.PhaseShoot.SHOOT:
			this.UpdateStateShoot();
			break;
		case WallCannonGenericTrap.PhaseShoot.TIME_BETWEEN_SHOOTS:
			this.UpdateStateTimeBetweenShoots();
			break;
		case WallCannonGenericTrap.PhaseShoot.TIME_SHOOT:
			this.UpdateStateTimeShoot();
			break;
		}
	}

	// Token: 0x06005BC0 RID: 23488 RVA: 0x001A131C File Offset: 0x0019F51C
	private void UpdateStateInitialDelay()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.InitialDelay)
		{
			this._deltaTime = 0f;
			this._phaseShoot = WallCannonGenericTrap.PhaseShoot.SHOOT_CHARGE;
		}
	}

	// Token: 0x06005BC1 RID: 23489 RVA: 0x001A1354 File Offset: 0x0019F554
	private void UpdateStateShootCharge()
	{
		if (this._deltaTime == 0f)
		{
			this.ChargeParticles();
		}
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 0.5f)
		{
			this._deltaTime = 0f;
			this._phaseShoot = WallCannonGenericTrap.PhaseShoot.SHOOT;
		}
	}

	// Token: 0x06005BC2 RID: 23490 RVA: 0x001A13AC File Offset: 0x0019F5AC
	private void UpdateStateShoot()
	{
		this.Shoot();
		this._deltaTime = 0f;
		if (this._numThrowsByBurst == this.BurstShots)
		{
			this._numThrowsByBurst = 0;
			this._phaseShoot = WallCannonGenericTrap.PhaseShoot.TIME_SHOOT;
		}
		else
		{
			this._phaseShoot = WallCannonGenericTrap.PhaseShoot.TIME_BETWEEN_SHOOTS;
		}
	}

	// Token: 0x06005BC3 RID: 23491 RVA: 0x001A13F8 File Offset: 0x0019F5F8
	private void UpdateStateTimeBetweenShoots()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.BurstShotTime)
		{
			this._deltaTime = 0f;
			this._phaseShoot = WallCannonGenericTrap.PhaseShoot.SHOOT_CHARGE;
		}
	}

	// Token: 0x06005BC4 RID: 23492 RVA: 0x001A1430 File Offset: 0x0019F630
	private void UpdateStateTimeShoot()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.BurstTime)
		{
			this._deltaTime = 0f;
			this._phaseShoot = WallCannonGenericTrap.PhaseShoot.SHOOT_CHARGE;
		}
	}

	// Token: 0x06005BC5 RID: 23493 RVA: 0x001A1468 File Offset: 0x0019F668
	private void Shoot()
	{
		this._numThrowsByBurst++;
		this.SpawnFireball();
	}

	// Token: 0x06005BC6 RID: 23494 RVA: 0x001A1480 File Offset: 0x0019F680
	private void ChargeParticles()
	{
		if (this.SpawnerAnchor != null)
		{
			Vector3 position = this.SpawnerAnchor.transform.position;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_SHOT, position, Quaternion.LookRotation(this.SpawnerAnchor.transform.forward), -1);
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementWallCannon", base.transform.position, 1f, null, 0f, null);
		}
	}

	// Token: 0x06005BC7 RID: 23495 RVA: 0x001A14FC File Offset: 0x0019F6FC
	protected virtual void SpawnFireball()
	{
		if (this.SpawnerAnchor != null)
		{
			GameObject gameObject = this.Ball.Spawn(this.SpawnerAnchor.transform.position);
			if (gameObject.GetComponent<FireballTrap>())
			{
				FireballTrap component = gameObject.GetComponent<FireballTrap>();
				component.transform.rotation = Quaternion.LookRotation(this.SpawnerAnchor.transform.forward);
				component.Direction = this.SpawnerAnchor.transform.forward;
				gameObject.transform.localScale = Vector3.one * 1.2f * this.ScaleObjectToShoot;
				component.Speed = this.SpeedObjectToShoot;
				component.AliveTime = this.ObjectToShootLifeTime;
			}
			Shadow component2 = gameObject.GetComponent<Shadow>();
			if (component2)
			{
				component2.UpdateEveryFrames = this.BallShadowUpdateFrameRate;
			}
		}
	}

	// Token: 0x04004C45 RID: 19525
	private const float kTimeCharge = 0.5f;

	// Token: 0x04004C46 RID: 19526
	private const float kScaleFactor = 1.2f;

	// Token: 0x04004C47 RID: 19527
	[Tooltip("The delay to start spawning cannon balls (this will only be for the first one, after that it's ignored)")]
	public float InitialDelay;

	// Token: 0x04004C48 RID: 19528
	[Tooltip("The number of balls thrown by bursts (burst of 1 balls, burst of 3 balls, burst of 5 balls...")]
	public int BurstShots = 1;

	// Token: 0x04004C49 RID: 19529
	[Tooltip("The time between bursts (ex: burst of 3 balls and wait 3 secs)")]
	public float BurstTime = 5f;

	// Token: 0x04004C4A RID: 19530
	[Tooltip("The time between the balls in the bursts (ex: burst of 3 balls and 1 sec between balls) WARNING: Allways add 0.5 per ball shoot, since there is a particle effect needed to be shown!")]
	public float BurstShotTime = 0.5f;

	// Token: 0x04004C4B RID: 19531
	[Tooltip(" [ Optional ] Trigger that enabled and disabled the throwed")]
	public TriggerActivationGamePlayElements Trigger;

	// Token: 0x04004C4C RID: 19532
	public string NameObjectToShoot = "CannonBall";

	// Token: 0x04004C4D RID: 19533
	[Tooltip("The scale of the ball")]
	public float ScaleObjectToShoot = 1f;

	// Token: 0x04004C4E RID: 19534
	public float SpeedObjectToShoot = 7f;

	// Token: 0x04004C4F RID: 19535
	public float ObjectToShootLifeTime = 5f;

	// Token: 0x04004C50 RID: 19536
	[Tooltip("The number of every X frames that the shadow of the projectile will be updated")]
	public int BallShadowUpdateFrameRate = 30;

	// Token: 0x04004C51 RID: 19537
	private int _numThrowsByBurst;

	// Token: 0x04004C52 RID: 19538
	private float _deltaTime;

	// Token: 0x04004C53 RID: 19539
	protected GameObject Ball;

	// Token: 0x04004C54 RID: 19540
	protected GameObject SpawnerAnchor;

	// Token: 0x04004C55 RID: 19541
	private WallCannonGenericTrap.PhaseShoot _phaseShoot;

	// Token: 0x02000BF1 RID: 3057
	private enum PhaseShoot
	{
		// Token: 0x04004C57 RID: 19543
		INITIAL_DELAY,
		// Token: 0x04004C58 RID: 19544
		SHOOT_CHARGE,
		// Token: 0x04004C59 RID: 19545
		SHOOT,
		// Token: 0x04004C5A RID: 19546
		TIME_BETWEEN_SHOOTS,
		// Token: 0x04004C5B RID: 19547
		TIME_SHOOT
	}
}
