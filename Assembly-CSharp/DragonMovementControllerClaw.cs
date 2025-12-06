using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009C0 RID: 2496
public class DragonMovementControllerClaw : DragonMovementController
{
	// Token: 0x060049D6 RID: 18902 RVA: 0x0014796C File Offset: 0x00145B6C
	public override void Start()
	{
		base.Start();
		this.kClawCost = base.GetSpecialSkillData().EnergyCost;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, new Action(this.TriggerSpecialAbility));
	}

	// Token: 0x060049D7 RID: 18903 RVA: 0x001479B4 File Offset: 0x00145BB4
	public override void Update()
	{
		base.Update();
		this._resetCounter += Time.deltaTime;
	}

	// Token: 0x060049D8 RID: 18904 RVA: 0x001479D0 File Offset: 0x00145BD0
	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			this.ClawAttack();
		}
	}

	// Token: 0x060049D9 RID: 18905 RVA: 0x001479F0 File Offset: 0x00145BF0
	private void ClawAttack()
	{
		if (this._resetCounter > 0.5f)
		{
			if (base.Energy >= this.kClawCost)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("ClawAttack"), base.transform.position + base.transform.forward * 0.75f + base.transform.up * 0.5f, base.transform.rotation) as GameObject;
				gameObject.transform.parent = base.transform;
				gameObject.transform.GetChild(0).transform.position = base.transform.position + base.transform.up * 0.5f;
				this._dcc.SetAnimatorTrigger("TailAttack");
				MasterAudio.PlaySoundAndForget("GPClawAttack", 1f, null, 0f, null);
				DragonClaw component = gameObject.GetComponent<DragonClaw>();
				if (component != null)
				{
					component.SetDragon(this._dcc);
					component.ClawDamage = (int)base.GetSpecialSkillData().Damage;
					component.StunTime = (int)base.GetSpecialSkillData().StunTime;
				}
				UnityEngine.Object.Destroy(gameObject, 1f);
				this._resetCounter = 0f;
				base.Energy -= this.kClawCost;
			}
			else
			{
				base.NoEnergyEffect();
			}
		}
	}

	// Token: 0x040039B0 RID: 14768
	private const float kTimeBetweenClaws = 0.5f;

	// Token: 0x040039B1 RID: 14769
	private int kClawCost = 10;

	// Token: 0x040039B2 RID: 14770
	private float _resetCounter;
}
