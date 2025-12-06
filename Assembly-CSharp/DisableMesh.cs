using System;
using UnityEngine;

// Token: 0x02000B9D RID: 2973
public class DisableMesh : MonoBehaviour
{
	// Token: 0x0600596B RID: 22891 RVA: 0x00196DD8 File Offset: 0x00194FD8
	private void Start()
	{
		if (this.disableCollider && base.transform.GetComponent<Collider>())
		{
			base.transform.GetComponent<Collider>().enabled = false;
		}
		if (base.transform.GetComponent<MeshRenderer>())
		{
			base.transform.GetComponent<MeshRenderer>().enabled = false;
		}
	}

	// Token: 0x04004ADB RID: 19163
	public bool disableCollider = true;
}
