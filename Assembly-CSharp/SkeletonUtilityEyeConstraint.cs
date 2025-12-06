using System;
using UnityEngine;

// Token: 0x02000426 RID: 1062
public class SkeletonUtilityEyeConstraint : SkeletonUtilityConstraint
{
	// Token: 0x06002372 RID: 9074 RVA: 0x000AA274 File Offset: 0x000A8474
	protected override void OnEnable()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		base.OnEnable();
		Bounds bounds = new Bounds(this.eyes[0].localPosition, Vector3.zero);
		this.origins = new Vector3[this.eyes.Length];
		for (int i = 0; i < this.eyes.Length; i++)
		{
			this.origins[i] = this.eyes[i].localPosition;
			bounds.Encapsulate(this.origins[i]);
		}
		this.centerPoint = bounds.center;
	}

	// Token: 0x06002373 RID: 9075 RVA: 0x000AA31C File Offset: 0x000A851C
	protected override void OnDisable()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		base.OnDisable();
	}

	// Token: 0x06002374 RID: 9076 RVA: 0x000AA330 File Offset: 0x000A8530
	public override void DoUpdate()
	{
		if (this.target != null)
		{
			this.targetPosition = this.target.position;
		}
		Vector3 a = this.targetPosition;
		Vector3 vector = base.transform.TransformPoint(this.centerPoint);
		Vector3 a2 = a - vector;
		if (a2.magnitude > 1f)
		{
			a2.Normalize();
		}
		for (int i = 0; i < this.eyes.Length; i++)
		{
			vector = base.transform.TransformPoint(this.origins[i]);
			this.eyes[i].position = Vector3.MoveTowards(this.eyes[i].position, vector + a2 * this.radius, this.speed * Time.deltaTime);
		}
	}

	// Token: 0x04001A99 RID: 6809
	public Transform[] eyes;

	// Token: 0x04001A9A RID: 6810
	public float radius = 0.5f;

	// Token: 0x04001A9B RID: 6811
	public Transform target;

	// Token: 0x04001A9C RID: 6812
	public Vector3 targetPosition;

	// Token: 0x04001A9D RID: 6813
	public float speed = 10f;

	// Token: 0x04001A9E RID: 6814
	private Vector3[] origins;

	// Token: 0x04001A9F RID: 6815
	private Vector3 centerPoint;
}
