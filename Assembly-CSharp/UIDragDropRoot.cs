using System;
using UnityEngine;

// Token: 0x020002B7 RID: 695
[AddComponentMenu("NGUI/Interaction/Drag and Drop Root")]
public class UIDragDropRoot : MonoBehaviour
{
	// Token: 0x060015E5 RID: 5605 RVA: 0x00051DC8 File Offset: 0x0004FFC8
	private void OnEnable()
	{
		UIDragDropRoot.root = base.transform;
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x00051DD8 File Offset: 0x0004FFD8
	private void OnDisable()
	{
		if (UIDragDropRoot.root == base.transform)
		{
			UIDragDropRoot.root = null;
		}
	}

	// Token: 0x04000FAD RID: 4013
	public static Transform root;
}
