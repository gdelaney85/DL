using System;
using UnityEngine;

// Token: 0x02000CA3 RID: 3235
public class TentacleCollision : DamageObject
{
	// Token: 0x06005FFE RID: 24574 RVA: 0x001BD048 File Offset: 0x001BB248
	public override void Start()
	{
		this.Type = DamageObject.ObstacleType.TENTACLE;
		base.Start();
	}

	// Token: 0x06005FFF RID: 24575 RVA: 0x001BD058 File Offset: 0x001BB258
	public void SetCallback(Tentacle.CanAttack callback)
	{
		this._canAttack = callback;
	}

	// Token: 0x06006000 RID: 24576 RVA: 0x001BD064 File Offset: 0x001BB264
	public override void OnTriggerStay(Collider other)
	{
		if (this._canAttack != null && !this._canAttack())
		{
			return;
		}
		base.OnTriggerStay(other);
	}

	// Token: 0x04005120 RID: 20768
	private Tentacle.CanAttack _canAttack;
}
