using System;
using UnityEngine;

// Token: 0x02000C3F RID: 3135
public class Balancin : MonoBehaviour
{
	// Token: 0x06005E1E RID: 24094 RVA: 0x001AF810 File Offset: 0x001ADA10
	private void Start()
	{
		this.player = GameObject.FindGameObjectWithTag("Player");
	}

	// Token: 0x06005E1F RID: 24095 RVA: 0x001AF824 File Offset: 0x001ADA24
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = base.transform.parent.transform.FindChild("CubeValancin");
			Vector2 a = new Vector2(base.transform.parent.position.x, base.transform.parent.position.z);
			Vector2 b = new Vector2(this.player.transform.position.x, this.player.transform.position.z);
			float num = Vector2.Distance(a, b);
			float num2 = (other.transform.localPosition.x <= 0f) ? 1f : -1f;
			float z = num * 10f / 10f * num2;
			Vector3 eulerAngles = base.transform.parent.transform.rotation.eulerAngles;
			eulerAngles.z = z;
			other.transform.localScale = base.transform.localScale;
			base.transform.parent.transform.rotation = Quaternion.Euler(eulerAngles);
		}
	}

	// Token: 0x06005E20 RID: 24096 RVA: 0x001AF97C File Offset: 0x001ADB7C
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.localScale = Vector3.one;
			other.transform.parent = null;
		}
	}

	// Token: 0x04004E94 RID: 20116
	private GameObject player;
}
