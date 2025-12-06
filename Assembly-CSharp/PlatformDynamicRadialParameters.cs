using System;
using UnityEngine;

// Token: 0x02000CCB RID: 3275
public class PlatformDynamicRadialParameters : MonoBehaviour
{
	// Token: 0x060060D0 RID: 24784 RVA: 0x001C1FD4 File Offset: 0x001C01D4
	private void OnDrawGizmos()
	{
		PlatformDynamicRadial componentInChildren = base.transform.GetComponentInChildren<PlatformDynamicRadial>();
		if (componentInChildren && this.ParentPath != null)
		{
			componentInChildren.parentPath = this.ParentPath;
		}
	}

	// Token: 0x0400526A RID: 21098
	public bool HaveTriggerAsigned;

	// Token: 0x0400526B RID: 21099
	public float time = 2f;

	// Token: 0x0400526C RID: 21100
	public Transform ParentPath;

	// Token: 0x0400526D RID: 21101
	public bool PlayerCanPositioned = true;

	// Token: 0x0400526E RID: 21102
	public bool UpOrForward = true;

	// Token: 0x0400526F RID: 21103
	public float Radius = 3f;

	// Token: 0x04005270 RID: 21104
	public float StartDegrees;

	// Token: 0x04005271 RID: 21105
	public float Speed = 0.75f;
}
