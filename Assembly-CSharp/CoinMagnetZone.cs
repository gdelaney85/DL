using System;
using UnityEngine;

// Token: 0x02000C50 RID: 3152
public class CoinMagnetZone : MagnetBehavior
{
	// Token: 0x06005E89 RID: 24201 RVA: 0x001B399C File Offset: 0x001B1B9C
	private void Start()
	{
		this.MagnetRadius = base.GetComponent<SphereCollider>().radius;
	}
}
