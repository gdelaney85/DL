using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009EC RID: 2540
public class EnemyWalkerBomb : EnemyWalker
{
	// Token: 0x06004B07 RID: 19207 RVA: 0x0014F8C4 File Offset: 0x0014DAC4
	protected override void Start()
	{
		this.WalkingBombAni = this.EnemyVisual.GetComponent<Animator>();
		this.WalkingBombAni.SetBool("Walk", true);
		base.Start();
		this._behaviorController.enVisual = this.EnemyVisual;
		Shadow shadow = base.gameObject.AddComponent<Shadow>();
		shadow.AttachToParent = true;
		shadow.HaveToUpdateFloor = false;
		shadow.Scale = 0.5f;
		if (base.GetComponent<BouncingEffect>())
		{
			this._isBouncing = true;
		}
		if (this.StartActive)
		{
			this.WalkingBombAni.SetBool("Die", true);
			if (this.CanBeKicked)
			{
				this.HitPlayerCollider.CanHit = false;
				this.HitByPlayerCollider.CanBeHit = false;
				this.HitByPlayerCollider.ActivateStateAngry = false;
			}
			this._beenHit = true;
			if (!this.WaitUntilKickedToCountdown)
			{
				this.ActivatePanel();
				this._timeCounterLabel = 0f;
				this._timeCounterExplotion = 0f;
				this.ExplosionCounterPanel.transform.position = base.transform.position + Vector3.up * 1.25f;
			}
			if (this.MagnetCollider)
			{
				UnityEngine.Object.Destroy(this.MagnetCollider.gameObject);
				this.MagnetCollider = null;
			}
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			UnityEngine.Object.Destroy(this.EnemyVisual.GetComponent<Shadow>());
		}
	}

	// Token: 0x06004B08 RID: 19208 RVA: 0x0014FA34 File Offset: 0x0014DC34
	protected override void OnEnable()
	{
		if (this.StartActive && this.WalkingBombAni != null)
		{
			this.WalkingBombAni.SetBool("Die", true);
		}
	}

	// Token: 0x06004B09 RID: 19209 RVA: 0x0014FA64 File Offset: 0x0014DC64
	protected override void Update()
	{
		base.Update();
		this._timeCounterBomb += Time.deltaTime;
		if (this._isBouncing && !base.GetComponent<BouncingEffect>() && !this._beenHit && this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.None)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			this._isBouncing = false;
		}
		if (this._beenHit)
		{
			this._hitTimeCounter += Time.deltaTime;
		}
		if (this._timeCounterExplotion >= 0f)
		{
			this._timeCounterLabel += Time.deltaTime;
			this._timeCounterExplotion += Time.deltaTime;
		}
		if (this.ExplosionCounterPanel)
		{
			int num = Mathf.Min((int)this.TimeExplosion, (int)(this.TimeExplosion + 1f - this._timeCounterExplotion));
			this.ExplosionCounterLabel.SetText(num.ToString(), false);
		}
		if (this._timeCounterExplotion > this.TimeExplosion)
		{
			this.Explosion(null);
		}
		if ((double)this._timeCounterExplotion > 2.0)
		{
			this.WalkingBombAni.SetBool("Attack", true);
		}
		if (this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active)
		{
			this.CheckExplotion();
		}
	}

	// Token: 0x06004B0A RID: 19210 RVA: 0x0014FBBC File Offset: 0x0014DDBC
	public override EnemyType GetEnemyType()
	{
		return EnemyType.KAMIKAZE;
	}

	// Token: 0x06004B0B RID: 19211 RVA: 0x0014FBC0 File Offset: 0x0014DDC0
	private void ActivatePanel()
	{
		if (!this.ExplosionCounterPanel)
		{
			this.ExplosionCounterPanel = (UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BombCounterExplosion", ResourcesFolderPathHelper.ENEMY)), base.transform.position, base.transform.rotation) as GameObject);
			this.ExplosionCounterPanel.transform.parent = base.transform;
			this.ExplosionCounterPanel.transform.position = this.ExplosionCounterPanel.transform.position + this.ExplosionCounterPanel.transform.up * 1.25f;
			this.ExplosionCounterLabel = this.ExplosionCounterPanel.transform.FindChild("BombCounterLabel").GetComponent<UILabel>();
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("RadiusExplotion")) as GameObject;
			gameObject.transform.parent = base.transform;
			CircleExplosion component = gameObject.GetComponent<CircleExplosion>();
			component.timeExplosion = this.TimeExplosion;
			component.ScaleF = this.ExplosionArea;
		}
	}

	// Token: 0x06004B0C RID: 19212 RVA: 0x0014FCD4 File Offset: 0x0014DED4
	private void CheckExplotion()
	{
		if (this._timeCounterExplotion < 0f)
		{
			if (!this._canChangeStateToAngry && this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
			{
				this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
			}
			this._timeCounterExplotion = 0f;
			this.ActivatePanel();
		}
	}

	// Token: 0x06004B0D RID: 19213 RVA: 0x0014FD2C File Offset: 0x0014DF2C
	private void CheckPlayer()
	{
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
			if (proxyPlayer != null && Vector3.SqrMagnitude(proxyPlayer.GetDragon().transform.position - base.transform.position) < this.ExplosionArea * this.ExplosionArea && proxyPlayer.GetDragon().PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
			{
				proxyPlayer.GetDragon().GetCollisionController().HitByEnemyProjectile(proxyPlayer.GetDragon().transform.position - base.transform.position, base.gameObject, this.AttackPower);
			}
		}
	}

	// Token: 0x06004B0E RID: 19214 RVA: 0x0014FE00 File Offset: 0x0014E000
	private void Explosion(IEnemy enemyTarget = null)
	{
		if (!this._exploded)
		{
			this._exploded = true;
			this.CheckPlayer();
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EXPLOSION_BOMB, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			GameObject[] array = GameObject.FindGameObjectsWithTag("Boxes");
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].transform.childCount > 0)
				{
					Box component = array[i].transform.GetChild(0).GetComponent<Box>();
					if (component && Vector3.SqrMagnitude(component.transform.position - base.transform.position) < this.ExplosionArea * this.ExplosionArea)
					{
						component.OnHitInBox(false);
					}
				}
				else
				{
					Debug.LogException(new Exception("Object tagged as Boxes with no Children in the Transform"), this);
				}
			}
			GameObject[] array2 = GameObject.FindGameObjectsWithTag("Enemy");
			for (int j = 0; j < array2.Length; j++)
			{
				if (!(array2[j] == null) && (!(enemyTarget != null) || !(array2[j] == enemyTarget)))
				{
					IEnemy component2 = array2[j].GetComponent<IEnemy>();
					if (!(component2 == null))
					{
						bool flag = component2.GetEnemyType() == EnemyType.KICKING_BOMB;
						if (component2.gameObject != base.transform.gameObject && !flag && Vector3.SqrMagnitude(component2.transform.position - base.transform.position) < this.ExplosionArea * this.ExplosionArea)
						{
							if (!component2.GetComponent<EffectDeathSpecialEarth>() && component2.Tier != IEnemy.EnemyTier.TBOSS)
							{
								EffectDeathSpecialEarth effectDeathSpecialEarth = component2.gameObject.AddComponent<EffectDeathSpecialEarth>();
								effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
							}
							if (component2.Tier == IEnemy.EnemyTier.TBOSS)
							{
								component2.TakesDamage(this.AttackPower);
							}
							else
							{
								component2.InstantDeath();
							}
						}
						else if (component2 && component2.Tier == IEnemy.EnemyTier.TBOSS && component2.gameObject != base.transform.gameObject && Vector3.SqrMagnitude(component2.transform.position - base.transform.position) < this.ExplosionArea * this.ExplosionArea + 9f)
						{
							component2.TakesDamage(this.AttackPower);
						}
					}
				}
			}
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position, 1f, null, 0f, null);
			if (base.GetComponent<EnemyKillReward>())
			{
				base.GetComponent<EnemyKillReward>().ThrowRewards();
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06004B0F RID: 19215 RVA: 0x00150124 File Offset: 0x0014E324
	protected override void CheckStateAngry()
	{
		if (!this.IsAngry() && !this._canChangeStateToAngry)
		{
			this._canChangeStateToAngry = true;
			base.StartCoroutine(this.ChangeStateToAngry());
			this.WalkingBombAni.SetBool("Alert", true);
		}
	}

	// Token: 0x06004B10 RID: 19216 RVA: 0x0015016C File Offset: 0x0014E36C
	private IEnumerator ChangeStateToAngry()
	{
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
		this.ActivatePanel();
		yield return new WaitForSeconds(0.9f);
		this._canChangeStateToAngry = false;
		this.CheckExplotion();
		yield break;
	}

	// Token: 0x06004B11 RID: 19217 RVA: 0x00150188 File Offset: 0x0014E388
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		base.StartCoroutine(this.PhysicDamage(hitType, damager));
	}

	// Token: 0x06004B12 RID: 19218 RVA: 0x0015019C File Offset: 0x0014E39C
	private bool IsAngry()
	{
		return this._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active;
	}

	// Token: 0x06004B13 RID: 19219 RVA: 0x001501AC File Offset: 0x0014E3AC
	private IEnumerator PhysicDamage(IEnemy.Hit hitType, ProxyPlayer damager)
	{
		bool activateExplosion = hitType == IEnemy.Hit.JUMP_EXPLOSIVE;
		if (hitType == IEnemy.Hit.PHYSIC && !this.WalkingBombAni.GetBool("Die"))
		{
			if (base.GetComponent<BouncingEffect>())
			{
				UnityEngine.Object.Destroy(base.GetComponent<BouncingEffect>());
			}
			damager.GetDragon().GetCollisionController().TemporallyInmune(0.25f);
			yield return new WaitForSeconds(0.1f);
			this.WalkingBombAni.SetBool("Die", true);
			this.ActivatePanel();
			if (this.CanBeKicked)
			{
				this.HitPlayerCollider.CanHit = false;
				this.HitByPlayerCollider.CanBeHit = false;
				this.HitByPlayerCollider.ActivateStateAngry = false;
			}
			this._beenHit = true;
			if (this.MagnetCollider)
			{
				UnityEngine.Object.Destroy(this.MagnetCollider.gameObject);
				this.MagnetCollider = null;
			}
			if (this._timeCounterLabel < 0f)
			{
				this._timeCounterLabel = 0f;
				this._timeCounterExplotion = 0f;
			}
			activateExplosion = true;
			this.ExplosionCounterPanel.transform.position = base.transform.position + Vector3.up * 1.25f;
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			UnityEngine.Object.Destroy(this.EnemyVisual.GetComponent<Shadow>());
		}
		else if (hitType == IEnemy.Hit.PROJECTILE)
		{
			this.InstantDeath();
		}
		if (!this._exploded && !this._canChangeStateToAngry && activateExplosion)
		{
			this.CheckExplotion();
		}
		yield break;
	}

	// Token: 0x06004B14 RID: 19220 RVA: 0x001501E4 File Offset: 0x0014E3E4
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (this.CanBeKicked && this._beenHit && this._hitTimeCounter > 0.25f)
			{
				this.AddBouncingEffect(other.gameObject);
				if (this.WaitUntilKickedToCountdown)
				{
					this.ActivatePanel();
					this._timeCounterLabel = 0f;
					this._timeCounterExplotion = 0f;
					this.ExplosionCounterPanel.transform.position = base.transform.position + Vector3.up * 1.25f;
				}
			}
		}
		else if (this._timeCounterBomb > 0.35f && other.CompareTag("Enemy"))
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if (component && other.GetComponent<IEnemy>() && other.GetComponent<IEnemy>().GetEnemyType() != EnemyType.KICKING_BOMB)
			{
				if (component.Tier == IEnemy.EnemyTier.TBOSS)
				{
					component.TakesDamage(this.AttackPower);
				}
				else
				{
					component.InstantDeath();
				}
				this.Explosion(component);
			}
		}
	}

	// Token: 0x06004B15 RID: 19221 RVA: 0x0015030C File Offset: 0x0014E50C
	private void AddBouncingEffect(GameObject source)
	{
		if (base.GetComponent<BouncingEffect>())
		{
			UnityEngine.Object.Destroy(base.GetComponent<BouncingEffect>());
		}
		if (base.IsStackEnemy())
		{
			this.RemoveFromStackableFormation();
		}
		if (!this.InmuneToForces)
		{
			Vector3 vector = base.transform.position - source.transform.position;
			vector.y = 0f;
			vector.Normalize();
			vector *= 28f;
			vector.y = 12f;
			BouncingEffect bouncingEffect = base.gameObject.AddComponent<BouncingEffect>();
			bouncingEffect.Init(vector, -20f, 0.4f, 0.7f);
			if (GameController.instance.CurrentBoss)
			{
				bouncingEffect.SetInfluence(GameController.instance.CurrentBoss.transform, 60f);
			}
		}
	}

	// Token: 0x06004B16 RID: 19222 RVA: 0x001503E8 File Offset: 0x0014E5E8
	public override void PlayerWasHit()
	{
		this.Explosion(null);
	}

	// Token: 0x06004B17 RID: 19223 RVA: 0x001503F4 File Offset: 0x0014E5F4
	public override void InstantDeath()
	{
		this.Explosion(null);
	}

	// Token: 0x04003AA9 RID: 15017
	public float TimeExplosion = 3f;

	// Token: 0x04003AAA RID: 15018
	public float ExplosionArea = 3f;

	// Token: 0x04003AAB RID: 15019
	public bool StartActive;

	// Token: 0x04003AAC RID: 15020
	public bool CanBeKicked;

	// Token: 0x04003AAD RID: 15021
	public bool WaitUntilKickedToCountdown;

	// Token: 0x04003AAE RID: 15022
	private Animator WalkingBombAni;

	// Token: 0x04003AAF RID: 15023
	private float _timeCounterExplotion = -1f;

	// Token: 0x04003AB0 RID: 15024
	private float _timeCounterLabel;

	// Token: 0x04003AB1 RID: 15025
	private bool _canChangeStateToAngry;

	// Token: 0x04003AB2 RID: 15026
	private GameObject ExplosionCounterPanel;

	// Token: 0x04003AB3 RID: 15027
	private UILabel ExplosionCounterLabel;

	// Token: 0x04003AB4 RID: 15028
	[HideInInspector]
	public bool _exploded;

	// Token: 0x04003AB5 RID: 15029
	private bool _beenHit;

	// Token: 0x04003AB6 RID: 15030
	private float _hitTimeCounter;

	// Token: 0x04003AB7 RID: 15031
	private bool _isBouncing;

	// Token: 0x04003AB8 RID: 15032
	private float _timeCounterBomb;
}
