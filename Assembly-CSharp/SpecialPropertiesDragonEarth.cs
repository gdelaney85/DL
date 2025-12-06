using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000A13 RID: 2579
public class SpecialPropertiesDragonEarth : ISpecialProperties
{
	// Token: 0x06004CA9 RID: 19625 RVA: 0x0015827C File Offset: 0x0015647C
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.EARTH_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
	}

	// Token: 0x06004CAA RID: 19626 RVA: 0x00158294 File Offset: 0x00156494
	public override void Start()
	{
		base.Start();
		if (this._ert == null)
		{
			this._ert = (UnityEngine.Object.Instantiate(Resources.Load("EarthRollTrigger"), base.transform.position, base.transform.rotation) as GameObject).GetComponent<EarthRollTrigger>();
			this._ert.transform.parent = base.transform;
			this._ert.SPDE = this;
			this._ert.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004CAB RID: 19627 RVA: 0x00158320 File Offset: 0x00156520
	private void OnEnable()
	{
		this.Speed = GameData.Instance.GetGlobalSettingsByKey("speed_velocity_attack_earth", this.Speed);
		this.Duration = GameData.Instance.GetGlobalSettingsByKey("duration_velocity_attack_earth", this.Duration);
		this._cc = base.GetComponent<CharacterController>();
	}

	// Token: 0x06004CAC RID: 19628 RVA: 0x00158370 File Offset: 0x00156570
	private void FixedUpdate()
	{
		if (this._active)
		{
			this._cc.Move(base.transform.forward * this.Speed * Time.fixedDeltaTime);
			this._durationCounter += Time.fixedDeltaTime;
			if (this._durationCounter >= this.Duration)
			{
				this._active = false;
				ParticleManager.Instance.StopParticles(this.m_particles, true);
				this._dcc.SetAnimatorTrigger("SpecialAttackEnd");
				this._ert.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06004CAD RID: 19629 RVA: 0x00158410 File Offset: 0x00156610
	public override bool CanBeHitByEnemy(IEnemy enemy)
	{
		return !this._active;
	}

	// Token: 0x06004CAE RID: 19630 RVA: 0x0015841C File Offset: 0x0015661C
	public override bool CanDestroyObject()
	{
		return this._active;
	}

	// Token: 0x06004CAF RID: 19631 RVA: 0x0015842C File Offset: 0x0015662C
	public override void EnemyHitSpecialAttack(IEnemy enemy)
	{
		if (enemy.IsStackEnemy())
		{
			enemy.RemoveFromStackableFormation();
		}
		if (!enemy.InmuneToForces)
		{
			enemy.TakesDamage(this._attackPower);
			enemy.StunEnemy(2.5f);
			Vector3 impactForce = this.GetImpactForce(enemy);
			BouncingEffect bouncingEffect = enemy.gameObject.AddComponent<BouncingEffect>();
			bouncingEffect.Init(impactForce, -25f, 0.4f, 1f);
		}
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), enemy.gameObject.transform, -1);
	}

	// Token: 0x06004CB0 RID: 19632 RVA: 0x001584D8 File Offset: 0x001566D8
	private Vector3 GetImpactForce(IEnemy enemy)
	{
		Vector3 result = Vector3.zero;
		if (base.transform.InverseTransformPoint(enemy.transform.position).x < 0f)
		{
			result = base.transform.forward * 10f + -base.transform.right * 5f;
			result.y = 10f;
		}
		else
		{
			result = base.transform.forward * 10f + base.transform.right * 5f;
			result.y = 10f;
		}
		return result;
	}

	// Token: 0x06004CB1 RID: 19633 RVA: 0x00158598 File Offset: 0x00156798
	public override void PerformSpecialAttack()
	{
		if (!this._dcc.GetInputController().IgnoreInput || TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			this._dcc.SetAnimatorTrigger("SpecialAttackBegin");
			this._durationCounter = 0f;
			this._active = true;
			this._ert.gameObject.SetActive(true);
			this._particle = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EARTH_SPECIALATTACK, base.transform.position, -1);
			this._particle.transform.parent = base.transform;
			this._particle.transform.localScale = Vector3.one * (1f / base.transform.localScale.x);
			this._particle.transform.localPosition = Vector3.up * 0.5f;
			this._particle.transform.localRotation = Quaternion.identity;
			this._particle.transform.Rotate(Vector3.up * 180f);
			this.m_particles = this._particle.GetComponentsInChildren<ParticleSystem>();
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonEarth", 1f, null, 0f, null);
		}
	}

	// Token: 0x04003C12 RID: 15378
	private CharacterController _cc;

	// Token: 0x04003C13 RID: 15379
	private bool _active;

	// Token: 0x04003C14 RID: 15380
	private float Speed = 15f;

	// Token: 0x04003C15 RID: 15381
	private float Duration = 0.5f;

	// Token: 0x04003C16 RID: 15382
	private float _durationCounter;

	// Token: 0x04003C17 RID: 15383
	private GameObject _particle;

	// Token: 0x04003C18 RID: 15384
	private ParticleSystem[] m_particles;

	// Token: 0x04003C19 RID: 15385
	private EarthRollTrigger _ert;
}
