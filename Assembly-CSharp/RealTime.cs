using System;
using UnityEngine;

// Token: 0x020002FC RID: 764
public class RealTime : MonoBehaviour
{
	// Token: 0x170002EB RID: 747
	// (get) Token: 0x060018A1 RID: 6305 RVA: 0x00068B94 File Offset: 0x00066D94
	public static float time
	{
		get
		{
			return Time.unscaledTime;
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x060018A2 RID: 6306 RVA: 0x00068B9C File Offset: 0x00066D9C
	public static float deltaTime
	{
		get
		{
			return Time.unscaledDeltaTime;
		}
	}
}
