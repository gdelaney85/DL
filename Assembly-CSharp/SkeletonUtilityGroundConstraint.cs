using System;
using UnityEngine;

// Token: 0x02000427 RID: 1063
[ExecuteInEditMode]
[RequireComponent(typeof(SkeletonUtilityBone))]
public class SkeletonUtilityGroundConstraint : SkeletonUtilityConstraint
{
	// Token: 0x06002376 RID: 9078 RVA: 0x000AA45C File Offset: 0x000A865C
	protected override void OnEnable()
	{
		base.OnEnable();
		this.lastHitY = base.transform.position.y;
	}

	// Token: 0x06002377 RID: 9079 RVA: 0x000AA488 File Offset: 0x000A8688
	protected override void OnDisable()
	{
		base.OnDisable();
	}

	// Token: 0x06002378 RID: 9080 RVA: 0x000AA490 File Offset: 0x000A8690
	public override void DoUpdate()
	{
		this.rayOrigin = base.transform.position + new Vector3(this.castOffset, this.castDistance, 0f);
		this.hitY = float.MinValue;
		if (this.use2D)
		{
			RaycastHit2D raycastHit2D;
			if (this.useRadius)
			{
				raycastHit2D = Physics2D.CircleCast(this.rayOrigin, this.castRadius, this.rayDir, this.castDistance + this.groundOffset, this.groundMask);
			}
			else
			{
				raycastHit2D = Physics2D.Raycast(this.rayOrigin, this.rayDir, this.castDistance + this.groundOffset, this.groundMask);
			}
			if (raycastHit2D.collider != null)
			{
				this.hitY = raycastHit2D.point.y + this.groundOffset;
				if (Application.isPlaying)
				{
					this.hitY = Mathf.MoveTowards(this.lastHitY, this.hitY, this.adjustSpeed * Time.deltaTime);
				}
			}
			else if (Application.isPlaying)
			{
				this.hitY = Mathf.MoveTowards(this.lastHitY, base.transform.position.y, this.adjustSpeed * Time.deltaTime);
			}
		}
		else
		{
			RaycastHit raycastHit;
			bool flag;
			if (this.useRadius)
			{
				flag = Physics.SphereCast(this.rayOrigin, this.castRadius, this.rayDir, out raycastHit, this.castDistance + this.groundOffset, this.groundMask);
			}
			else
			{
				flag = Physics.Raycast(this.rayOrigin, this.rayDir, out raycastHit, this.castDistance + this.groundOffset, this.groundMask);
			}
			if (flag)
			{
				this.hitY = raycastHit.point.y + this.groundOffset;
				if (Application.isPlaying)
				{
					this.hitY = Mathf.MoveTowards(this.lastHitY, this.hitY, this.adjustSpeed * Time.deltaTime);
				}
			}
			else if (Application.isPlaying)
			{
				this.hitY = Mathf.MoveTowards(this.lastHitY, base.transform.position.y, this.adjustSpeed * Time.deltaTime);
			}
		}
		Vector3 position = base.transform.position;
		position.y = Mathf.Clamp(position.y, Mathf.Min(this.lastHitY, this.hitY), float.MaxValue);
		base.transform.position = position;
		this.utilBone.bone.X = base.transform.localPosition.x;
		this.utilBone.bone.Y = base.transform.localPosition.y;
		this.lastHitY = this.hitY;
	}

	// Token: 0x06002379 RID: 9081 RVA: 0x000AA794 File Offset: 0x000A8994
	private void OnDrawGizmos()
	{
		Vector3 vector = this.rayOrigin + this.rayDir * Mathf.Min(this.castDistance, this.rayOrigin.y - this.hitY);
		Vector3 to = this.rayOrigin + this.rayDir * this.castDistance;
		Gizmos.DrawLine(this.rayOrigin, vector);
		if (this.useRadius)
		{
			Gizmos.DrawLine(new Vector3(vector.x - this.castRadius, vector.y - this.groundOffset, vector.z), new Vector3(vector.x + this.castRadius, vector.y - this.groundOffset, vector.z));
			Gizmos.DrawLine(new Vector3(to.x - this.castRadius, to.y, to.z), new Vector3(to.x + this.castRadius, to.y, to.z));
		}
		Gizmos.color = Color.red;
		Gizmos.DrawLine(vector, to);
	}

	// Token: 0x04001AA0 RID: 6816
	[Tooltip("LayerMask for what objects to raycast against")]
	public LayerMask groundMask;

	// Token: 0x04001AA1 RID: 6817
	[Tooltip("The 2D")]
	public bool use2D;

	// Token: 0x04001AA2 RID: 6818
	[Tooltip("Uses SphereCast for 3D mode and CircleCast for 2D mode")]
	public bool useRadius;

	// Token: 0x04001AA3 RID: 6819
	[Tooltip("The Radius")]
	public float castRadius = 0.1f;

	// Token: 0x04001AA4 RID: 6820
	[Tooltip("How high above the target bone to begin casting from")]
	public float castDistance = 5f;

	// Token: 0x04001AA5 RID: 6821
	[Tooltip("X-Axis adjustment")]
	public float castOffset;

	// Token: 0x04001AA6 RID: 6822
	[Tooltip("Y-Axis adjustment")]
	public float groundOffset;

	// Token: 0x04001AA7 RID: 6823
	[Tooltip("How fast the target IK position adjusts to the ground.  Use smaller values to prevent snapping")]
	public float adjustSpeed = 5f;

	// Token: 0x04001AA8 RID: 6824
	private Vector3 rayOrigin;

	// Token: 0x04001AA9 RID: 6825
	private Vector3 rayDir = new Vector3(0f, -1f, 0f);

	// Token: 0x04001AAA RID: 6826
	private float hitY;

	// Token: 0x04001AAB RID: 6827
	private float lastHitY;
}
