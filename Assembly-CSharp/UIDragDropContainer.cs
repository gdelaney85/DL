using System;
using UnityEngine;

// Token: 0x020002B4 RID: 692
[AddComponentMenu("NGUI/Interaction/Drag and Drop Container")]
public class UIDragDropContainer : MonoBehaviour
{
	// Token: 0x060015D0 RID: 5584 RVA: 0x00051564 File Offset: 0x0004F764
	protected virtual void Start()
	{
		if (this.reparentTarget == null)
		{
			this.reparentTarget = base.transform;
		}
	}

	// Token: 0x04000F95 RID: 3989
	public Transform reparentTarget;
}
