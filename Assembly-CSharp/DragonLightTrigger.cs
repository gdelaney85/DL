using System;
using UnityEngine;

// Token: 0x020009DA RID: 2522
public class DragonLightTrigger : MonoBehaviour
{
	// Token: 0x06004A7F RID: 19071 RVA: 0x0014BFB8 File Offset: 0x0014A1B8
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject))
		{
			base.transform.parent.parent.GetComponent<DragonLightRay>().OnFlameEnemy(other);
		}
		else if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonLightRay>().OnFlameBoxes(other);
		}
		else
		{
			DestroyableObject component = other.GetComponent<DestroyableObject>();
			if (component)
			{
				base.transform.parent.parent.GetComponent<DragonLightRay>().OnLightDestroyableElement(component);
			}
		}
	}
}
