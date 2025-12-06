using System;
using UnityEngine;

// Token: 0x02000CC9 RID: 3273
public class PlatformDynamicParameters : MonoBehaviour
{
	// Token: 0x060060C5 RID: 24773 RVA: 0x001C1C28 File Offset: 0x001BFE28
	private void OnDrawGizmos()
	{
		PlatformDynamic componentInChildren = base.transform.GetComponentInChildren<PlatformDynamic>();
		if (componentInChildren && this.ParentPath != null)
		{
			componentInChildren.parentPath = this.ParentPath;
		}
	}

	// Token: 0x0400525D RID: 21085
	public bool HaveTriggerAsigner;

	// Token: 0x0400525E RID: 21086
	public float time = 2f;

	// Token: 0x0400525F RID: 21087
	public Transform ParentPath;

	// Token: 0x04005260 RID: 21088
	public bool PlayerCanPositioned = true;

	// Token: 0x04005261 RID: 21089
	public bool DestroyPlatform;

	// Token: 0x04005262 RID: 21090
	public float WaitingTime = 1f;

	// Token: 0x04005263 RID: 21091
	public bool FirstTime;

	// Token: 0x04005264 RID: 21092
	public float InitialDelay;
}
