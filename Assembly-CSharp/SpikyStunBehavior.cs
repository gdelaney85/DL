using System;
using UnityEngine;

// Token: 0x0200099F RID: 2463
public class SpikyStunBehavior : StunBehavior
{
	// Token: 0x06004831 RID: 18481 RVA: 0x0013E2DC File Offset: 0x0013C4DC
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		base.GetComponentInChildren<Animator>().SetTrigger("Spikes_IN");
	}
}
