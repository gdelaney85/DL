using System;
using UnityEngine;

// Token: 0x02000989 RID: 2441
public class QuietBehavior : EnemyBehavior
{
	// Token: 0x06004786 RID: 18310 RVA: 0x00139E7C File Offset: 0x0013807C
	public override Vector3 GetFrameOrientation()
	{
		return this._initialOrientation;
	}

	// Token: 0x06004787 RID: 18311 RVA: 0x00139E84 File Offset: 0x00138084
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
	}

	// Token: 0x06004788 RID: 18312 RVA: 0x00139E90 File Offset: 0x00138090
	private void FixedUpdate()
	{
		base.PerformBaseExternalMotion();
	}

	// Token: 0x06004789 RID: 18313 RVA: 0x00139E98 File Offset: 0x00138098
	private void Start()
	{
		this._initialOrientation = base.transform.forward;
	}

	// Token: 0x04003790 RID: 14224
	private Vector3 _initialOrientation;
}
