using System;
using UnityEngine;

// Token: 0x020009CC RID: 2508
public class DragonDashTrigger : MonoBehaviour
{
	// Token: 0x06004A47 RID: 19015 RVA: 0x0014A8A8 File Offset: 0x00148AA8
	private void Start()
	{
		this._dragon = base.transform.parent.GetComponent<DragonCharacterController>();
	}

	// Token: 0x06004A48 RID: 19016 RVA: 0x0014A8C0 File Offset: 0x00148AC0
	private void OnTriggerEnter(Collider other)
	{
		Box componentInChildren = other.GetComponentInChildren<Box>();
		if (componentInChildren)
		{
			componentInChildren.InstantlyDestroy();
		}
		Egg component = other.GetComponent<Egg>();
		if (this._dragon && component)
		{
			component.OnHit(this._dragon.gameObject);
		}
		EggPenguin componentInParent = other.GetComponentInParent<EggPenguin>();
		if (componentInParent)
		{
			componentInParent.OnHit(this._dragon.gameObject);
		}
		if (other.GetComponent<EnemyCollision>() != null)
		{
			IEnemy component2 = other.transform.parent.GetComponent<IEnemy>();
			if (component2)
			{
				this.DMCdash.DashingHitEnemyLogic(component2);
			}
		}
		BreakableBlock component3 = other.GetComponent<BreakableBlock>();
		if (component3)
		{
			component3.Break();
		}
	}

	// Token: 0x040039F1 RID: 14833
	public DragonMovementControllerDash DMCdash;

	// Token: 0x040039F2 RID: 14834
	private DragonCharacterController _dragon;
}
