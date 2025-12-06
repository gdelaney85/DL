using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009C1 RID: 2497
public class DragonMovementControllerDash : DragonMovementController
{
	// Token: 0x060049DB RID: 18907 RVA: 0x00147BA0 File Offset: 0x00145DA0
	public override void Start()
	{
		base.Start();
		this.kDashCost = base.GetSpecialSkillData().EnergyCost;
		this.DashDamage = (int)base.GetSpecialSkillData().Damage;
		this.DashStunTime = (int)base.GetSpecialSkillData().StunTime;
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("DashTrigger"), base.transform.position + base.transform.up * 0.5f + base.transform.forward * 0.75f, base.transform.rotation) as GameObject;
		gameObject.transform.parent = base.transform;
		this._dashTrigger = gameObject.GetComponent<DragonDashTrigger>();
		this._dashTrigger.DMCdash = this;
		this._dashTrigger.gameObject.SetActive(false);
		string path = "PFX_Metal_Dash";
		if (this._dcc.DragonID == 3)
		{
			path = "PFX_Plant_Dash";
		}
		this._dashParticles = (UnityEngine.Object.Instantiate(Resources.Load(path), base.transform.position + base.transform.up * 0.5f, Quaternion.LookRotation(-base.transform.forward)) as GameObject).GetComponent<ParticleSystem>();
		this._dashParticles.transform.parent = base.transform;
		this._dashParticles.emissionRate = 0f;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, new Action(this.TriggerSpecialAbility));
	}

	// Token: 0x060049DC RID: 18908 RVA: 0x00147D3C File Offset: 0x00145F3C
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x060049DD RID: 18909 RVA: 0x00147D44 File Offset: 0x00145F44
	private void Dash()
	{
		if (!this._dcc.DragonInputsController.IgnoreInput && !this._dcc.DragonInputsController.IgnoreJump)
		{
			if (base.Energy >= this.kDashCost)
			{
				this._dashing = true;
				this._dashTrigger.gameObject.SetActive(true);
				this._dashTime = 0f;
				this._dcc.SetAnimatorBool("Dash", true);
				MasterAudio.PlaySoundAndForget("GPDashAttack", 1f, null, 0f, null);
				MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				base.Energy -= this.kDashCost;
			}
			else
			{
				base.NoEnergyEffect();
			}
		}
	}

	// Token: 0x060049DE RID: 18910 RVA: 0x00147E1C File Offset: 0x0014601C
	private void StopDash()
	{
		if (this._dashing)
		{
			this._dashing = false;
			this._dcc.SetAnimatorBool("Dash", false);
			this._movementVector.y = 0f;
			this._dashTrigger.gameObject.SetActive(false);
			this._dashParticles.emissionRate = 0f;
		}
	}

	// Token: 0x060049DF RID: 18911 RVA: 0x00147E80 File Offset: 0x00146080
	public override void Jump()
	{
		if (!this._dashing)
		{
			base.Jump();
		}
	}

	// Token: 0x060049E0 RID: 18912 RVA: 0x00147E94 File Offset: 0x00146094
	public override void JumpInstant(float intensity)
	{
		if (!this._dashing)
		{
			base.JumpInstant(intensity);
		}
	}

	// Token: 0x060049E1 RID: 18913 RVA: 0x00147EA8 File Offset: 0x001460A8
	protected override void ApplyInputForcesStandard()
	{
		if (this._dashing)
		{
			float d = Mathf.Lerp(this.kDashSpeed, 0f, this._dashTime / this.kDashTime);
			this._charController.Move(base.transform.forward * d * Time.deltaTime);
		}
		else
		{
			base.ApplyInputForcesStandard();
		}
	}

	// Token: 0x060049E2 RID: 18914 RVA: 0x00147F10 File Offset: 0x00146110
	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (this._dashing)
		{
			this._dashTime += Time.deltaTime;
			if (this._dashTime > this.kDashTime)
			{
				this.StopDash();
			}
			this._dashParticles.emissionRate = Mathf.Lerp(10f, 0f, this._dashTime / this.kDashTime);
		}
	}

	// Token: 0x060049E3 RID: 18915 RVA: 0x00147F80 File Offset: 0x00146180
	public override bool HitEnemy(IEnemy enemy)
	{
		if (this._dashing)
		{
			this.DashingHitEnemyLogic(enemy);
			return true;
		}
		return base.HitEnemy(enemy);
	}

	// Token: 0x060049E4 RID: 18916 RVA: 0x00147FA0 File Offset: 0x001461A0
	public override bool HitByEnemy(IEnemy enemy)
	{
		if (this._dashing)
		{
			this.DashingHitEnemyLogic(enemy);
			return true;
		}
		return base.HitByEnemy(enemy);
	}

	// Token: 0x060049E5 RID: 18917 RVA: 0x00147FC0 File Offset: 0x001461C0
	public void DashingHitEnemyLogic(IEnemy enemy)
	{
		if (this.DashStunTime > 0 && !enemy.InmuneToForces)
		{
			enemy.StunEnemy((float)this.DashStunTime);
		}
		if (this.DashDamage > 0 && !enemy.InmuneToForces)
		{
			enemy.TakesDamage(this.DashDamage);
		}
		if (enemy.IsStackEnemy())
		{
			enemy.RemoveFromStackableFormation();
		}
		if (!enemy.InmuneToForces)
		{
			Vector3 impactForce = this.GetImpactForce(enemy);
			BouncingEffect bouncingEffect = enemy.gameObject.AddComponent<BouncingEffect>();
			bouncingEffect.Init(impactForce, -25f, 0.4f, 1f);
			enemy.StunEnemy(2f);
			bool isInvincible = this._dcc.PowerUpDragonController.IsInvincible;
			if (isInvincible)
			{
				enemy.InstantDeath();
			}
		}
		else
		{
			base.HitByEnemy(enemy);
		}
	}

	// Token: 0x060049E6 RID: 18918 RVA: 0x00148090 File Offset: 0x00146290
	public Vector3 GetImpactForce(IEnemy enemy)
	{
		Vector3 result = Vector3.zero;
		if (this._dashTime > this.kDashTime * 0.6f)
		{
			result = base.transform.forward * 10f;
			result.y = 10f;
		}
		else if (base.transform.InverseTransformPoint(enemy.transform.position).x < 0f)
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

	// Token: 0x060049E7 RID: 18919 RVA: 0x0014818C File Offset: 0x0014638C
	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			this.Dash();
		}
	}

	// Token: 0x060049E8 RID: 18920 RVA: 0x001481AC File Offset: 0x001463AC
	public override void ResetSpecialAbilities()
	{
		this._dashing = false;
		this._dcc.SetAnimatorBool("Dash", false);
		this._dashTrigger.gameObject.SetActive(false);
	}

	// Token: 0x040039B3 RID: 14771
	private int kDashCost = 15;

	// Token: 0x040039B4 RID: 14772
	private int DashDamage;

	// Token: 0x040039B5 RID: 14773
	private int DashStunTime = 1;

	// Token: 0x040039B6 RID: 14774
	public readonly float kDashTime = 0.4f;

	// Token: 0x040039B7 RID: 14775
	public readonly float kDashSpeed = 30f;

	// Token: 0x040039B8 RID: 14776
	private bool _dashing;

	// Token: 0x040039B9 RID: 14777
	private float _dashTime;

	// Token: 0x040039BA RID: 14778
	private DragonDashTrigger _dashTrigger;

	// Token: 0x040039BB RID: 14779
	private ParticleSystem _dashParticles;
}
