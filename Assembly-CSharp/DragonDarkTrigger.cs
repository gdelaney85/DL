using System;
using UnityEngine;

// Token: 0x020009CB RID: 2507
public class DragonDarkTrigger : MonoBehaviour
{
	// Token: 0x06004A45 RID: 19013 RVA: 0x0014A7D4 File Offset: 0x001489D4
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead())
		{
			base.transform.parent.parent.GetComponent<DragonDarkBreath>().OnFlameEnemy(other);
		}
		else if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonDarkBreath>().OnFlameBoxes(other);
		}
		else
		{
			DestroyableObject component = other.GetComponent<DestroyableObject>();
			if (component)
			{
				base.transform.parent.parent.GetComponent<DragonDarkBreath>().OnDarkDestroyableElement(component);
			}
		}
	}
}
