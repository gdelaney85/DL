using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009E4 RID: 2532
public class EnemyKickingBomb : IEnemy
{
	// Token: 0x170008C4 RID: 2244
	// (get) Token: 0x06004AB9 RID: 19129 RVA: 0x0014D85C File Offset: 0x0014BA5C
	public bool IsKicked
	{
		get
		{
			return this._isKicked;
		}
	}

	// Token: 0x170008C5 RID: 2245
	// (get) Token: 0x06004ABA RID: 19130 RVA: 0x0014D864 File Offset: 0x0014BA64
	public bool IsInMovement
	{
		get
		{
			return this._phase == EnemyKickingBomb.Phase.IN_MOVEMENT;
		}
	}

	// Token: 0x06004ABB RID: 19131 RVA: 0x0014D870 File Offset: 0x0014BA70
	public void Init(float timeMovement, float height, float arc, float blastRadius, Vector3 targetPoint, Vector3 initPoint, float coneVision, CherryPrefab[] coins, EnemyKickingBomb.RemoveKickingBall callback, bool destroyBomb = false)
	{
		this._affectExplosionToBoss = true;
		this.Particle.gameObject.SetActive(false);
		this._isKicked = false;
		this._phase = EnemyKickingBomb.Phase.IN_GROUND;
		this._deltaTime = 0f;
		this._coneVisionTarget = coneVision;
		this._timeMovement = timeMovement;
		this._height = height;
		this._arc = arc;
		this._blastRadius = blastRadius;
		this._targetPoint = targetPoint;
		this._initPoint = initPoint;
		this._callback = callback;
		base.transform.position = initPoint;
		this._distance = Vector3.Distance(this._initPoint, this._targetPoint);
		this._forwardTarget = targetPoint - initPoint;
		this._forwardTarget.y = 0f;
		this._deltaTimeEnableCollider = -1f;
		this._forwardTarget.Normalize();
		this._coins = coins;
		this._frameToResult = 0;
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		this._collider = base.GetComponent<Collider>();
		this._collider.enabled = true;
		this._destroyBomb = destroyBomb;
		if (this.EnemyVisual != null)
		{
			this.EnemyVisual.gameObject.SetActive(true);
			this.EnemyVisual.transform.rotation = Quaternion.identity;
		}
	}

	// Token: 0x06004ABC RID: 19132 RVA: 0x0014D9B8 File Offset: 0x0014BBB8
	private void CheckStatesPhysics()
	{
		EnemyKickingBomb.Phase phase = this._phase;
		if (phase == EnemyKickingBomb.Phase.IN_MOVEMENT)
		{
			this.Movement();
			this.CheckEnableCollider();
		}
	}

	// Token: 0x06004ABD RID: 19133 RVA: 0x0014D9EC File Offset: 0x0014BBEC
	private void CheckEnableCollider()
	{
		if (this._deltaTimeEnableCollider >= 0f)
		{
			this._deltaTimeEnableCollider += Time.deltaTime;
			if (this._deltaTimeEnableCollider >= this._maxTimeRecoverCollider)
			{
				this._collider.enabled = true;
				this._deltaTimeEnableCollider = -1f;
			}
		}
	}

	// Token: 0x06004ABE RID: 19134 RVA: 0x0014DA44 File Offset: 0x0014BC44
	private void Movement()
	{
		this._deltaTime += Time.deltaTime;
		if (this.EnemyVisual != null)
		{
			this.EnemyVisual.transform.Rotate(-this.EnemyVisual.transform.right * Time.deltaTime * 360f * 5f);
		}
		if (this._deltaTime >= this._timeMovement)
		{
			base.MyRigidbody.MovePosition(this._targetPoint);
			this.Explosion();
		}
		else
		{
			Vector3 vector = Vector3.Lerp(this._initPoint, this._targetPoint, HelperEaseCurves.GetLerpLinear(this._deltaTime, this._timeMovement));
			vector += Mathf.Sin(3.1415927f * HelperEaseCurves.GetLerpLinear(this._deltaTime, this._timeMovement)) * this._height * this._arcV;
			base.MyRigidbody.MovePosition(vector);
		}
		int num = 0;
		while (this._coins != null && num < this._coins.Length)
		{
			if (this._coins[num] != null && Vector3.SqrMagnitude(this._coins[num].transform.position - base.transform.position) <= 1f)
			{
				this._coins[num].Owner = IGameController.IGCInstance.PlayerControllerProxyRef;
				this._coins[num].CherryPicked();
			}
			num++;
		}
	}

	// Token: 0x06004ABF RID: 19135 RVA: 0x0014DBD4 File Offset: 0x0014BDD4
	private void CheckPlayer()
	{
		Vector3 position = base.transform.position;
		float radius = this._blastRadius * this._blastRadius;
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
			if (proxyPlayer != null && this.IsInsideExplosion(proxyPlayer.GetDragon().transform.position, position, radius) && proxyPlayer.GetDragon().PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
			{
				proxyPlayer.GetDragon().GetCollisionController().HitByEnemyProjectile(proxyPlayer.GetDragon().transform.position - base.transform.position, base.gameObject, this.AttackPower);
			}
		}
	}

	// Token: 0x06004AC0 RID: 19136 RVA: 0x0014DCA8 File Offset: 0x0014BEA8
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

	// Token: 0x06004AC1 RID: 19137 RVA: 0x0014DD2C File Offset: 0x0014BF2C
	private void CheckStatesExplosion()
	{
		EnemyKickingBomb.Phase phase = this._phase;
		if (phase == EnemyKickingBomb.Phase.EXPLODED_RESULTS)
		{
			this.CheckFramesExplosion();
		}
	}

	// Token: 0x06004AC2 RID: 19138 RVA: 0x0014DD58 File Offset: 0x0014BF58
	private bool IsInsideExplosion(Vector3 target, Vector3 startPosition, float radius)
	{
		return Vector3.SqrMagnitude(target - startPosition) < radius;
	}

	// Token: 0x06004AC3 RID: 19139 RVA: 0x0014DD6C File Offset: 0x0014BF6C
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

	// Token: 0x06004AC4 RID: 19140 RVA: 0x0014DE00 File Offset: 0x0014C000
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
				else if (this._affectExplosionToBoss)
				{
					enemy.TakesDamage(IGameController.IGCInstance.PlayerControllerProxyRef, IEnemy.Hit.KICKING_BOMB, this.AttackPower);
				}
			}
		}
		this._frameToResult++;
	}

	// Token: 0x06004AC5 RID: 19141 RVA: 0x0014DED0 File Offset: 0x0014C0D0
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

	// Token: 0x06004AC6 RID: 19142 RVA: 0x0014DF54 File Offset: 0x0014C154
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

	// Token: 0x06004AC7 RID: 19143 RVA: 0x0014DFD8 File Offset: 0x0014C1D8
	private void CheckEndExplosion()
	{
		this._phase = EnemyKickingBomb.Phase.END;
		IGameController.IGCInstance.RemoveEnemy(this);
		if (this._callback != null)
		{
			this._callback(this);
		}
		if (this._destroyBomb)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06004AC8 RID: 19144 RVA: 0x0014E024 File Offset: 0x0014C224
	public void Explosion()
	{
		this._phase = EnemyKickingBomb.Phase.EXPLOTED;
		if (this._callbackKickBomb != null)
		{
			this._callbackKickBomb(this);
		}
		if (this._affectExplosionToPlayer)
		{
			this.CheckPlayer();
		}
		this.EnemyVisual.gameObject.SetActive(false);
		this._phase = EnemyKickingBomb.Phase.EXPLODED_RESULTS;
		this._frameToResult++;
		Vector3 position = base.transform.position;
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, position, Quaternion.LookRotation(Vector3.up), -1);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EXPLOSION_BOMB, position, Quaternion.LookRotation(Vector3.up), -1);
		}
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", position, 1f, null, 0f, null);
	}

	// Token: 0x06004AC9 RID: 19145 RVA: 0x0014E0F4 File Offset: 0x0014C2F4
	private void OnTriggerEnter(Collider other)
	{
		if ((other.CompareTag("Player") || other.CompareTag("PlayerBot") || other.CompareTag("Enemy")) && !other.isTrigger && this._phase == EnemyKickingBomb.Phase.IN_GROUND)
		{
			this.Particle.SetActive(true);
			if (other.CompareTag("Enemy"))
			{
				this._affectExplosionToPlayer = true;
			}
			MasterAudio.PlaySound3DAtVector3AndForget("GPBombKick", base.transform.position, 1f, null, 0f, null);
			this._phase = EnemyKickingBomb.Phase.IN_MOVEMENT;
			this._isKicked = true;
			this._arcV = Vector3.up;
			this._arcV = Quaternion.AngleAxis(this._arc, Vector3.forward) * this._arcV;
			float num = Vector3.Angle(this._arcV, other.transform.forward);
			if (num > 90f)
			{
				this._arc *= -1f;
				this._arcV = Vector3.up;
				this._arcV = Quaternion.AngleAxis(this._arc, Vector3.forward) * this._arcV;
			}
			float f = Vector3.Angle(other.transform.forward, this._forwardTarget);
			if (Mathf.Abs(f) > this._coneVisionTarget)
			{
				this._targetPoint = this._initPoint + other.transform.forward * this._distance;
			}
			this._collider.enabled = false;
			this._maxTimeRecoverCollider = 0.3f;
			if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>().Tier == IEnemy.EnemyTier.TBOSS)
			{
				Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
				Vector3 position2 = other.transform.position;
				Vector3 normalized = (position - position2).normalized;
				float num2 = Vector3.Angle(other.transform.forward, normalized);
				if (num2 < this._coneVisionTarget)
				{
					normalized.x = 0f;
					normalized.Normalize();
					this._targetPoint = position + normalized * 5f;
					this._height = 3f;
				}
				else
				{
					this._targetPoint = this._initPoint + other.transform.forward * 100f;
				}
				this._affectExplosionToBoss = false;
				this._maxTimeRecoverCollider = 1f;
			}
			this._deltaTimeEnableCollider = 0f;
		}
		else if (!other.CompareTag("Player") && !other.isTrigger && this._phase == EnemyKickingBomb.Phase.IN_MOVEMENT)
		{
			this.Explosion();
		}
	}

	// Token: 0x06004ACA RID: 19146 RVA: 0x0014E3C0 File Offset: 0x0014C5C0
	public void SetCallbackKickingBomb(CoreographyPenguin.CallbackBombDestroy callback)
	{
		this._callbackKickBomb = callback;
	}

	// Token: 0x06004ACB RID: 19147 RVA: 0x0014E3CC File Offset: 0x0014C5CC
	public void SetAffectPlayer(bool affectPlayer)
	{
		this._affectExplosionToPlayer = affectPlayer;
	}

	// Token: 0x06004ACC RID: 19148 RVA: 0x0014E3D8 File Offset: 0x0014C5D8
	protected override void FixedUpdate()
	{
		this.CheckStatesPhysics();
	}

	// Token: 0x06004ACD RID: 19149 RVA: 0x0014E3E0 File Offset: 0x0014C5E0
	protected override void Update()
	{
		this.CheckStatesExplosion();
	}

	// Token: 0x06004ACE RID: 19150 RVA: 0x0014E3E8 File Offset: 0x0014C5E8
	public override EnemyType GetEnemyType()
	{
		return EnemyType.KICKING_BOMB;
	}

	// Token: 0x04003A6B RID: 14955
	private const float kMaxAngleToChangeArc = 90f;

	// Token: 0x04003A6C RID: 14956
	private const float kMaxTimeRecoverCollider = 0.3f;

	// Token: 0x04003A6D RID: 14957
	private const float kMaxTimeRecoverColliderBoss = 1f;

	// Token: 0x04003A6E RID: 14958
	private const float kSpeedRotation = 360f;

	// Token: 0x04003A6F RID: 14959
	private const float kMinDistanceToPickCoins = 1f;

	// Token: 0x04003A70 RID: 14960
	private const float kMaxRotationPerSeconds = 5f;

	// Token: 0x04003A71 RID: 14961
	private const float kDistanceOffsetKickBomb = 5f;

	// Token: 0x04003A72 RID: 14962
	private const float kHeightOffsetKickBomb = 3f;

	// Token: 0x04003A73 RID: 14963
	private const float kDistanceOffsetKickBombOutsideCone = 100f;

	// Token: 0x04003A74 RID: 14964
	public GameObject Particle;

	// Token: 0x04003A75 RID: 14965
	private bool _isKicked;

	// Token: 0x04003A76 RID: 14966
	private EnemyKickingBomb.Phase _phase;

	// Token: 0x04003A77 RID: 14967
	private float _timeMovement;

	// Token: 0x04003A78 RID: 14968
	private float _coneVisionTarget;

	// Token: 0x04003A79 RID: 14969
	private float _height;

	// Token: 0x04003A7A RID: 14970
	private float _arc;

	// Token: 0x04003A7B RID: 14971
	private float _blastRadius;

	// Token: 0x04003A7C RID: 14972
	private Vector3 _targetPoint = Vector3.zero;

	// Token: 0x04003A7D RID: 14973
	private Vector3 _initPoint = Vector3.zero;

	// Token: 0x04003A7E RID: 14974
	private CherryPrefab[] _coins;

	// Token: 0x04003A7F RID: 14975
	private Collider _collider;

	// Token: 0x04003A80 RID: 14976
	private Vector3 _arcV = Vector3.zero;

	// Token: 0x04003A81 RID: 14977
	private float _deltaTime;

	// Token: 0x04003A82 RID: 14978
	private float _maxTimeRecoverCollider = 0.3f;

	// Token: 0x04003A83 RID: 14979
	private float _distance;

	// Token: 0x04003A84 RID: 14980
	private Vector3 _forwardTarget = Vector3.zero;

	// Token: 0x04003A85 RID: 14981
	private float _deltaTimeEnableCollider = -1f;

	// Token: 0x04003A86 RID: 14982
	private EnemyKickingBomb.RemoveKickingBall _callback;

	// Token: 0x04003A87 RID: 14983
	private int _frameToResult;

	// Token: 0x04003A88 RID: 14984
	private bool _affectExplosionToPlayer = true;

	// Token: 0x04003A89 RID: 14985
	private bool _affectExplosionToBoss = true;

	// Token: 0x04003A8A RID: 14986
	private CoreographyPenguin.CallbackBombDestroy _callbackKickBomb;

	// Token: 0x04003A8B RID: 14987
	private bool _destroyBomb;

	// Token: 0x020009E5 RID: 2533
	private enum Phase
	{
		// Token: 0x04003A8D RID: 14989
		IN_GROUND,
		// Token: 0x04003A8E RID: 14990
		IN_MOVEMENT,
		// Token: 0x04003A8F RID: 14991
		EXPLOTED,
		// Token: 0x04003A90 RID: 14992
		EXPLODED_RESULTS,
		// Token: 0x04003A91 RID: 14993
		END
	}

	// Token: 0x02000E82 RID: 3714
	// (Invoke) Token: 0x06006FC6 RID: 28614
	public delegate void RemoveKickingBall(EnemyKickingBomb bomb);

	// Token: 0x02000E83 RID: 3715
	// (Invoke) Token: 0x06006FCA RID: 28618
	public delegate EnemyKickingBomb AddKickingBall();
}
