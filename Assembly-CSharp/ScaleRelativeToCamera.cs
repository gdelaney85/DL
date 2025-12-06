using System;
using UnityEngine;

// Token: 0x02000BB9 RID: 3001
public class ScaleRelativeToCamera : MonoBehaviour
{
	// Token: 0x06005A40 RID: 23104 RVA: 0x0019AF78 File Offset: 0x00199178
	private void Start()
	{
		this.initialScale = base.transform.localScale;
		if (this.cam == null)
		{
			this.cam = Camera.main;
		}
	}

	// Token: 0x06005A41 RID: 23105 RVA: 0x0019AFA8 File Offset: 0x001991A8
	private void Update()
	{
		Plane plane = new Plane(this.cam.transform.forward, this.cam.transform.position);
		float distanceToPoint = plane.GetDistanceToPoint(base.transform.position);
		base.transform.localScale = this.initialScale * distanceToPoint * this.objectScale;
	}

	// Token: 0x04004B2D RID: 19245
	public Camera cam;

	// Token: 0x04004B2E RID: 19246
	public float objectScale = 1f;

	// Token: 0x04004B2F RID: 19247
	private Vector3 initialScale;
}
