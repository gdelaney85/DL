using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000BF2 RID: 3058
public class WallCannonTrap : MonoBehaviour
{
	// Token: 0x06005BC9 RID: 23497 RVA: 0x001A1650 File Offset: 0x0019F850
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.WALL_CANNONS);
		this.Init();
	}

	// Token: 0x06005BCA RID: 23498 RVA: 0x001A1664 File Offset: 0x0019F864
	protected virtual void Init()
	{
		this.Ball = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(this.NameObjectToShoot, ResourcesFolderPathHelper.PROJECTILES)) as GameObject);
		this.Ball.CreatePool(1);
	}

	// Token: 0x06005BCB RID: 23499 RVA: 0x001A16A0 File Offset: 0x0019F8A0
	private void CheckStateDelay()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.DelayFirst)
		{
			this._newState = WallCannonTrap.Phase.THROW_BALL;
			this._currentState = WallCannonTrap.Phase.SHOOT_PARTICLES;
		}
	}

	// Token: 0x06005BCC RID: 23500 RVA: 0x001A16D4 File Offset: 0x0019F8D4
	private void ShootParticles()
	{
		this.ChargeParticles();
		this._deltaTime = 0f;
		this._currentState = WallCannonTrap.Phase.WAIT_SHOOT_BALL;
		this._newState = WallCannonTrap.Phase.THROW_BALL;
		this._maxTimeWaiting = 0.5f;
	}

	// Token: 0x06005BCD RID: 23501 RVA: 0x001A170C File Offset: 0x0019F90C
	private void CheckWaitingState()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._maxTimeWaiting)
		{
			this._currentState = this._newState;
			this._deltaTime = 0f;
		}
	}

	// Token: 0x06005BCE RID: 23502 RVA: 0x001A1754 File Offset: 0x0019F954
	private void ShootBall()
	{
		this._numThrowsByBurst++;
		this.SpawnFireball();
		this._deltaTime = 0f;
		this._currentState = WallCannonTrap.Phase.WAIT_SHOOT_BALL;
		if (this._numThrowsByBurst % this.NumThrowsByBurst == 0)
		{
			this._newState = WallCannonTrap.Phase.SHOOT_PARTICLES;
			this._maxTimeWaiting = Mathf.Max(this.TimeBetweenBurst - 0.5f, 0f);
		}
		else if (this.TimeBetweenBallsInBurst < 0.5f)
		{
			this._newState = WallCannonTrap.Phase.THROW_BALL;
			this._maxTimeWaiting = this.TimeBetweenBallsInBurst;
		}
		else
		{
			this._newState = WallCannonTrap.Phase.SHOOT_PARTICLES;
			this._maxTimeWaiting = Mathf.Max(this.TimeBetweenBallsInBurst - 0.5f, 0f);
		}
	}

	// Token: 0x06005BCF RID: 23503 RVA: 0x001A180C File Offset: 0x0019FA0C
	protected void CheckState()
	{
		switch (this._currentState)
		{
		case WallCannonTrap.Phase.DELAY:
			this.CheckStateDelay();
			break;
		case WallCannonTrap.Phase.SHOOT_PARTICLES:
			this.ShootParticles();
			break;
		case WallCannonTrap.Phase.WAIT_SHOOT_BALL:
			this.CheckWaitingState();
			break;
		case WallCannonTrap.Phase.THROW_BALL:
			this.ShootBall();
			break;
		}
	}

	// Token: 0x06005BD0 RID: 23504 RVA: 0x001A1868 File Offset: 0x0019FA68
	private void ChargeParticles()
	{
		if (this.SpawnerAnchor != null)
		{
			Vector3 position = this.SpawnerAnchor.transform.position;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_SHOT, position, Quaternion.LookRotation(this.SpawnerAnchor.transform.forward), -1);
		}
	}

	// Token: 0x06005BD1 RID: 23505 RVA: 0x001A18BC File Offset: 0x0019FABC
	private void Update()
	{
		this.CheckState();
	}

	// Token: 0x06005BD2 RID: 23506 RVA: 0x001A18C4 File Offset: 0x0019FAC4
	protected virtual void SpawnFireball()
	{
		if (this.SpawnerAnchor != null)
		{
			GameObject gameObject = this.Ball.Spawn(this.SpawnerAnchor.transform.position);
			FireballTrap component = gameObject.GetComponent<FireballTrap>();
			if (component)
			{
				component.transform.rotation = Quaternion.LookRotation(this.SpawnerAnchor.transform.forward);
				component.Direction = this.SpawnerAnchor.transform.forward;
				component.transform.localScale = Vector3.one * 1.2f * this.CannonBallScale;
				component.AliveTime = this.LifeTime;
				component.Speed = this.Speed;
			}
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementWallCannon", base.transform.position, 1f, null, 0f, null);
			Shadow component2 = gameObject.GetComponent<Shadow>();
			if (component2)
			{
				component2.UpdateEveryFrames = this.BallShadowUpdateFrameRate;
			}
		}
	}

	// Token: 0x04004C5C RID: 19548
	private const float kMaxTimeWaiting = 0.5f;

	// Token: 0x04004C5D RID: 19549
	private const float kSizeBall = 1.2f;

	// Token: 0x04004C5E RID: 19550
	[Tooltip("The anchor point where the projectiles are gonna be spawned from")]
	public GameObject SpawnerAnchor;

	// Token: 0x04004C5F RID: 19551
	[Tooltip("The delay to start spawning projectiles (only be for the first one)")]
	public float DelayFirst = 3f;

	// Token: 0x04004C60 RID: 19552
	[Tooltip("The number of projectiles thrown by bursts")]
	public int NumThrowsByBurst = 1;

	// Token: 0x04004C61 RID: 19553
	[Tooltip("The time between last shot and next initial shot")]
	public float TimeBetweenBurst = 3f;

	// Token: 0x04004C62 RID: 19554
	[Tooltip("The time between the projectiles in the bursts (MINIMUM 0,5s)")]
	public float TimeBetweenBallsInBurst = 0.5f;

	// Token: 0x04004C63 RID: 19555
	[Tooltip("The scale of the projectile")]
	public float CannonBallScale = 1f;

	// Token: 0x04004C64 RID: 19556
	private int _numThrowsByBurst;

	// Token: 0x04004C65 RID: 19557
	protected GameObject Ball;

	// Token: 0x04004C66 RID: 19558
	public string NameObjectToShoot = "CannonBall";

	// Token: 0x04004C67 RID: 19559
	[Tooltip("The number of every X frames that the shadow of the projectile will be updated")]
	public int BallShadowUpdateFrameRate = 30;

	// Token: 0x04004C68 RID: 19560
	[Tooltip("Max Time before explosion")]
	public float LifeTime = 5f;

	// Token: 0x04004C69 RID: 19561
	[Tooltip("Speed of projectile")]
	public float Speed = 5f;

	// Token: 0x04004C6A RID: 19562
	private float _deltaTime;

	// Token: 0x04004C6B RID: 19563
	private float _maxTimeWaiting;

	// Token: 0x04004C6C RID: 19564
	private WallCannonTrap.Phase _newState;

	// Token: 0x04004C6D RID: 19565
	private WallCannonTrap.Phase _currentState;

	// Token: 0x02000BF3 RID: 3059
	private enum Phase
	{
		// Token: 0x04004C6F RID: 19567
		DELAY,
		// Token: 0x04004C70 RID: 19568
		SHOOT_PARTICLES,
		// Token: 0x04004C71 RID: 19569
		WAIT_SHOOT_BALL,
		// Token: 0x04004C72 RID: 19570
		THROW_BALL
	}
}
