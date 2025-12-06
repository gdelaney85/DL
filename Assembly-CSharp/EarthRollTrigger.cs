using System;
using UnityEngine;

// Token: 0x020009DD RID: 2525
public class EarthRollTrigger : MonoBehaviour
{
	// Token: 0x06004A8D RID: 19085 RVA: 0x0014C824 File Offset: 0x0014AA24
	private void Start()
	{
		this._dragon = base.GetComponentInParent<DragonCharacterController>();
	}

	// Token: 0x06004A8E RID: 19086 RVA: 0x0014C834 File Offset: 0x0014AA34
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
		DestroyableObject component2 = other.GetComponent<DestroyableObject>();
		if (component2)
		{
			component2.OnHit(base.transform.gameObject);
		}
		if (other.GetComponent<EnemyCollision>() != null)
		{
			IEnemy component3 = other.transform.parent.GetComponent<IEnemy>();
			if (component3)
			{
				this.SPDE.EnemyHitSpecialAttack(component3);
			}
		}
		BreakableBlock component4 = other.GetComponent<BreakableBlock>();
		if (component4)
		{
			component4.Break();
		}
	}

	// Token: 0x04003A4A RID: 14922
	[HideInInspector]
	public SpecialPropertiesDragonEarth SPDE;

	// Token: 0x04003A4B RID: 14923
	private DragonCharacterController _dragon;
}
