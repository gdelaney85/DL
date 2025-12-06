using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009FF RID: 2559
public class IEnemy : ActivationItem
{
	// Token: 0x14000094 RID: 148
	// (add) Token: 0x06004BAC RID: 19372 RVA: 0x00153758 File Offset: 0x00151958
	// (remove) Token: 0x06004BAD RID: 19373 RVA: 0x00153774 File Offset: 0x00151974
	public event EventHandler<HitInfo> EventDeath;

	// Token: 0x14000095 RID: 149
	// (add) Token: 0x06004BAE RID: 19374 RVA: 0x00153790 File Offset: 0x00151990
	// (remove) Token: 0x06004BAF RID: 19375 RVA: 0x001537AC File Offset: 0x001519AC
	public event EventHandler<BeforeDestroy> EventBeforeDestroyEnemy;

	// Token: 0x170008CD RID: 2253
	// (get) Token: 0x06004BB0 RID: 19376 RVA: 0x001537C8 File Offset: 0x001519C8
	protected Rigidbody MyRigidbody
	{
		get
		{
			if (this._rigidbody == null)
			{
				this._rigidbody = base.GetComponent<Rigidbody>();
			}
			return this._rigidbody;
		}
	}

	// Token: 0x170008CE RID: 2254
	// (get) Token: 0x06004BB1 RID: 19377 RVA: 0x001537F0 File Offset: 0x001519F0
	// (set) Token: 0x06004BB2 RID: 19378 RVA: 0x001537F8 File Offset: 0x001519F8
	public bool Blind
	{
		get
		{
			return this._blind;
		}
		set
		{
			this._blind = value;
			this._behaviorController.CanActivate = !this._blind;
		}
	}

	// Token: 0x06004BB3 RID: 19379 RVA: 0x00153818 File Offset: 0x00151A18
	public ProxyPlayer GetPlayer()
	{
		return this._player;
	}

	// Token: 0x06004BB4 RID: 19380 RVA: 0x00153820 File Offset: 0x00151A20
	public ProxyPlayer GetKiller()
	{
		if (this._killer == null && IGameController.IGCInstance != null)
		{
			this._killer = IGameController.IGCInstance.PlayerControllerProxyRef;
		}
		return this._killer;
	}

	// Token: 0x06004BB5 RID: 19381 RVA: 0x00153854 File Offset: 0x00151A54
	public void SetKiller(ProxyPlayer killer)
	{
		this._killer = killer;
	}

	// Token: 0x06004BB6 RID: 19382 RVA: 0x00153860 File Offset: 0x00151A60
	public virtual void SetAngry(ProxyPlayer player)
	{
		this._player = player;
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
	}

	// Token: 0x06004BB7 RID: 19383 RVA: 0x00153878 File Offset: 0x00151A78
	protected virtual void Awake()
	{
		GameplayElementsValues.EnemyValues enemyValues = GameData.Instance.GetEnemyValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, this.GetEnemyBalancingKey(), base.gameObject.name);
		if (enemyValues != null)
		{
			this.HP = enemyValues.Health;
			this.AttackPower = enemyValues.Damage;
		}
		this.MaxHP = this.HP;
		this._behaviorController = base.GetComponent<BehaviorController>();
	}

	// Token: 0x06004BB8 RID: 19384 RVA: 0x001538EC File Offset: 0x00151AEC
	protected virtual void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.ENEMIES);
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COMBO);
		this._hitEnemyPlayMaker = base.GetComponent<HitEnemyPlayMaker>();
		this._speedModifiers = new List<SpeedModifierVolume>();
		this._player = IGameController.IGCInstance.PlayerControllerProxyRef;
		if (this._behaviorController)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
		if (this.LifePanel)
		{
			GameObject lifePanel = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("EnemyLifePanel", ResourcesFolderPathHelper.ENEMY)), this.LifePanel.transform.position, this.LifePanel.transform.rotation) as GameObject;
			UnityEngine.Object.Destroy(this.LifePanel);
			this.LifePanel = lifePanel;
			this.LifePanel.transform.parent = base.transform;
			this.LifePanel.GetComponentInChildren<GUILifeEnemy>().Enemy = this;
			this.LifePanel.SetActive(false);
		}
		if (this.LifePanel && IEnemy.ShowLifeBar)
		{
			this.LifePanel.SetActive(true);
		}
		if (this.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GameController.instance.CurrentBoss = this;
		}
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEnemy(this);
		}
		this.MyRigidbody.useGravity = false;
		this.MyRigidbody.isKinematic = false;
		Shadow componentInChildren = base.GetComponentInChildren<Shadow>();
		if (componentInChildren)
		{
			componentInChildren.DelayPositionShadow = 2f;
		}
	}

	// Token: 0x06004BB9 RID: 19385 RVA: 0x00153A74 File Offset: 0x00151C74
	protected virtual void OnEnable()
	{
		this.EnemyMob = base.GetComponentInParent<EnemyMob>();
		if (this.EnemyMob != null)
		{
			this.EnemyMob.EventMobActionStart += this.OnMobActionStart;
			this.EnemyMob.EventMobActionEnd += this.OnMobActionEnd;
		}
		if (!base.IsStackEnemy() && this._behaviorController && this._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Passive)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEnemy(this);
		}
		if (this._readyToDestroy)
		{
			this.RewardAndDestroy();
		}
	}

	// Token: 0x06004BBA RID: 19386 RVA: 0x00153B34 File Offset: 0x00151D34
	protected virtual void OnDisable()
	{
		if (this.EnemyMob != null)
		{
			this.EnemyMob.EventMobActionStart -= this.OnMobActionStart;
			this.EnemyMob.EventMobActionEnd -= this.OnMobActionEnd;
		}
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveEnemy(this);
		}
	}

	// Token: 0x06004BBB RID: 19387 RVA: 0x00153B9C File Offset: 0x00151D9C
	protected virtual void Update()
	{
	}

	// Token: 0x06004BBC RID: 19388 RVA: 0x00153BA0 File Offset: 0x00151DA0
	protected virtual void FixedUpdate()
	{
		if (!this._applyForceBySpring && this.MyRigidbody != null && this.MyRigidbody.velocity != Vector3.zero)
		{
			this.MyRigidbody.velocity = Vector3.zero;
		}
		if (this._applyForceBySpring && this.MyRigidbody)
		{
			this.AddForces();
		}
	}

	// Token: 0x06004BBD RID: 19389 RVA: 0x00153C14 File Offset: 0x00151E14
	private void AddForces()
	{
		this._deltaTimeSpringForce += Time.deltaTime;
		if (this._deltaTimeSpringForce >= 0.5f)
		{
			this.ResetForceBySpring();
		}
		else
		{
			this.MyRigidbody.AddForce(this._springForce, ForceMode.Impulse);
		}
	}

	// Token: 0x06004BBE RID: 19390 RVA: 0x00153C60 File Offset: 0x00151E60
	public virtual void AddForceBySpring(Vector3 force)
	{
		this._applyForceBySpring = true;
		this._deltaTimeSpringForce = 0f;
		this._springForce = force;
	}

	// Token: 0x06004BBF RID: 19391 RVA: 0x00153C7C File Offset: 0x00151E7C
	private void ResetForceBySpring()
	{
		this._applyForceBySpring = false;
		this._deltaTimeSpringForce = 0f;
		this._springForce = Vector3.zero;
	}

	// Token: 0x06004BC0 RID: 19392 RVA: 0x00153C9C File Offset: 0x00151E9C
	protected virtual void OnMobActionStart(object sender, OnMobActionStart e)
	{
	}

	// Token: 0x06004BC1 RID: 19393 RVA: 0x00153CA0 File Offset: 0x00151EA0
	protected virtual void OnMobActionEnd(object sender, OnMobActionEnd e)
	{
	}

	// Token: 0x06004BC2 RID: 19394 RVA: 0x00153CA4 File Offset: 0x00151EA4
	public virtual bool SpecialPhysicsCaseCanBeHit()
	{
		return false;
	}

	// Token: 0x06004BC3 RID: 19395 RVA: 0x00153CA8 File Offset: 0x00151EA8
	public virtual float GetVisionDistance()
	{
		return 0f;
	}

	// Token: 0x06004BC4 RID: 19396 RVA: 0x00153CB0 File Offset: 0x00151EB0
	public virtual EnemyType GetEnemyType()
	{
		return EnemyType.NONE;
	}

	// Token: 0x06004BC5 RID: 19397 RVA: 0x00153CB4 File Offset: 0x00151EB4
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.ENEMY;
	}

	// Token: 0x06004BC6 RID: 19398 RVA: 0x00153CB8 File Offset: 0x00151EB8
	public virtual string GetEnemyName()
	{
		return "DefaultEnemy" + this.GetTierString();
	}

	// Token: 0x06004BC7 RID: 19399 RVA: 0x00153CCC File Offset: 0x00151ECC
	public virtual bool CanBeHit()
	{
		return this._behaviorController.CanBeHit();
	}

	// Token: 0x06004BC8 RID: 19400 RVA: 0x00153CDC File Offset: 0x00151EDC
	public virtual void StunEnemy(float seconds)
	{
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Stun);
		if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Stun)
		{
			StunBehavior stunBehavior = (StunBehavior)this._behaviorController.GetCurrentBehavior();
			if (stunBehavior)
			{
				stunBehavior.SetStunTime(seconds);
			}
		}
	}

	// Token: 0x06004BC9 RID: 19401 RVA: 0x00153D2C File Offset: 0x00151F2C
	private void SendEventPlayMaker()
	{
	}

	// Token: 0x06004BCA RID: 19402 RVA: 0x00153D30 File Offset: 0x00151F30
	private void TakesDamageEnemy(int damage, ProxyPlayer damager, IEnemy.Hit typeHit)
	{
		this._lastDamageTaken = damage;
		this.HP = Mathf.Max(0, this.HP - damage);
		if (this.HP <= 0)
		{
			this._killer = damager;
			if (this._killer != null)
			{
				this._killer.GetDragon().GetComponent<DragonCollisionController>().EnemyKilled(base.gameObject, typeHit, damage, this.GetEnemyType());
			}
			this._dead = true;
			this.Death();
			if (this.EventDeath != null)
			{
				this.EventDeath(this, new HitInfo(this._killer, typeHit == IEnemy.Hit.PHYSIC));
			}
		}
		else if (damager != null && damager.GetDragon() != null)
		{
			damager.GetDragon().GetComponent<DragonCollisionController>().EnemyDamaged(damage);
		}
	}

	// Token: 0x06004BCB RID: 19403 RVA: 0x00153DFC File Offset: 0x00151FFC
	public void TakesDamagePlayMaker(int damage)
	{
		this._lastDamageTaken = damage;
		this.HP = Mathf.Max(0, this.HP - damage);
		if (this.HP <= 0)
		{
			this._dead = true;
			this.Death();
		}
	}

	// Token: 0x06004BCC RID: 19404 RVA: 0x00153E40 File Offset: 0x00152040
	public virtual void TakesDamage(ProxyPlayer damager, IEnemy.Hit typeHit, int damage)
	{
		if (!this.Invulnerable)
		{
			if (this.LifePanel && !this.LifePanel.activeSelf)
			{
				this.LifePanel.SetActive(true);
			}
			if (this._behaviorController.GetCurrentBehavior())
			{
				this._behaviorController.GetCurrentBehavior().TakesDamage(damage);
				this.SendFunnelBoss();
			}
			if (typeHit == IEnemy.Hit.PHYSIC && this.Tier == IEnemy.EnemyTier.TBOSS)
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_DiamondSplash"), damager.GetDragon().transform.position, Quaternion.LookRotation(Vector3.up)), 2f);
			}
			if (this.RepelWhenHitTo != null && typeHit == IEnemy.Hit.PHYSIC)
			{
				DragonCharacterController dragon = damager.GetDragon();
				Vector3 repelDir = this.RepelWhenHitTo.transform.position - dragon.transform.position;
				repelDir.y = 0f;
				repelDir = repelDir.normalized * 20f;
				dragon.DragonMovementController.AddRepelDirection(repelDir);
				dragon.DragonMovementController.SetYSpeed(1f);
			}
			if (this._hitEnemyPlayMaker)
			{
				this._hitEnemyPlayMaker.EventTakesDamage();
			}
			else
			{
				this.TakesDamageEnemy(damage, damager, typeHit);
			}
		}
	}

	// Token: 0x06004BCD RID: 19405 RVA: 0x00153F98 File Offset: 0x00152198
	protected void Damage(int damage)
	{
		this._lastDamageTaken = damage;
		if (this.LifePanel && !this.LifePanel.activeSelf)
		{
			this.LifePanel.SetActive(true);
		}
		this.HP = Mathf.Max(0, this.HP - damage);
		if (this._behaviorController.GetCurrentBehavior())
		{
			this._behaviorController.GetCurrentBehavior().TakesDamage(damage);
		}
		if (this.HP <= 0)
		{
			ProxyPlayer playerControllerProxyRef = IGameController.IGCInstance.PlayerControllerProxyRef;
			if (playerControllerProxyRef != null && playerControllerProxyRef.GetDragon() != null)
			{
				playerControllerProxyRef.GetDragon().GetComponent<DragonCollisionController>().EnemyKilled(base.gameObject, IEnemy.Hit.PROJECTILE, damage, this.GetEnemyType());
			}
			this._dead = true;
			this.Death();
			if (this.EventDeath != null)
			{
				this.EventDeath(this, new HitInfo(this._killer, false));
			}
		}
		else
		{
			ProxyPlayer playerControllerProxyRef2 = IGameController.IGCInstance.PlayerControllerProxyRef;
			if (playerControllerProxyRef2 != null && playerControllerProxyRef2.GetDragon() != null)
			{
				playerControllerProxyRef2.GetDragon().GetComponent<DragonCollisionController>().EnemyDamaged(damage);
			}
		}
	}

	// Token: 0x06004BCE RID: 19406 RVA: 0x001540C8 File Offset: 0x001522C8
	public virtual void TakesDamage(int damage)
	{
		if (!this.Invulnerable)
		{
			this.Damage(damage);
		}
	}

	// Token: 0x06004BCF RID: 19407 RVA: 0x001540DC File Offset: 0x001522DC
	public virtual bool IsDead()
	{
		return this._dead;
	}

	// Token: 0x06004BD0 RID: 19408 RVA: 0x001540E4 File Offset: 0x001522E4
	public virtual void PlayerWasHit()
	{
	}

	// Token: 0x06004BD1 RID: 19409 RVA: 0x001540E8 File Offset: 0x001522E8
	public virtual void InstantDeath()
	{
		if (!this.Invulnerable)
		{
			this.HP = 0;
			if (this.LifePanel && !this.LifePanel.activeSelf)
			{
				this.LifePanel.SetActive(true);
			}
			if (this.EventDeath != null)
			{
				this.EventDeath(this, new HitInfo(this.GetKiller(), false));
			}
			this.Death();
		}
	}

	// Token: 0x06004BD2 RID: 19410 RVA: 0x0015415C File Offset: 0x0015235C
	public float GetLifePercent()
	{
		return (float)this.HP / (float)this.MaxHP;
	}

	// Token: 0x06004BD3 RID: 19411 RVA: 0x00154170 File Offset: 0x00152370
	public void SetCallbackDeath(SpawnObjects.CallbackSpawnObject callback)
	{
		this._callbackDead = (SpawnObjects.CallbackSpawnObject)Delegate.Combine(this._callbackDead, callback);
	}

	// Token: 0x06004BD4 RID: 19412 RVA: 0x0015418C File Offset: 0x0015238C
	protected override void OnStartAfterActivation()
	{
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	// Token: 0x06004BD5 RID: 19413 RVA: 0x0015419C File Offset: 0x0015239C
	protected virtual void Death()
	{
		if (this._behaviorController.GetCurrentBehavior())
		{
			this._behaviorController.GetCurrentBehavior().Death();
		}
		this.RemoveFromStackableFormation();
		SphereCollider component = base.GetComponent<SphereCollider>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
		BouncingEffect component2 = base.GetComponent<BouncingEffect>();
		if (component2)
		{
			UnityEngine.Object.Destroy(component2);
		}
		if (this.Tier == IEnemy.EnemyTier.T1 && GameController.instance != null)
		{
			GameController.instance.AddExperience(GAMEPLAY_ITEM.ENEMY_TIER_1);
		}
		else if (this.Tier == IEnemy.EnemyTier.T2 && GameController.instance != null)
		{
			GameController.instance.AddExperience(GAMEPLAY_ITEM.ENEMY_TIER_2);
		}
		else if (this.Tier == IEnemy.EnemyTier.TBOSS && GameController.instance != null)
		{
			GameController.instance.AddExperience(GAMEPLAY_ITEM.BOSS);
		}
		this._dead = true;
		if (this._callbackDead != null)
		{
			this._callbackDead(base.gameObject);
		}
		if (this._player != null)
		{
			this._player.GetDragon().DragonMovementController.RemoveMagnet(this.MagnetCollider);
		}
		UnityEngine.Object.Destroy(this.HitPlayerCollider);
		UnityEngine.Object.Destroy(this.HitByPlayerCollider);
		UnityEngine.Object.Destroy(this.MagnetCollider);
	}

	// Token: 0x06004BD6 RID: 19414 RVA: 0x001542F4 File Offset: 0x001524F4
	public virtual void RemoveFromStackableFormation()
	{
		if (this.HitByPlayerCollider != null)
		{
			this.HitByPlayerCollider.EnableBeHit(true);
		}
		if (this.MagnetCollider != null)
		{
			this.MagnetCollider.enabled = true;
		}
		this._behaviorController.CanActivate = true;
		if (base.IsStackEnemy())
		{
			this.StackableEnemy.DestroyElement(base.gameObject);
		}
		EnemyBehavior[] components = base.GetComponents<EnemyBehavior>();
		foreach (EnemyBehavior enemyBehavior in components)
		{
			enemyBehavior.CanFall = true;
		}
		this.StackableEnemy = null;
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	// Token: 0x06004BD7 RID: 19415 RVA: 0x001543A0 File Offset: 0x001525A0
	public virtual bool ShouldJumpAfterHit()
	{
		return true;
	}

	// Token: 0x06004BD8 RID: 19416 RVA: 0x001543A4 File Offset: 0x001525A4
	protected void LookAtDirecetion(Vector3 direction)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(direction.x, direction.z);
		base.transform.rotation = Quaternion.Euler(eulerAngles.x, this.GetDesiredYRotation(movementVector), eulerAngles.z);
	}

	// Token: 0x06004BD9 RID: 19417 RVA: 0x00154400 File Offset: 0x00152600
	public void LookAtDirectionLerp(Vector3 direction, float kLerp)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(direction.x, direction.z);
		base.transform.rotation = Quaternion.Euler(eulerAngles.x, Mathf.Lerp(eulerAngles.y, this.GetDesiredYRotation(movementVector), kLerp * this.FactorToRotate), eulerAngles.z);
	}

	// Token: 0x06004BDA RID: 19418 RVA: 0x00154470 File Offset: 0x00152670
	private float GetDesiredYRotation(Vector2 movementVector)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (movementVector != Vector2.zero)
		{
			float num = Mathf.Atan2(movementVector.x, movementVector.y) * 57.29578f;
			if (eulerAngles.y - num > 180f)
			{
				num += 360f;
			}
			if (num - eulerAngles.y > 180f)
			{
				eulerAngles.y += 360f;
			}
			return num;
		}
		return eulerAngles.y;
	}

	// Token: 0x06004BDB RID: 19419 RVA: 0x00154508 File Offset: 0x00152708
	protected IEnumerator WaitAndRewardAndDestroy(float seconds)
	{
		this._readyToDestroy = true;
		yield return new WaitForSeconds(seconds);
		this.RewardAndDestroy();
		this._readyToDestroy = false;
		yield break;
	}

	// Token: 0x06004BDC RID: 19420 RVA: 0x00154534 File Offset: 0x00152734
	protected void DestroyEnemy()
	{
		MasterAudio.PlaySoundAndForget("EFSmoke", 1f, null, 0f, null);
		if (base.GetComponent<EnemyKillReward>())
		{
			base.GetComponent<EnemyKillReward>().ThrowRewards();
		}
		if (base.GetComponent<Shadow>())
		{
			UnityEngine.Object.Destroy(base.GetComponent<Shadow>());
		}
		this.SendEventBeforeDestroy();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06004BDD RID: 19421 RVA: 0x001545A8 File Offset: 0x001527A8
	private void RewardAndDestroy()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_DIE, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
		this.DestroyEnemy();
	}

	// Token: 0x06004BDE RID: 19422 RVA: 0x001545E0 File Offset: 0x001527E0
	private void SendEventBeforeDestroy()
	{
		if (this.EventBeforeDestroyEnemy != null)
		{
			this.EventBeforeDestroyEnemy(this, new BeforeDestroy(this));
		}
	}

	// Token: 0x06004BDF RID: 19423 RVA: 0x00154600 File Offset: 0x00152800
	public void AddSpeedModifier(SpeedModifierVolume smv)
	{
		this._speedModifiers.Add(smv);
	}

	// Token: 0x06004BE0 RID: 19424 RVA: 0x00154610 File Offset: 0x00152810
	public void RemoveSpeedModifier(SpeedModifierVolume smv)
	{
		if (this._speedModifiers.Contains(smv))
		{
			this._speedModifiers.Remove(smv);
		}
	}

	// Token: 0x06004BE1 RID: 19425 RVA: 0x00154630 File Offset: 0x00152830
	public float GetSpeedModifierFactor()
	{
		if (this.IsDead())
		{
			return 0f;
		}
		List<int> list = new List<int>();
		float num = 1f;
		foreach (SpeedModifierVolume speedModifierVolume in this._speedModifiers)
		{
			if (!list.Contains(speedModifierVolume.ModifierId))
			{
				num *= speedModifierVolume.SpeedFactor;
				list.Add(speedModifierVolume.ModifierId);
			}
		}
		return num;
	}

	// Token: 0x06004BE2 RID: 19426 RVA: 0x001546D4 File Offset: 0x001528D4
	public int GetLastDamageTaken()
	{
		return this._lastDamageTaken;
	}

	// Token: 0x06004BE3 RID: 19427 RVA: 0x001546DC File Offset: 0x001528DC
	public void ResetLastDamageTaken()
	{
		this._lastDamageTaken = -1;
	}

	// Token: 0x06004BE4 RID: 19428 RVA: 0x001546E8 File Offset: 0x001528E8
	protected string GetTierString()
	{
		if (this.Tier == IEnemy.EnemyTier.T0)
		{
			return "T0";
		}
		if (this.Tier == IEnemy.EnemyTier.T1)
		{
			return "T1";
		}
		if (this.Tier == IEnemy.EnemyTier.T2)
		{
			return "T2";
		}
		if (this.Tier == IEnemy.EnemyTier.T3)
		{
			return "T3";
		}
		if (this.Tier == IEnemy.EnemyTier.T4)
		{
			return "T4";
		}
		if (this.Tier == IEnemy.EnemyTier.T5)
		{
			return "T5";
		}
		if (this.Tier == IEnemy.EnemyTier.TBOSS)
		{
			return "TBOSS";
		}
		return string.Empty;
	}

	// Token: 0x06004BE5 RID: 19429 RVA: 0x0015477C File Offset: 0x0015297C
	private string GetEnemyBalancingKey()
	{
		return this.GetEnemyType().ToString() + "_" + this.GetTierString();
	}

	// Token: 0x06004BE6 RID: 19430 RVA: 0x001547AC File Offset: 0x001529AC
	private void SendFunnelBoss()
	{
		if (this.Tier == IEnemy.EnemyTier.TBOSS && PrototypeHelper.CanSendFunnelBossLevel() && GameData.Instance.GameMode == GAMEMODE.EPISODE && this._numberTrack < 2)
		{
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossFirstHit + this._numberTrack);
			this._numberTrack++;
		}
	}

	// Token: 0x06004BE7 RID: 19431 RVA: 0x00154810 File Offset: 0x00152A10
	public void AddExternalMovement(Vector3 motion)
	{
		this.ExternalMovement += motion;
	}

	// Token: 0x06004BE8 RID: 19432 RVA: 0x00154824 File Offset: 0x00152A24
	public Vector3 GetAndResetExternalMovement()
	{
		Vector3 vector = new Vector3(this.ExternalMovement.x, this.ExternalMovement.y, this.ExternalMovement.z);
		this.ExternalMovement = Vector3.zero;
		if (this.MyRigidbody != null)
		{
			if (this.UseGravity && !this._dead && !base.GetComponent<BouncingEffect>())
			{
				float y = this.MyRigidbody.transform.position.y;
				float num = Mathf.Min(0f, (y - this._lastYPos) / Time.deltaTime);
				vector += Vector3.up * (-0.15f + num) * Time.deltaTime;
			}
			this._lastYPos = this.MyRigidbody.transform.position.y;
		}
		return vector;
	}

	// Token: 0x06004BE9 RID: 19433 RVA: 0x00154910 File Offset: 0x00152B10
	public virtual bool CanStayOnPlatforms()
	{
		return false;
	}

	// Token: 0x04003B51 RID: 15185
	private const float kDelayTimeAppearShadow = 2f;

	// Token: 0x04003B52 RID: 15186
	private const float kMaxTimeApplyForceOnSpring = 0.5f;

	// Token: 0x04003B53 RID: 15187
	public static bool ShowLifeBar;

	// Token: 0x04003B54 RID: 15188
	protected ProxyPlayer _player;

	// Token: 0x04003B55 RID: 15189
	protected ProxyPlayer _killer;

	// Token: 0x04003B56 RID: 15190
	[HideInInspector]
	public BehaviorController _behaviorController;

	// Token: 0x04003B57 RID: 15191
	public EnemyCollision HitPlayerCollider;

	// Token: 0x04003B58 RID: 15192
	public EnemyCollision HitByPlayerCollider;

	// Token: 0x04003B59 RID: 15193
	public MagnetBehavior MagnetCollider;

	// Token: 0x04003B5A RID: 15194
	protected List<SpeedModifierVolume> _speedModifiers;

	// Token: 0x04003B5B RID: 15195
	[HideInInspector]
	public EnemyMob EnemyMob;

	// Token: 0x04003B5C RID: 15196
	[HideInInspector]
	public bool CanAffectWater = true;

	// Token: 0x04003B5D RID: 15197
	public GameObject EnemyVisual;

	// Token: 0x04003B5E RID: 15198
	public GameObject LifePanel;

	// Token: 0x04003B5F RID: 15199
	public int EnemyId;

	// Token: 0x04003B60 RID: 15200
	public int HP;

	// Token: 0x04003B61 RID: 15201
	public float FactorToRotate = 1f;

	// Token: 0x04003B62 RID: 15202
	public int AttackPower = 10;

	// Token: 0x04003B63 RID: 15203
	public GameObject RepelWhenHitTo;

	// Token: 0x04003B64 RID: 15204
	public IEnemy.EnemyTier Tier = IEnemy.EnemyTier.T1;

	// Token: 0x04003B65 RID: 15205
	public bool InmuneToForces;

	// Token: 0x04003B66 RID: 15206
	public bool Invulnerable;

	// Token: 0x04003B67 RID: 15207
	protected bool _dead;

	// Token: 0x04003B68 RID: 15208
	protected SpawnObjects.CallbackSpawnObject _callbackDead;

	// Token: 0x04003B69 RID: 15209
	protected Vector3 ExternalMovement = Vector3.zero;

	// Token: 0x04003B6A RID: 15210
	protected bool _applyForceBySpring;

	// Token: 0x04003B6B RID: 15211
	protected Vector3 _springForce = Vector3.zero;

	// Token: 0x04003B6C RID: 15212
	protected float _deltaTimeSpringForce;

	// Token: 0x04003B6D RID: 15213
	[HideInInspector]
	public bool UseGravity;

	// Token: 0x04003B6E RID: 15214
	private bool _readyToDestroy;

	// Token: 0x04003B6F RID: 15215
	private HitEnemyPlayMaker _hitEnemyPlayMaker;

	// Token: 0x04003B70 RID: 15216
	private Rigidbody _rigidbody;

	// Token: 0x04003B71 RID: 15217
	private float _lastYPos = float.MinValue;

	// Token: 0x04003B72 RID: 15218
	private bool _blind;

	// Token: 0x04003B73 RID: 15219
	private int _numberTrack;

	// Token: 0x04003B74 RID: 15220
	[HideInInspector]
	public int MaxHP;

	// Token: 0x04003B75 RID: 15221
	private int _lastDamageTaken = -1;

	// Token: 0x02000A00 RID: 2560
	public enum EnemyTier
	{
		// Token: 0x04003B79 RID: 15225
		T0 = 1,
		// Token: 0x04003B7A RID: 15226
		T1,
		// Token: 0x04003B7B RID: 15227
		T2,
		// Token: 0x04003B7C RID: 15228
		T3,
		// Token: 0x04003B7D RID: 15229
		T4,
		// Token: 0x04003B7E RID: 15230
		T5,
		// Token: 0x04003B7F RID: 15231
		TBOSS = 100
	}

	// Token: 0x02000A01 RID: 2561
	public enum Hit
	{
		// Token: 0x04003B81 RID: 15233
		PHYSIC,
		// Token: 0x04003B82 RID: 15234
		JUMP_EXPLOSIVE,
		// Token: 0x04003B83 RID: 15235
		PROJECTILE,
		// Token: 0x04003B84 RID: 15236
		KICKING_BOMB,
		// Token: 0x04003B85 RID: 15237
		TRAP
	}
}
