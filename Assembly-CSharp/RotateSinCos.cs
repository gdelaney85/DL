using System;
using UnityEngine;

// Token: 0x02000BB7 RID: 2999
public class RotateSinCos : MonoBehaviour
{
	// Token: 0x06005A3A RID: 23098 RVA: 0x0019AE10 File Offset: 0x00199010
	private void Start()
	{
		if (ScreenResolution.Instance.IsLowResolution)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06005A3B RID: 23099 RVA: 0x0019AE28 File Offset: 0x00199028
	private void Update()
	{
		base.transform.rotation = Quaternion.Euler(new Vector3(360f * Mathf.Sin(Time.time * this.SinK), 360f * Mathf.Cos(Time.time * this.CosK), 0f));
	}

	// Token: 0x04004B27 RID: 19239
	public float SinK = 1f;

	// Token: 0x04004B28 RID: 19240
	public float CosK = 1f;
}
