using System;
using UnityEngine;

// Token: 0x02000BB8 RID: 3000
public class RotateYScript : MonoBehaviour
{
	// Token: 0x06005A3D RID: 23101 RVA: 0x0019AE9C File Offset: 0x0019909C
	private void Start()
	{
		this.startScale = base.transform.localScale;
		this.currentRotation = base.transform.rotation.eulerAngles;
	}

	// Token: 0x06005A3E RID: 23102 RVA: 0x0019AED4 File Offset: 0x001990D4
	private void FixedUpdate()
	{
		if (this.ScaleActive)
		{
			base.transform.localScale = this.startScale;
		}
		this.currentRotation.y = base.transform.rotation.eulerAngles.y;
		base.transform.rotation = Quaternion.Euler(this.currentRotation);
		Vector3 zero = Vector3.zero;
		zero.y = this.AnglesPerSecond;
		base.transform.Rotate(zero * Time.fixedDeltaTime);
	}

	// Token: 0x04004B29 RID: 19241
	public float AnglesPerSecond = 180f;

	// Token: 0x04004B2A RID: 19242
	public bool ScaleActive = true;

	// Token: 0x04004B2B RID: 19243
	private Vector3 startScale;

	// Token: 0x04004B2C RID: 19244
	private Vector3 currentRotation;
}
