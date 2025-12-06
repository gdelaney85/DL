using System;
using UnityEngine;

// Token: 0x0200091B RID: 2331
public class HideLowDevices : MonoBehaviour
{
	// Token: 0x06004221 RID: 16929 RVA: 0x00120B9C File Offset: 0x0011ED9C
	private void Awake()
	{
		if (ScreenResolution.Instance.IsLowResolution)
		{
			UnityEngine.Object.DestroyImmediate(base.gameObject);
		}
	}
}
