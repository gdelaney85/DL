using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009EF RID: 2543
public class SamuraiBoss : IEnemy
{
	// Token: 0x170008C8 RID: 2248
	// (get) Token: 0x06004B42 RID: 19266 RVA: 0x00150F70 File Offset: 0x0014F170
	private bool IsStunned
	{
		get
		{
			return this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Stun;
		}
	}

	// Token: 0x06004B43 RID: 19267 RVA: 0x00150F80 File Offset: 0x0014F180
	protected override void Start()
	{
		base.Start();
		this._angrySamurai = (this._behaviorController.ActiveBehavior as AngrySamuraiBossBehaviour);
		this._shurikenStateSamurai = (this._behaviorController.PassiveBehavior as ShurikenSamuraiBossBehaviour);
		this._samuraiBossStun = (this._behaviorController.StunnedBehavior as SamuraiBossStunBehaviour);
		this.HitByPlayerCollider.SetOverrideImpactForce(5f);
		this.HitByPlayerCollider.SetGetDirectionCallback(new EnemyCollision.GetDirection(this.GetDirectionHit));
	}

	// Token: 0x06004B44 RID: 19268 RVA: 0x00150FFC File Offset: 0x0014F1FC
	public void InitParameters(int numberShurikens, int numberWaves, int numberShurikensFollowingPlayer, int numberWavesFollowingPlayer, float prechargeTime, float staticRotationTime, float jumpTime, float speedMovement, float accelTime, float maxRotation, float timeToFollowPlayer, float delayBeforeRotation, float timeRotatingBeforeThrowShuriken, float delayBetweenWaves, float delayBetweenShurikens, bool isInCircleFormation, float delayBetweenWavesFollowingPlayer, float delayBetweenShurikenFollowingPlayer, string nameProjectile, float velocityShuriken, float lifeTimeShuriken, float timeStunned, Vector3 endPoint, Action callbackHit, CoreographySamurai.ChargingShuriken needChargeShuriken)
	{
		this._shurikenStateSamurai.SetParameters(delayBeforeRotation, timeRotatingBeforeThrowShuriken, delayBetweenWaves, delayBetweenShurikens, delayBetweenWavesFollowingPlayer, delayBetweenShurikenFollowingPlayer, numberWaves, numberShurikens, numberWavesFollowingPlayer, numberShurikensFollowingPlayer, isInCircleFormation, nameProjectile, velocityShuriken, lifeTimeShuriken, new Action(this.FinishThrowShuriken));
		this._samuraiBossStun.SetParameters(timeStunned, jumpTime, staticRotationTime, endPoint, new SamuraiBossStunBehaviour.CallbackRecoverStun(this.RecoverStun), new SamuraiBoss.SetInvulnerableCallback(this.SetInvulnerable), new Action(this.CheckHitPlayer));
		this._needSpawnShuriken = needChargeShuriken;
		this._targetPoint = endPoint;
		this._angrySamurai.SetParameters(accelTime, speedMovement, maxRotation, timeToFollowPlayer, prechargeTime, staticRotationTime, new Action(this.HitWall));
		this._callbackHit = callbackHit;
	}

	// Token: 0x06004B45 RID: 19269 RVA: 0x001510AC File Offset: 0x0014F2AC
	private Vector3 GetDirectionHit(ref bool updateDirection)
	{
		Vector3 result = Vector3.zero;
		if (this.ParentHitPoints != null)
		{
			updateDirection = true;
			Vector3 position = this._player.GetDragon().transform.position;
			updateDirection = true;
			float num = 1E+11f;
			int childCount = this.ParentHitPoints.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Vector3 position2 = this.ParentHitPoints.GetChild(i).position;
				position2.y = position.y;
				Vector3 vector = position2 - position;
				float num2 = Vector3.SqrMagnitude(vector);
				if (num2 < num)
				{
					num = num2;
					result = vector;
				}
			}
		}
		return result;
	}

	// Token: 0x06004B46 RID: 19270 RVA: 0x00151158 File Offset: 0x0014F358
	private void CheckHitPlayer()
	{
		DragonCharacterController dragon = this._player.GetDragon();
		Vector3 position = dragon.transform.position;
		Vector3 position2 = base.transform.position;
		if (position.y - position2.y < 1f && Vector3.SqrMagnitude(position - position2) < 9f && dragon.PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
		{
			dragon.GetCollisionController().HitByEnemyProjectile(position - base.transform.position, base.gameObject, this.AttackPower);
		}
	}

	// Token: 0x06004B47 RID: 19271 RVA: 0x001511F8 File Offset: 0x0014F3F8
	public override void TakesDamage(int damage)
	{
	}

	// Token: 0x06004B48 RID: 19272 RVA: 0x001511FC File Offset: 0x0014F3FC
	private void SetInvulnerable(bool invulnerable)
	{
		this._invulnerable = invulnerable;
		if (this._invulnerable)
		{
			if (!this._shieldBoss)
			{
				this._shieldBoss = (UnityEngine.Object.Instantiate(Resources.Load("Shield_boss"), Vector3.zero, Quaternion.identity) as GameObject);
				this._shieldBoss.transform.SetParent(this.EnemyVisual.transform);
				this._shieldBoss.transform.localPosition = Vector3.up * 1.75f;
				this._shieldBoss.transform.localScale = Vector3.one * 2f;
			}
			if (!this._shieldBoss.activeSelf)
			{
				this._shieldBoss.SetActive(true);
			}
		}
		else if (this._shieldBoss && this._shieldBoss.activeSelf)
		{
			this._shieldBoss.SetActive(false);
		}
	}

	// Token: 0x06004B49 RID: 19273 RVA: 0x001512F8 File Offset: 0x0014F4F8
	private void HitWall()
	{
		this._shurikenStateSamurai.ChangeThrowShurikens(ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CONSECUTIVE);
		this.SetInvulnerable(false);
		this.ChangeToStun(false);
	}

	// Token: 0x06004B4A RID: 19274 RVA: 0x00151314 File Offset: 0x0014F514
	public override void StunEnemy(float seconds)
	{
	}

	// Token: 0x06004B4B RID: 19275 RVA: 0x00151318 File Offset: 0x0014F518
	public void Init()
	{
		this.SetInvulnerable(true);
		this.ChangeToAngry();
		float y = PhysicsHelper.GetGroundCollision(this._player.GetDragon().transform.position).y;
		this._shurikenStateSamurai.SetHeightPlayer(y);
	}

	// Token: 0x06004B4C RID: 19276 RVA: 0x00151364 File Offset: 0x0014F564
	private void RecoverStun(bool followPlayer)
	{
		if (this._needSpawnShuriken != null && this._needSpawnShuriken(followPlayer))
		{
			this.ChangeToShuriken();
		}
		else
		{
			this.ChangeToAngry();
		}
	}

	// Token: 0x06004B4D RID: 19277 RVA: 0x00151394 File Offset: 0x0014F594
	private void ChangeToShuriken()
	{
		this.SetInvulnerable(true);
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		this._shurikenStateSamurai.ResetState();
	}

	// Token: 0x06004B4E RID: 19278 RVA: 0x001513B4 File Offset: 0x0014F5B4
	public bool SpawnShurikenInPool(int maxShurikens, string nameProjectile)
	{
		return this._shurikenStateSamurai.SpawnShuriken(maxShurikens, nameProjectile);
	}

	// Token: 0x06004B4F RID: 19279 RVA: 0x001513C4 File Offset: 0x0014F5C4
	private void ChangeToAngry()
	{
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
		this._angrySamurai.ResetState();
	}

	// Token: 0x06004B50 RID: 19280 RVA: 0x001513E0 File Offset: 0x0014F5E0
	private void ChangeToStun(bool hit)
	{
		if (this._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Stun)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Stun);
			this._samuraiBossStun.ResetState();
		}
		if (hit)
		{
			this._shurikenStateSamurai.ChangeThrowShurikens(ShurikenSamuraiBossBehaviour.TYPE_SHURIKEN.CIRCLE);
			this._samuraiBossStun.Hit(this._targetPoint);
		}
	}

	// Token: 0x06004B51 RID: 19281 RVA: 0x00151438 File Offset: 0x0014F638
	private void FinishThrowShuriken()
	{
		this.ChangeToAngry();
	}

	// Token: 0x06004B52 RID: 19282 RVA: 0x00151440 File Offset: 0x0014F640
	private void DeadAnimation()
	{
		this._behaviorController.SetTriggerAnimator("Death");
	}

	// Token: 0x06004B53 RID: 19283 RVA: 0x00151454 File Offset: 0x0014F654
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit typeHit, int damage)
	{
		if (typeHit == IEnemy.Hit.TRAP && !this._invulnerable)
		{
			this.SetInvulnerable(true);
			base.Damage(damage);
			if (!this.IsDead())
			{
				if (this._callbackHit != null)
				{
					this._callbackHit();
				}
				this.ChangeToStun(true);
			}
			else
			{
				this.Death();
			}
		}
	}

	// Token: 0x06004B54 RID: 19284 RVA: 0x001514B4 File Offset: 0x0014F6B4
	protected override void Death()
	{
		base.Death();
		this.DeadAnimation();
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		MasterAudio.PlaySoundAndForget("BossEp9Die", 1f, null, 0f, null);
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004B55 RID: 19285 RVA: 0x0015150C File Offset: 0x0014F70C
	private void OnDestroy()
	{
		if (this.HitByPlayerCollider != null)
		{
			this.HitByPlayerCollider.ReleaseGetDirectionCallback();
		}
		if (this._samuraiBossStun != null)
		{
			this._samuraiBossStun.UnregisterCallbacks();
		}
	}

	// Token: 0x04003AD8 RID: 15064
	private const float kScaleShield = 2f;

	// Token: 0x04003AD9 RID: 15065
	private const float kOffsetHeight = 1.75f;

	// Token: 0x04003ADA RID: 15066
	private const float kImpactForce = 5f;

	// Token: 0x04003ADB RID: 15067
	private const float kHeightDamage = 1f;

	// Token: 0x04003ADC RID: 15068
	private const float kDistanceDamage = 3f;

	// Token: 0x04003ADD RID: 15069
	public Transform ParentHitPoints;

	// Token: 0x04003ADE RID: 15070
	private Action _callbackHit;

	// Token: 0x04003ADF RID: 15071
	private CoreographySamurai.ChargingShuriken _needSpawnShuriken;

	// Token: 0x04003AE0 RID: 15072
	private AngrySamuraiBossBehaviour _angrySamurai;

	// Token: 0x04003AE1 RID: 15073
	private ShurikenSamuraiBossBehaviour _shurikenStateSamurai;

	// Token: 0x04003AE2 RID: 15074
	private SamuraiBossStunBehaviour _samuraiBossStun;

	// Token: 0x04003AE3 RID: 15075
	private Vector3 _targetPoint = Vector3.zero;

	// Token: 0x04003AE4 RID: 15076
	private GameObject _shieldBoss;

	// Token: 0x04003AE5 RID: 15077
	private bool _invulnerable;

	// Token: 0x02000E8A RID: 3722
	// (Invoke) Token: 0x06006FE6 RID: 28646
	public delegate void SetInvulnerableCallback(bool invulnerable);
}
