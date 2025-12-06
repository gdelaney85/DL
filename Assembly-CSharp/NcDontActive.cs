using System;
using UnityEngine;

// Token: 0x0200003B RID: 59
public class NcDontActive : NcEffectBehaviour
{
	// Token: 0x06000315 RID: 789 RVA: 0x00012444 File Offset: 0x00010644
	private void Awake()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000316 RID: 790 RVA: 0x00012454 File Offset: 0x00010654
	private void OnEnable()
	{
	}
}
