using System;
using UnityEngine;

// Token: 0x0200030A RID: 778
[AddComponentMenu("NGUI/Internal/Snapshot Point")]
[ExecuteInEditMode]
public class UISnapshotPoint : MonoBehaviour
{
	// Token: 0x06001936 RID: 6454 RVA: 0x0006E5E8 File Offset: 0x0006C7E8
	private void Start()
	{
		if (base.tag != "EditorOnly")
		{
			base.tag = "EditorOnly";
		}
	}

	// Token: 0x04001277 RID: 4727
	public bool isOrthographic = true;

	// Token: 0x04001278 RID: 4728
	public float nearClip = -100f;

	// Token: 0x04001279 RID: 4729
	public float farClip = 100f;

	// Token: 0x0400127A RID: 4730
	[Range(10f, 80f)]
	public int fieldOfView = 35;

	// Token: 0x0400127B RID: 4731
	public float orthoSize = 30f;

	// Token: 0x0400127C RID: 4732
	public Texture2D thumbnail;
}
