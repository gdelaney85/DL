using System;
using UnityEngine;

// Token: 0x02000906 RID: 2310
public class StaticCamera : CameraDragonLand
{
	// Token: 0x06004109 RID: 16649 RVA: 0x0011BEF0 File Offset: 0x0011A0F0
	public void ConfigureParameters(Transform dummy)
	{
		base.transform.rotation = dummy.rotation;
		base.transform.position = dummy.position;
	}
}
