using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009C2 RID: 2498
public class DragonMovementControllerFlapWings : DragonMovementController
{
	// Token: 0x060049EA RID: 18922 RVA: 0x00148210 File Offset: 0x00146410
	public override void Start()
	{
		base.Start();
		this.kIncrement = GameData.Instance.GetGlobalSettingsByKey("max_increment_flap_wings", 1f);
		this.kFlapCost = base.GetSpecialSkillData().EnergyCost;
		this._kMaxJumps = base.Energy / this.kFlapCost;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, new Action(this.TriggerSpecialAbility));
	}

	// Token: 0x060049EB RID: 18923 RVA: 0x00148284 File Offset: 0x00146484
	public override void Update()
	{
		base.Update();
		if (this._dcc.IsGrounded)
		{
			this.incrementFlap = 0;
		}
	}

	// Token: 0x060049EC RID: 18924 RVA: 0x001482A4 File Offset: 0x001464A4
	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	// Token: 0x060049ED RID: 18925 RVA: 0x001482AC File Offset: 0x001464AC
	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			this.FlapJump();
		}
	}

	// Token: 0x060049EE RID: 18926 RVA: 0x001482CC File Offset: 0x001464CC
	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		return false;
	}

	// Token: 0x060049EF RID: 18927 RVA: 0x001482D8 File Offset: 0x001464D8
	private void FlapJump()
	{
		if (!this._dcc.DragonInputsController.IgnoreInput && !this._dcc.DragonInputsController.IgnoreJump)
		{
			if (base.Energy >= this.kFlapCost)
			{
				this._movementVector.y = this.kFlapJumpIntensity + (1f - (float)this.incrementFlap / (float)this._kMaxJumps) * this.kIncrement;
				this._movementVector.y = Mathf.Max(this._movementVector.y, 0f);
				this._currentElasticityJump = this.kMovementElasticityJump;
				this.incrementFlap++;
				this._dcc.SetAnimatorTrigger("FlapWings");
				this._dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.Jump);
				if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == this._dcc)
				{
					MasterAudio.PlaySoundAndForget("GPJump", 1f, null, 0f, null);
					MasterAudio.PlaySoundAndForget("GPDragonVoice", 1f, null, 0f, null);
				}
				base.Energy -= this.kFlapCost;
			}
			else
			{
				base.NoEnergyEffect();
			}
		}
	}

	// Token: 0x040039BC RID: 14780
	private int kFlapCost = 8;

	// Token: 0x040039BD RID: 14781
	private float kFlapJumpIntensity = 1f;

	// Token: 0x040039BE RID: 14782
	private int incrementFlap;

	// Token: 0x040039BF RID: 14783
	private float kIncrement = 1f;

	// Token: 0x040039C0 RID: 14784
	private int _kMaxJumps = 6;
}
