using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020009E0 RID: 2528
public class EnemyFly : IEnemy
{
	// Token: 0x06004A9B RID: 19099 RVA: 0x0014CD10 File Offset: 0x0014AF10
	protected override void Start()
	{
		base.Start();
		this._animator = base.GetComponentInChildren<Animator>();
		Shadow shadow = base.gameObject.AddComponent<Shadow>();
		shadow.AttachToParent = this.AttachShadow;
		shadow.HaveToUpdateFloor = this.ExpensiveShadow;
		shadow.Scale = 0.35f;
		if (IGameController.IGCInstance != null)
		{
			if (IGameController.IGCInstance.AudioLoaded)
			{
				this.PlaySound();
			}
			else
			{
				IGameController.IGCInstance.RegisterAudioLoaded(new Action(this.PlaySound));
			}
		}
	}

	// Token: 0x06004A9C RID: 19100 RVA: 0x0014CDA0 File Offset: 0x0014AFA0
	private void PlaySound()
	{
		this._soundResult = MasterAudio.PlaySound3DAtTransform("GPEnemyFlying", base.transform, 1f, null, 0f, null, false, false);
	}

	// Token: 0x06004A9D RID: 19101 RVA: 0x0014CDDC File Offset: 0x0014AFDC
	protected override void Update()
	{
		base.Update();
		base.LookAtDirecetion(this._behaviorController.GetFrameOrientation());
	}

	// Token: 0x06004A9E RID: 19102 RVA: 0x0014CDF8 File Offset: 0x0014AFF8
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		base.TakesDamage(damager, hitType, damage);
		if (hitType == IEnemy.Hit.PHYSIC)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
			SmashEnemy smashEnemy = base.gameObject.AddComponent<SmashEnemy>();
			smashEnemy.Smash(0.3f);
		}
	}

	// Token: 0x06004A9F RID: 19103 RVA: 0x0014CE64 File Offset: 0x0014B064
	public override void PlayerWasHit()
	{
		this._animator.SetTrigger("Hit");
	}

	// Token: 0x06004AA0 RID: 19104 RVA: 0x0014CE78 File Offset: 0x0014B078
	protected override void Death()
	{
		base.Death();
		if (this._soundResult != null && this._soundResult.ActingVariation.IsPlaying)
		{
			this._soundResult.ActingVariation.Stop(false);
		}
		MasterAudio.PlaySoundAndForget("GPEnemyFlyDeath", 1f, null, 0f, null);
		this._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		this._animator.SetTrigger("Death");
		Shadow component = base.GetComponent<Shadow>();
		if (component)
		{
			component.DetachShadow();
		}
		base.StartCoroutine(base.WaitAndRewardAndDestroy(1f));
	}

	// Token: 0x06004AA1 RID: 19105 RVA: 0x0014CF20 File Offset: 0x0014B120
	public override EnemyType GetEnemyType()
	{
		return EnemyType.FLYER;
	}

	// Token: 0x06004AA2 RID: 19106 RVA: 0x0014CF24 File Offset: 0x0014B124
	public override string GetEnemyName()
	{
		return "EnemyFly" + base.GetTierString();
	}

	// Token: 0x06004AA3 RID: 19107 RVA: 0x0014CF38 File Offset: 0x0014B138
	public void OnDestroy()
	{
		if (IGameController.IGCInstance != null)
		{
			IGameController.IGCInstance.UnregisterAudioLoaded(new Action(this.PlaySound));
		}
	}

	// Token: 0x04003A54 RID: 14932
	private Animator _animator;

	// Token: 0x04003A55 RID: 14933
	private PlaySoundResult _soundResult;

	// Token: 0x04003A56 RID: 14934
	public bool ExpensiveShadow;

	// Token: 0x04003A57 RID: 14935
	public bool AttachShadow = true;
}
