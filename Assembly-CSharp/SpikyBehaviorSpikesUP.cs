using System;
using UnityEngine;

// Token: 0x0200099C RID: 2460
public class SpikyBehaviorSpikesUP : EnemyBehavior
{
	// Token: 0x0600481D RID: 18461 RVA: 0x0013DAE0 File Offset: 0x0013BCE0
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._spikesOn = true;
		this._animator = base.GetComponentInChildren<Animator>();
		this._animator.SetTrigger("Spikes_OUT");
	}

	// Token: 0x0600481E RID: 18462 RVA: 0x0013DB10 File Offset: 0x0013BD10
	public override bool CanBeHit()
	{
		return !this._spikesOn;
	}

	// Token: 0x04003832 RID: 14386
	private bool _spikesOn;

	// Token: 0x04003833 RID: 14387
	private Animator _animator;
}
