using System;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class CT02_DeadTime : MonoBehaviour
{
	// Token: 0x060002A9 RID: 681 RVA: 0x0000F37C File Offset: 0x0000D57C
	private void Awake()
	{
		if (this.deadTime > 0f)
		{
			UnityEngine.Object.Destroy(base.gameObject, this.deadTime);
		}
	}

	// Token: 0x04000362 RID: 866
	public float deadTime;
}
