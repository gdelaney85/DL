using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C7C RID: 3196
public class MortarBall : DamageObject
{
	// Token: 0x06005F60 RID: 24416 RVA: 0x001B8C04 File Offset: 0x001B6E04
	public void Init(float timeMovement, float height, float blastRadius, Vector3 targetPoint, Vector3 initPoint)
	{
		this._timeMovement = timeMovement;
		this._height = height;
		this._blastRadius = blastRadius;
		this._targetPoint = targetPoint;
		this._initPoint = initPoint;
		this._frameToResult = 0;
		this._collider = base.GetComponent<Collider>();
		this._collider.enabled = false;
		this._phase = MortarBall.STATE.IN_MOVEMENT;
		MasterAudio.PlaySoundAndForget("GPBombFall", 1f, null, 0f, null);
	}

	// Token: 0x06005F61 RID: 24417 RVA: 0x001B8C7C File Offset: 0x001B6E7C
	private void CheckEnableCollider()
	{
		if (this._deltaTimeEnableCollider >= 0f)
		{
			this._deltaTimeEnableCollider += Time.deltaTime;
			if (this._deltaTimeEnableCollider >= 0.5f)
			{
				this._collider.enabled = true;
				this._deltaTimeEnableCollider = -1f;
			}
		}
	}

	// Token: 0x06005F62 RID: 24418 RVA: 0x001B8CD4 File Offset: 0x001B6ED4
	private void Movement()
	{
		this._deltaTime += Time.deltaTime;
		if (this.MeshBall != null)
		{
			this.MeshBall.transform.Rotate(-base.transform.right * Time.deltaTime * 360f * 5f);
		}
		if (this._deltaTime >= this._timeMovement)
		{
			this.MyRigidbody.MovePosition(this._targetPoint);
			this.Explosion();
		}
		else
		{
			Vector3 vector = Vector3.Lerp(this._initPoint, this._targetPoint, HelperEaseCurves.GetLerpLinear(this._deltaTime, this._timeMovement));
			vector += Mathf.Sin(3.1415927f * HelperEaseCurves.GetLerpLinear(this._deltaTime, this._timeMovement)) * this._height * Vector3.up;
			this.MyRigidbody.MovePosition(vector);
		}
	}

	// Token: 0x06005F63 RID: 24419 RVA: 0x001B8DD4 File Offset: 0x001B6FD4
	private void CheckFramesExplosion()
	{
		switch (this._frameToResult)
		{
		case 1:
			this._frameToResult++;
			break;
		case 2:
			this.CheckExplosionBoxes();
			break;
		case 3:
			this.CheckExplosionEnemies();
			break;
		case 4:
			this.CheckExplosionBreakableBlocks();
			break;
		case 5:
			this.CheckExplosionBrokenPlatforms();
			break;
		case 6:
			this.CheckEndExplosion();
			break;
		}
	}

	// Token: 0x06005F64 RID: 24420 RVA: 0x001B8E58 File Offset: 0x001B7058
	private void CheckStatesPhysics()
	{
		MortarBall.STATE phase = this._phase;
		if (phase == MortarBall.STATE.IN_MOVEMENT)
		{
			this.Movement();
			this.CheckEnableCollider();
		}
	}

	// Token: 0x06005F65 RID: 24421 RVA: 0x001B8E8C File Offset: 0x001B708C
	private void CheckStatesExplosion()
	{
		MortarBall.STATE phase = this._phase;
		if (phase == MortarBall.STATE.EXPLODED_RESULTS)
		{
			this.CheckFramesExplosion();
		}
	}

	// Token: 0x06005F66 RID: 24422 RVA: 0x001B8EB8 File Offset: 0x001B70B8
	private bool IsInsideExplosion(Vector3 target, Vector3 startPosition, float radius)
	{
		return Vector3.SqrMagnitude(target - startPosition) < radius;
	}

	// Token: 0x06005F67 RID: 24423 RVA: 0x001B8ECC File Offset: 0x001B70CC
	private void CheckExplosionBoxes()
	{
		Vector3 position = base.transform.position;
		List<Box> boxes = IGameController.IGCInstance.GetBoxes();
		float radius = this._blastRadius * this._blastRadius;
		for (int i = 0; i < boxes.Count; i++)
		{
			if (boxes[i] && this.IsInsideExplosion(boxes[i].transform.position, position, radius))
			{
				boxes[i].OnHitInBox(false);
			}
		}
		this._frameToResult++;
	}

	// Token: 0x06005F68 RID: 24424 RVA: 0x001B8F60 File Offset: 0x001B7160
	private void CheckExplosionEnemies()
	{
		Vector3 position = base.transform.position;
		float radius = this._blastRadius * this._blastRadius;
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		for (int i = 0; i < enemies.Count; i++)
		{
			IEnemy enemy = enemies[i];
			if (enemy && this.IsInsideExplosion(enemy.transform.position, position, radius) && enemy.GetEnemyType() != EnemyType.KICKING_BOMB)
			{
				if (enemy.Tier != IEnemy.EnemyTier.TBOSS)
				{
					enemy.InstantDeath();
				}
				else
				{
					enemy.TakesDamage(IGameController.IGCInstance.PlayerControllerProxyRef, IEnemy.Hit.PROJECTILE, this.AttackPower);
				}
			}
		}
		this._frameToResult++;
	}

	// Token: 0x06005F69 RID: 24425 RVA: 0x001B9024 File Offset: 0x001B7224
	private void CheckExplosionBreakableBlocks()
	{
		Vector3 position = base.transform.position;
		List<BreakableBlock> breakableBlocks = IGameController.IGCInstance.GetBreakableBlocks();
		float radius = this._blastRadius * this._blastRadius;
		for (int i = 0; i < breakableBlocks.Count; i++)
		{
			if (this.IsInsideExplosion(breakableBlocks[i].transform.position, position, radius))
			{
				breakableBlocks[i].Break();
			}
		}
		this._frameToResult++;
	}

	// Token: 0x06005F6A RID: 24426 RVA: 0x001B90A8 File Offset: 0x001B72A8
	private void CheckExplosionBrokenPlatforms()
	{
		Vector3 position = base.transform.position;
		float radius = this._blastRadius * this._blastRadius;
		List<PlatformDisappear> platformsDisappear = IGameController.IGCInstance.GetPlatformsDisappear();
		for (int i = 0; i < platformsDisappear.Count; i++)
		{
			if (this.IsInsideExplosion(platformsDisappear[i].transform.position, position, radius))
			{
				platformsDisappear[i].ActivatePlatform();
			}
		}
		this._frameToResult++;
	}

	// Token: 0x06005F6B RID: 24427 RVA: 0x001B912C File Offset: 0x001B732C
	private void CheckEndExplosion()
	{
		this._phase = MortarBall.STATE.END;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06005F6C RID: 24428 RVA: 0x001B9144 File Offset: 0x001B7344
	public void Explosion()
	{
		this._phase = MortarBall.STATE.EXPLOTED;
		this._phase = MortarBall.STATE.EXPLODED_RESULTS;
		this._frameToResult++;
		Vector3 position = base.transform.position;
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, position, Quaternion.LookRotation(Vector3.up), -1);
		}
	}

	// Token: 0x06005F6D RID: 24429 RVA: 0x001B91A4 File Offset: 0x001B73A4
	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") && !other.isTrigger && this._phase == MortarBall.STATE.IN_MOVEMENT)
		{
			if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
			{
				MasterAudio.PlaySoundAndForget("BossEp10Shield", 1f, null, 0f, null);
			}
			else
			{
				MasterAudio.PlaySoundAndForget("EFExplosion", 1f, null, 0f, null);
			}
			this.Explosion();
		}
	}

	// Token: 0x06005F6E RID: 24430 RVA: 0x001B923C File Offset: 0x001B743C
	private void FixedUpdate()
	{
		this.CheckStatesPhysics();
	}

	// Token: 0x06005F6F RID: 24431 RVA: 0x001B9244 File Offset: 0x001B7444
	private void Update()
	{
		this.CheckStatesExplosion();
	}

	// Token: 0x0400502D RID: 20525
	private const float kMaxTimeRecoverCollider = 0.5f;

	// Token: 0x0400502E RID: 20526
	private const float kSpeedRotation = 360f;

	// Token: 0x0400502F RID: 20527
	private const float kMaxRotationPerSeconds = 5f;

	// Token: 0x04005030 RID: 20528
	public GameObject MeshBall;

	// Token: 0x04005031 RID: 20529
	public Rigidbody MyRigidbody;

	// Token: 0x04005032 RID: 20530
	private float _timeMovement;

	// Token: 0x04005033 RID: 20531
	private float _height;

	// Token: 0x04005034 RID: 20532
	private float _blastRadius;

	// Token: 0x04005035 RID: 20533
	private Vector3 _targetPoint = Vector3.zero;

	// Token: 0x04005036 RID: 20534
	private Vector3 _initPoint = Vector3.zero;

	// Token: 0x04005037 RID: 20535
	private int _frameToResult;

	// Token: 0x04005038 RID: 20536
	private float _deltaTimeEnableCollider;

	// Token: 0x04005039 RID: 20537
	private float _deltaTime;

	// Token: 0x0400503A RID: 20538
	private Collider _collider;

	// Token: 0x0400503B RID: 20539
	private MortarBall.STATE _phase;

	// Token: 0x02000C7D RID: 3197
	private enum STATE
	{
		// Token: 0x0400503D RID: 20541
		NONE,
		// Token: 0x0400503E RID: 20542
		IN_MOVEMENT,
		// Token: 0x0400503F RID: 20543
		EXPLOTED,
		// Token: 0x04005040 RID: 20544
		EXPLODED_RESULTS,
		// Token: 0x04005041 RID: 20545
		END
	}
}
