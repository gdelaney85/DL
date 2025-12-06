using System;
using UnityEngine;

// Token: 0x020009D5 RID: 2517
public class DragonIceTrigger : MonoBehaviour
{
	// Token: 0x06004A69 RID: 19049 RVA: 0x0014B534 File Offset: 0x00149734
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead())
		{
			base.transform.parent.parent.GetComponent<DragonIceBreath>().OnFlameEnemy(other);
		}
		else if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonIceBreath>().OnFlameBoxes(other);
		}
		else
		{
			DestroyableObject component = other.GetComponent<DestroyableObject>();
			if (component)
			{
				base.transform.parent.parent.GetComponent<DragonIceBreath>().OnIceDestroyableElement(component);
			}
		}
	}
}
