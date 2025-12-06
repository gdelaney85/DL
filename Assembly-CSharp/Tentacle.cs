using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000CA1 RID: 3233
public class Tentacle : MonoBehaviour
{
	// Token: 0x06005FF4 RID: 24564 RVA: 0x001BCD2C File Offset: 0x001BAF2C
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.TENTACLES);
		this._animator = base.GetComponent<Animator>();
		if (!this.HaveToAppear)
		{
			this._animator.SetTrigger("Appear");
			this.ChangeSpeed();
		}
		this._tentacleScript = PrototypeHelper.GetComponentInChildrenRecursive<TentacleCollision>(base.transform);
		this._tentacleScript.SetCallback(new Tentacle.CanAttack(this.CanAttackTentacle));
	}

	// Token: 0x06005FF5 RID: 24565 RVA: 0x001BCD9C File Offset: 0x001BAF9C
	private bool CanAttackTentacle()
	{
		return this._canApplyDamage;
	}

	// Token: 0x06005FF6 RID: 24566 RVA: 0x001BCDA4 File Offset: 0x001BAFA4
	public void ChangeSpeed()
	{
		this._speedChanged = true;
		this._animator.speed = this.Speed;
	}

	// Token: 0x06005FF7 RID: 24567 RVA: 0x001BCDC0 File Offset: 0x001BAFC0
	public void SpawnTentacleParticle()
	{
		GameObject g = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.TENTACLE_EMERGE, base.transform.position, -1);
		g.transform.parent = this._tentacleScript.transform;
		g.transform.localPosition = Vector3.zero;
		WaitForSecondsUpdate waitForSecondsUpdate = g.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 5f;
		waitForSecondsUpdate.Callback = delegate()
		{
			g.GetComponent<ParticleSystem>().Stop();
		};
	}

	// Token: 0x06005FF8 RID: 24568 RVA: 0x001BCE4C File Offset: 0x001BB04C
	public void SpawnTentacle()
	{
		this._animator.SetTrigger("Appear");
		this.ChangeSpeed();
	}

	// Token: 0x06005FF9 RID: 24569 RVA: 0x001BCE64 File Offset: 0x001BB064
	public void EnableDamage()
	{
		this._canApplyDamage = true;
	}

	// Token: 0x06005FFA RID: 24570 RVA: 0x001BCE70 File Offset: 0x001BB070
	public void DisableDamage()
	{
		this._throwParticle = false;
		this._phase = Tentacle.PhaseTentacle.IDLE;
		this._canApplyDamage = false;
	}

	// Token: 0x06005FFB RID: 24571 RVA: 0x001BCE88 File Offset: 0x001BB088
	private void Update()
	{
		if (this._phase == Tentacle.PhaseTentacle.ATTACK_DOWN)
		{
			this._delta += Time.deltaTime;
			if (this._delta >= this.IdleTimeDown * (1f / this.Speed))
			{
				this._delta = 0f;
				this._animator.SetTrigger("Attack_Up");
				this._phase = Tentacle.PhaseTentacle.ATTACK_UP;
			}
		}
		else if (this._phase == Tentacle.PhaseTentacle.IDLE)
		{
			this._delta += Time.deltaTime;
			if (this._delta >= this.IdleTimeUp * (1f / this.Speed))
			{
				this._phase = Tentacle.PhaseTentacle.DOWN_TENTACLE;
				this._animator.SetTrigger("Attack_Down");
				this._delta = 0f;
			}
		}
		if (this._speedChanged)
		{
			this.Speed = Mathf.Min(Mathf.Max(this.Speed, 0.8f), 1.2f);
			this._animator.speed = this.Speed;
		}
	}

	// Token: 0x06005FFC RID: 24572 RVA: 0x001BCF94 File Offset: 0x001BB194
	public void SpawnParticle()
	{
		if (this._throwParticle || !this._canApplyDamage)
		{
			return;
		}
		this._phase = Tentacle.PhaseTentacle.ATTACK_DOWN;
		MasterAudio.PlaySound3DAtTransform("GPTentacleImpact", base.transform, 1f, null, 0f, null, false, false);
		this._throwParticle = true;
		GameObject g = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.TENTACLE_HIT, this._tentacleScript.transform.position, -1);
		WaitForSecondsUpdate waitForSecondsUpdate = g.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 2f;
		waitForSecondsUpdate.Callback = delegate()
		{
			g.GetComponent<ParticleSystem>().Stop();
		};
	}

	// Token: 0x04005110 RID: 20752
	public float Speed = 1f;

	// Token: 0x04005111 RID: 20753
	public float IdleTimeDown = 3f;

	// Token: 0x04005112 RID: 20754
	public float IdleTimeUp = 1f;

	// Token: 0x04005113 RID: 20755
	public bool HaveToAppear;

	// Token: 0x04005114 RID: 20756
	private bool _throwParticle;

	// Token: 0x04005115 RID: 20757
	private float _delta;

	// Token: 0x04005116 RID: 20758
	private Tentacle.PhaseTentacle _phase;

	// Token: 0x04005117 RID: 20759
	private TentacleCollision _tentacleScript;

	// Token: 0x04005118 RID: 20760
	private bool _speedChanged;

	// Token: 0x04005119 RID: 20761
	private bool _canApplyDamage;

	// Token: 0x0400511A RID: 20762
	private Animator _animator;

	// Token: 0x02000CA2 RID: 3234
	private enum PhaseTentacle
	{
		// Token: 0x0400511C RID: 20764
		IDLE,
		// Token: 0x0400511D RID: 20765
		ATTACK_DOWN,
		// Token: 0x0400511E RID: 20766
		DOWN_TENTACLE,
		// Token: 0x0400511F RID: 20767
		ATTACK_UP
	}

	// Token: 0x02000E9E RID: 3742
	// (Invoke) Token: 0x06007036 RID: 28726
	public delegate bool CanAttack();
}
