using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009B8 RID: 2488
public class DragonCollisionController : MonoBehaviour
{
	// Token: 0x170008B3 RID: 2227
	// (get) Token: 0x06004910 RID: 18704 RVA: 0x00142FAC File Offset: 0x001411AC
	public LifePlayer LifePlayerRef
	{
		get
		{
			if (this._lifePlayerRef == null)
			{
				this._lifePlayerRef = base.GetComponent<LifePlayer>().BreakIfNull(null, new object[0]);
			}
			return this._lifePlayerRef;
		}
	}

	// Token: 0x06004911 RID: 18705 RVA: 0x00142FE0 File Offset: 0x001411E0
	private void Awake()
	{
		this._dragonCharacterController = base.GetComponent<DragonCharacterController>();
	}

	// Token: 0x06004912 RID: 18706 RVA: 0x00142FF0 File Offset: 0x001411F0
	private void Start()
	{
		this.CanHitEnemies = true;
		this.IsInmune = false;
		this.IsInmuneInSpecialHability = false;
		this.IsInmuneUsingPotion = false;
		this._recoil = false;
		if (this._dragonCharacterController.IsLocalPlayer && UserState.Instance.IsDragonOwned(this._dragonCharacterController.DragonID))
		{
			this._attackDamage = (int)UserState.Instance.GetDragonOwnedById(this._dragonCharacterController.DragonID).AttackDamage();
		}
	}

	// Token: 0x06004913 RID: 18707 RVA: 0x0014306C File Offset: 0x0014126C
	public void CollidedWithBoss(GameObject enemyGO, bool canHit, bool canBeHit, bool activateStateAngry = false)
	{
		IEnemy component = enemyGO.GetComponent<IEnemy>();
		if (!this.LifePlayerRef.Dead && !component.IsDead() && !this.IsInmune)
		{
			this._dragonCharacterController.DragonMovementController.ResetSpecialAbilities();
			this.HitByEnemy(base.transform.position - enemyGO.transform.position, enemyGO, component.AttackPower, 1f);
			component.PlayerWasHit();
		}
	}

	// Token: 0x06004914 RID: 18708 RVA: 0x001430EC File Offset: 0x001412EC
	public void CollidedWithEnemy(GameObject enemyGO, bool canHit, bool canBeHit, bool activateStateAngry = false)
	{
		IEnemy component = enemyGO.GetComponent<IEnemy>();
		if (!this.LifePlayerRef.Dead && !component.IsDead())
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(this._dragonCharacterController);
			float yspeed = this._dragonCharacterController.DragonMovementController.GetYSpeed();
			bool isInvincible = base.GetComponent<PowerUpsDragonController>().IsInvincible;
			if (this._dragonCharacterController.DragonMovementController.OverrideJump() && !isInvincible)
			{
				return;
			}
			if (isInvincible)
			{
				if (canBeHit || component.IsStackEnemy())
				{
					Transform childRecursive = enemyGO.transform.GetChildRecursive("Shadow", false);
					if (childRecursive)
					{
						UnityEngine.Object.Destroy(childRecursive.gameObject);
					}
					MasterAudio.PlaySoundAndForget("GPHitEnemyInvincible", 1f, null, 0f, null);
					component.InstantDeath();
					if (component.GetComponent<Rigidbody>() != null)
					{
						component.GetComponent<Rigidbody>().detectCollisions = false;
					}
					EffectDeathSpecialEarth effectDeathSpecialEarth = component.gameObject.AddComponent<EffectDeathSpecialEarth>();
					effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
				}
			}
			else if (yspeed < 0f || component.SpecialPhysicsCaseCanBeHit())
			{
				if (canBeHit && component.CanBeHit() && this.CanHitEnemies)
				{
					if (!this._dragonCharacterController.DragonMovementController.HitEnemy(component))
					{
						this.HitEnemy(component);
						if (UserState.Instance.IsMicroSerieActive())
						{
							component.InstantDeath();
						}
						else
						{
							component.TakesDamage(proxyPlayer, IEnemy.Hit.PHYSIC, (int)((float)this._attackDamage * this._dragonCharacterController.DragonMovementController.IncrementAttack()));
						}
					}
				}
				else if (canHit && !this.IsInmune && !this.IsInmuneInSpecialHability && !this.IsInmuneUsingPotion && component.transform.position.y > base.transform.position.y && !this._dragonCharacterController.DragonMovementController.HitByEnemy(component))
				{
					this.HitByEnemy(base.transform.position - enemyGO.transform.position, enemyGO, component.AttackPower, 1f);
					component.PlayerWasHit();
				}
			}
			else if (canHit && !this.IsInmune && !this.IsInmuneInSpecialHability && !this.IsInmuneUsingPotion && !this._dragonCharacterController.DragonMovementController.HitByEnemy(component))
			{
				this.HitByEnemy(base.transform.position - enemyGO.transform.position, enemyGO, component.AttackPower, 1f);
				component.PlayerWasHit();
				if (activateStateAngry)
				{
					component.TakesDamage(proxyPlayer, IEnemy.Hit.JUMP_EXPLOSIVE, this._attackDamage);
				}
			}
		}
	}

	// Token: 0x06004915 RID: 18709 RVA: 0x001433E0 File Offset: 0x001415E0
	public bool HitByTrap(Vector3 hitFrom, int damage, string source, bool continuousDamage = false, string customParticles = null)
	{
		if (this.LifePlayerRef.Dead || this.LifePlayerRef.GetHP() <= 0)
		{
			return false;
		}
		damage = (int)Mathf.Max(1f, Mathf.Floor((float)damage));
		if (IGameController.IGCInstance && IGameController.IGCInstance.IsMicroLevel())
		{
			damage = 1;
		}
		if (this.IsInmune || this._dragonCharacterController.PowerUpDragonController.IsInvincible || this.LifePlayerRef.Dead)
		{
			return false;
		}
		if (this._dragonCharacterController.PowerUpDragonController.IsShielded)
		{
			this._dragonCharacterController.PowerUpDragonController.ImpactShieldPowerUp();
		}
		else
		{
			this.LifePlayerRef.TakesDamage(damage, source);
		}
		bool flag = false;
		if (!base.GetComponent<PhotonView>() && this.LifePlayerRef.GetHP() > 0 && !continuousDamage)
		{
			this.LifePlayerRef.ActiveAlphaDamage(1.5f);
			this.LifePlayerRef.setAlphaDamageApply(true);
			base.StartCoroutine(this.Recoiled());
			hitFrom.y = 0f;
			Vector3 a = Vector3.Normalize(hitFrom);
			a.y = 1f;
			this._dragonCharacterController.DragonMovementController.ImpactForce(a * 0.75f);
			this.TemporallyInmune(1.5f);
			this._dragonCharacterController.SetAnimatorTrigger("Hit");
			flag = true;
		}
		this.CheckMicroLevelState(source);
		if (flag)
		{
			if (customParticles != null)
			{
				if (customParticles != string.Empty)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(customParticles), base.transform.position + Vector3.up * 0.5f, Quaternion.identity) as GameObject;
					gameObject.transform.parent = base.transform;
					UnityEngine.Object.Destroy(gameObject, 10f);
				}
			}
			else
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(ResourcesEx.Load("damage_player"), base.transform.position + Vector3.up, Quaternion.identity), 3f);
			}
			MasterAudio.PlaySoundAndForget("GPDragonHit", 1f, null, 0f, null);
		}
		return flag;
	}

	// Token: 0x06004916 RID: 18710 RVA: 0x00143628 File Offset: 0x00141828
	private void HitByEnemy(Vector3 from, GameObject enemy, int damage, float scalarImpact = 1f)
	{
		if (this.IsInmune || this._dragonCharacterController.IsBot || this.LifePlayerRef.Dead || this._respawning)
		{
			return;
		}
		IEnemy component = enemy.GetComponent<IEnemy>();
		if (this._dragonCharacterController.PowerUpDragonController.IsInvincible)
		{
			this.HitEnemy(component);
			return;
		}
		if (!this._dragonCharacterController.PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(component))
		{
			this.HitEnemySpecialAttack(component);
			return;
		}
		IEnemy component2 = enemy.GetComponent<IEnemy>();
		if (this._dragonCharacterController.PowerUpDragonController.IsShielded)
		{
			this._dragonCharacterController.PowerUpDragonController.ImpactShieldPowerUp();
		}
		else
		{
			this.LifePlayerRef.TakesDamage(damage, (!component2) ? enemy.name : component2.GetEnemyName());
		}
		this.CheckMicroLevelState((!component2) ? enemy.name : component2.GetEnemyName());
		if (!IGameController.IGCInstance.IsMicroLevel() && this.LifePlayerRef.GetHP() > 0)
		{
			this.LifePlayerRef.setAlphaDamageApply(true);
			from.y = 0f;
			Vector3 a = Vector3.Normalize(from);
			a.y = 1f;
			if (!base.GetComponent<PhotonView>())
			{
				this._dragonCharacterController.DragonMovementController.ImpactForce(a * 0.75f * scalarImpact);
				this._dragonCharacterController.SetAnimatorTrigger("Hit");
				this._recoil = true;
				base.StartCoroutine(this.Recoiled());
				this.TemporallyInmune(1.5f);
			}
		}
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(ResourcesEx.Load("damage_player"), base.transform.position + Vector3.up, Quaternion.identity), 3f);
		MasterAudio.PlaySoundAndForget("GPDragonHit", 1f, null, 0f, null);
		this._dragonCharacterController.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.Hit);
	}

	// Token: 0x06004917 RID: 18711 RVA: 0x00143838 File Offset: 0x00141A38
	public void FellIntoWater(int damage = 0)
	{
		if (damage == 0)
		{
			damage = GameData.Instance.GetTrapValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, "WATER", base.gameObject.name).Damage;
		}
		else
		{
			damage = (int)Mathf.Max(1f, Mathf.Floor((float)damage));
		}
		if (!this.IsInmune && !this.IsInmuneUsingPotion && !this._dragonCharacterController.PowerUpDragonController.IsShielded && !this._dragonCharacterController.PowerUpDragonController.IsInvincible)
		{
			this.LifePlayerRef.TakesDamage(damage, "Water");
			MasterAudio.PlaySoundAndForget("LVLWaterSplash", 1f, null, 0f, null);
			this.CheckMicroLevelState("Water");
		}
		if (this._dragonCharacterController.PowerUpDragonController.IsShielded)
		{
			this._dragonCharacterController.PowerUpDragonController.ImpactShieldPowerUp();
		}
	}

	// Token: 0x06004918 RID: 18712 RVA: 0x00143938 File Offset: 0x00141B38
	private void CheckMicroLevelState(string damageSource)
	{
		if (IGameController.IGCInstance.IsMicroLevel() && this.LifePlayerRef.GetHP() <= 0 && !this._respawning)
		{
			GameModeMicro gameModeMicro = (GameModeMicro)GameController.instance.GameMode;
			gameModeMicro.DragonHasDied();
			gameModeMicro.SetDeathSource(damageSource);
			gameModeMicro.GameLose();
		}
	}

	// Token: 0x06004919 RID: 18713 RVA: 0x00143994 File Offset: 0x00141B94
	public void HitEnemy(IEnemy e)
	{
		if (e != null && e.Tier == IEnemy.EnemyTier.TBOSS)
		{
			MasterAudio.PlaySoundAndForget("GPBigHit", 1f, null, 0f, null);
		}
		else
		{
			MasterAudio.PlaySoundAndForget("GPJumpImpact", 1f, null, 0f, null);
		}
		this._dragonCharacterController.SetAnimatorTrigger("JumpEnemy");
		MasterAudio.StopAllOfSound("GPFly");
		if (!this.IsInmune)
		{
			this.TemporallyInmune(0.25f);
		}
	}

	// Token: 0x0600491A RID: 18714 RVA: 0x00143A2C File Offset: 0x00141C2C
	public void HitEnemySpecialAttack(IEnemy enemy)
	{
		this._dragonCharacterController.PowerUpDragonController.SpecialProperties.EnemyHitSpecialAttack(enemy);
	}

	// Token: 0x0600491B RID: 18715 RVA: 0x00143A44 File Offset: 0x00141C44
	public void HitByEnemyProjectile(Vector3 from, GameObject enemy, int attackPower)
	{
		if (this.IsInmune)
		{
			return;
		}
		if (this.LifePlayerRef.Dead)
		{
			return;
		}
		if (this._dragonCharacterController.PowerUpDragonController.IsInvincible)
		{
			return;
		}
		this.HitByEnemy(from, enemy, attackPower, 1f);
		UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("explosionElectric", ResourcesFolderPathHelper.ENEMY_PARTICLES)), base.transform.position + Vector3.up, Quaternion.identity);
	}

	// Token: 0x0600491C RID: 18716 RVA: 0x00143AC8 File Offset: 0x00141CC8
	public void EnemyDamaged(int amount)
	{
		if (GameController.instance)
		{
			GameController.instance._enemyDamageAmount += amount;
			GameController.instance.AddDamageDealt(this._dragonCharacterController.DragonID, amount);
		}
	}

	// Token: 0x0600491D RID: 18717 RVA: 0x00143B04 File Offset: 0x00141D04
	public void EnemyKilled(GameObject enemy, IEnemy.Hit typeHit, int amount, EnemyType enemyType)
	{
		if (GameController.instance)
		{
			GameController.instance._enemyKilledCounter++;
			GameController.instance._enemyDamageAmount += amount;
			GameController.instance.AddDamageDealt(this._dragonCharacterController.DragonID, amount);
			GameController.instance.EnemyKilled(this._dragonCharacterController.DragonID, enemyType);
		}
		if (typeHit == IEnemy.Hit.PHYSIC)
		{
			this._dragonCharacterController.DragonComboController.IncreaseCombo();
		}
	}

	// Token: 0x0600491E RID: 18718 RVA: 0x00143B88 File Offset: 0x00141D88
	public void TemporallyInmuneInGUIScene(float inmunityTime)
	{
		this.TemporallyInmune(inmunityTime);
	}

	// Token: 0x0600491F RID: 18719 RVA: 0x00143B94 File Offset: 0x00141D94
	public void TemporallyInmune(float inmunityTime)
	{
		this.IsInmune = true;
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = inmunityTime;
		waitForSecondsUpdate.Callback = delegate()
		{
			if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.RECOMMENDED_LIFE))
			{
				this.IsInmune = false;
			}
		};
	}

	// Token: 0x06004920 RID: 18720 RVA: 0x00143BD0 File Offset: 0x00141DD0
	public void TemporallyInmuneOnSpecialHability(float inmunityTime)
	{
		this.IsInmuneInSpecialHability = true;
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = inmunityTime;
		waitForSecondsUpdate.Callback = delegate()
		{
			this.IsInmuneInSpecialHability = false;
		};
	}

	// Token: 0x06004921 RID: 18721 RVA: 0x00143C0C File Offset: 0x00141E0C
	public void SetInmuneUsingPotion(bool isInmune)
	{
		this.IsInmuneUsingPotion = isInmune;
	}

	// Token: 0x06004922 RID: 18722 RVA: 0x00143C18 File Offset: 0x00141E18
	public void InfiniteInmuneOnSpecialHability(bool isInmune)
	{
		this.IsInmuneInSpecialHability = isInmune;
	}

	// Token: 0x06004923 RID: 18723 RVA: 0x00143C24 File Offset: 0x00141E24
	public void InfiniteInmune(bool isInmune)
	{
		this.IsInmune = isInmune;
	}

	// Token: 0x06004924 RID: 18724 RVA: 0x00143C30 File Offset: 0x00141E30
	private IEnumerator Recoiled()
	{
		this._recoil = true;
		yield return new WaitForSeconds(0.25f);
		this._recoil = false;
		yield break;
	}

	// Token: 0x06004925 RID: 18725 RVA: 0x00143C4C File Offset: 0x00141E4C
	public bool GetRecoil()
	{
		return this._recoil;
	}

	// Token: 0x06004926 RID: 18726 RVA: 0x00143C54 File Offset: 0x00141E54
	private void RestorePositionDead(DragonCharacterController dcc)
	{
		Transform transform = UnityEngine.Object.FindObjectOfType<SpawnPlayer>().transform;
		dcc.transform.rotation = transform.rotation;
		if (IGameController.IGCInstance.Is2DLevel)
		{
			Vector3 position = transform.position - Vector3.right * 2f;
			dcc.transform.position = position;
			if (!PhysicsHelper.IsCollisionTerrain(dcc.transform, 0f) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
			{
				position = transform.position + Vector3.right * 2f;
				dcc.transform.position = position;
				if (!PhysicsHelper.IsCollisionTerrain(dcc.transform, 0f) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
				{
					dcc.transform.position = transform.position;
				}
			}
			dcc.transform.setPositionInGround();
			dcc.DragonMovementController.ResetMovement();
		}
		else
		{
			Vector3 position2 = transform.position - dcc.transform.forward * 2f;
			dcc.transform.position = position2;
			if (!PhysicsHelper.IsCollisionTerrain(dcc.transform, 0f) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
			{
				position2 = transform.position + dcc.transform.forward * 2f;
				dcc.transform.position = position2;
				if (!PhysicsHelper.IsCollisionTerrain(dcc.transform, 0f) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
				{
					dcc.transform.position = transform.position;
				}
			}
			dcc.transform.setPositionInGround();
			dcc.DragonMovementController.ResetMovement();
		}
	}

	// Token: 0x04003943 RID: 14659
	private const float kKillInmunityTime = 0.25f;

	// Token: 0x04003944 RID: 14660
	public const float kHitInmunityTime = 1.5f;

	// Token: 0x04003945 RID: 14661
	private const float kEnemyImpactForce = 0.75f;

	// Token: 0x04003946 RID: 14662
	private DragonCharacterController _dragonCharacterController;

	// Token: 0x04003947 RID: 14663
	private bool _recoil;

	// Token: 0x04003948 RID: 14664
	public bool IsInmune;

	// Token: 0x04003949 RID: 14665
	public bool IsInmuneInSpecialHability;

	// Token: 0x0400394A RID: 14666
	public bool IsInmuneUsingPotion;

	// Token: 0x0400394B RID: 14667
	public bool CanHitEnemies;

	// Token: 0x0400394C RID: 14668
	private int _attackDamage = 10;

	// Token: 0x0400394D RID: 14669
	private bool _respawning;

	// Token: 0x0400394E RID: 14670
	private LifePlayer _lifePlayerRef;
}
