using System;
using UnityEngine;

// Token: 0x020009CE RID: 2510
public class DragonFireTrigger : MonoBehaviour
{
	// Token: 0x06004A4D RID: 19021 RVA: 0x0014AB30 File Offset: 0x00148D30
	private void Update()
	{
		Vector3 position = base.transform.position;
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		position.y = base.transform.parent.parent.position.y;
		eulerAngles.x = 0f;
		eulerAngles.z = 0f;
		base.transform.position = position;
		base.transform.rotation = Quaternion.Euler(eulerAngles);
	}

	// Token: 0x06004A4E RID: 19022 RVA: 0x0014ABB8 File Offset: 0x00148DB8
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Enemy") && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead())
		{
			base.transform.parent.parent.GetComponent<DragonFireball>().OnFlameEnemy(other);
		}
		else if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonFireball>().OnFlameBoxes(other);
		}
		else
		{
			DestroyableObject component = other.GetComponent<DestroyableObject>();
			if (component)
			{
				base.transform.parent.parent.GetComponent<DragonFireball>().OnFlameDestroyableElement(component);
			}
		}
	}
}
