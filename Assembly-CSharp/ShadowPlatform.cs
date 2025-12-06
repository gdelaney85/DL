using System;
using UnityEngine;

// Token: 0x02000CD1 RID: 3281
public class ShadowPlatform : MonoBehaviour
{
	// Token: 0x060060E1 RID: 24801 RVA: 0x001C2388 File Offset: 0x001C0588
	private void LateUpdate()
	{
		float y = base.transform.position.y;
		Vector3 position = this.platform.transform.position;
		position.y = y;
		base.transform.position = position;
	}

	// Token: 0x04005282 RID: 21122
	public GameObject platform;
}
