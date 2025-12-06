using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009C4 RID: 2500
public class DragonMovementControllerStomp : DragonMovementController
{
	// Token: 0x06004A03 RID: 18947 RVA: 0x00148CAC File Offset: 0x00146EAC
	public override void Start()
	{
		base.Start();
		this.kStompCost = base.GetSpecialSkillData().EnergyCost;
		this.StompDamage = base.GetSpecialSkillData().Damage;
		this.StunTime = base.GetSpecialSkillData().StunTime;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, new Action(this.TriggerSpecialAbility));
	}

	// Token: 0x06004A04 RID: 18948 RVA: 0x00148D14 File Offset: 0x00146F14
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06004A05 RID: 18949 RVA: 0x00148D1C File Offset: 0x00146F1C
	public override void Jump()
	{
		if (!this._stomping)
		{
			base.Jump();
		}
	}

	// Token: 0x06004A06 RID: 18950 RVA: 0x00148D30 File Offset: 0x00146F30
	public override void JumpInstant(float intensity)
	{
		if (!this._stomping)
		{
			base.JumpInstant(intensity);
		}
	}

	// Token: 0x06004A07 RID: 18951 RVA: 0x00148D44 File Offset: 0x00146F44
	public override bool OverrideJump()
	{
		return this._stomping;
	}

	// Token: 0x06004A08 RID: 18952 RVA: 0x00148D4C File Offset: 0x00146F4C
	protected override void ApplyInputForcesStandard()
	{
		if (this._stomping)
		{
			this._stompTime += Time.deltaTime;
			if (this._stompTime < 0.5f)
			{
				this._charController.Move(Vector3.zero);
			}
			else
			{
				this._charController.Move(Vector3.down * 20f * Time.deltaTime);
			}
		}
		else
		{
			base.ApplyInputForcesStandard();
		}
	}

	// Token: 0x06004A09 RID: 18953 RVA: 0x00148DCC File Offset: 0x00146FCC
	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (this._stomping && this._dcc.IsGrounded)
		{
			this._stomping = false;
			this._dcc.DragonCollisionController.TemporallyInmuneOnSpecialHability(0.1f);
			this._movementVector.y = 0f;
			this.Stomped();
			this.ApplyIncrementDamage();
		}
	}

	// Token: 0x06004A0A RID: 18954 RVA: 0x00148E34 File Offset: 0x00147034
	private void ApplyIncrementDamage()
	{
		this._applyIncrementDamage = true;
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 0.1f;
		waitForSecondsUpdate.Callback = delegate()
		{
			this._applyIncrementDamage = false;
		};
	}

	// Token: 0x06004A0B RID: 18955 RVA: 0x00148E74 File Offset: 0x00147074
	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			this.Stomp();
		}
	}

	// Token: 0x06004A0C RID: 18956 RVA: 0x00148E94 File Offset: 0x00147094
	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		this.ResetSpecialAbilities();
		return false;
	}

	// Token: 0x06004A0D RID: 18957 RVA: 0x00148EA8 File Offset: 0x001470A8
	public override void ResetSpecialAbilities()
	{
		this._stomping = false;
		this._dcc.DragonCollisionController.TemporallyInmuneOnSpecialHability(0.1f);
		this._dcc.SetAnimatorBool("Stomp", false);
	}

	// Token: 0x06004A0E RID: 18958 RVA: 0x00148ED8 File Offset: 0x001470D8
	private void Stomp()
	{
		if (!this._stomping && !this._dcc.IsGrounded)
		{
			if (base.Energy >= this.kStompCost)
			{
				this._movementVector.y = -1f;
				this._stompTime = 0f;
				this._stomping = true;
				this._dcc.DragonCollisionController.InfiniteInmuneOnSpecialHability(true);
				this._dcc.SetAnimatorBool("Stomp", true);
				MasterAudio.PlaySoundAndForget("GPDoubleJump", 1f, null, 0f, null);
				MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				base.Energy -= this.kStompCost;
			}
			else
			{
				base.NoEnergyEffect();
			}
		}
	}

	// Token: 0x06004A0F RID: 18959 RVA: 0x00148FB0 File Offset: 0x001471B0
	public override float IncrementAttack()
	{
		return (!this._applyIncrementDamage) ? base.IncrementAttack() : this.StompDamage;
	}

	// Token: 0x06004A10 RID: 18960 RVA: 0x00148FD0 File Offset: 0x001471D0
	private void Stomped()
	{
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		for (int i = 0; i < enemies.Count; i++)
		{
			IEnemy enemy = enemies[i];
			if (enemy && enemy.gameObject != base.transform.gameObject && enemy.GetEnemyType() != EnemyType.KICKING_BOMB && Vector3.SqrMagnitude(enemy.transform.position - base.transform.position) < 16f)
			{
				if (this.StunTime > 0f)
				{
					enemy.StunEnemy(this.StunTime);
				}
				if (enemy.IsStackEnemy())
				{
					enemy.RemoveFromStackableFormation();
				}
				if (!enemy.InmuneToForces)
				{
					Vector3 vector = enemy.transform.position - base.transform.position;
					vector.y = 0f;
					vector.Normalize();
					vector *= 10f;
					vector.y = 7f;
					BouncingEffect bouncingEffect = enemy.gameObject.AddComponent<BouncingEffect>();
					bouncingEffect.Init(vector, -20f, 0.4f, 2f);
				}
			}
		}
		List<Box> boxes = IGameController.IGCInstance.GetBoxes();
		for (int j = 0; j < boxes.Count; j++)
		{
			float num = Vector3.SqrMagnitude(boxes[j].transform.position - base.transform.position);
			if (num < 16f)
			{
				boxes[j].InstantlyDestroy();
			}
		}
		List<Egg> eggs = IGameController.IGCInstance.GetEggs();
		for (int k = 0; k < eggs.Count; k++)
		{
			float num2 = Vector3.SqrMagnitude(eggs[k].transform.position - base.transform.position);
			if (num2 < 16f)
			{
				eggs[k].OnHit(base.gameObject);
			}
		}
		List<BreakableBlock> breakableBlocks = IGameController.IGCInstance.GetBreakableBlocks();
		for (int l = 0; l < breakableBlocks.Count; l++)
		{
			float num3 = Vector3.SqrMagnitude(breakableBlocks[l].transform.position - base.transform.position);
			if (num3 < 16f)
			{
				breakableBlocks[l].Break();
			}
		}
		iTween.ShakePosition(Camera.main.gameObject, iTween.Hash(new object[]
		{
			"amount",
			new Vector3(0.3f, 0.3f, 0.3f),
			"time",
			0.3f
		}));
		MasterAudio.PlaySound3DAtVector3AndForget("GPStompAttack", base.transform.position, 1f, null, 0f, null);
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
		this._dcc.SetAnimatorBool("Stomp", false);
	}

	// Token: 0x040039C7 RID: 14791
	private const float kStompRadius = 4f;

	// Token: 0x040039C8 RID: 14792
	private const float kOnAirTime = 0.5f;

	// Token: 0x040039C9 RID: 14793
	private const float kStompSpeed = 20f;

	// Token: 0x040039CA RID: 14794
	private int kStompCost = 12;

	// Token: 0x040039CB RID: 14795
	private bool _stomping;

	// Token: 0x040039CC RID: 14796
	private bool _applyIncrementDamage;

	// Token: 0x040039CD RID: 14797
	private float StompDamage = 1f;

	// Token: 0x040039CE RID: 14798
	private float StunTime = 3f;

	// Token: 0x040039CF RID: 14799
	private float _stompTime;
}
