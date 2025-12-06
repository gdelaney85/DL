using System;
using UnityEngine;

// Token: 0x02000A30 RID: 2608
public class LookAtCamera : MonoBehaviour
{
	// Token: 0x06004D35 RID: 19765 RVA: 0x0015B23C File Offset: 0x0015943C
	private void Start()
	{
		this.FaceToScreen(Camera.main.transform);
	}

	// Token: 0x06004D36 RID: 19766 RVA: 0x0015B250 File Offset: 0x00159450
	private void FaceToScreen(Transform target)
	{
		if (target != null)
		{
			base.transform.LookAt(base.transform.position + target.forward * 2f);
		}
	}

	// Token: 0x06004D37 RID: 19767 RVA: 0x0015B294 File Offset: 0x00159494
	private void Update()
	{
		this.FaceToScreen(Camera.main.transform);
	}
}
