using System;
using UnityEngine;

// Token: 0x02000BB0 RID: 2992
[Serializable]
public class PhysicForce
{
	// Token: 0x060059AE RID: 22958 RVA: 0x001980E4 File Offset: 0x001962E4
	public PhysicForce()
	{
		this.Force = Vector3.zero;
		this.AirDrag = 1f;
		this.GroundDrag = 10f;
	}

	// Token: 0x060059AF RID: 22959 RVA: 0x00198110 File Offset: 0x00196310
	public PhysicForce(Vector3 force, float airDrag, float groundDrag)
	{
		this.Force = force;
		this.AirDrag = airDrag;
		this.GroundDrag = groundDrag;
	}

	// Token: 0x060059B0 RID: 22960 RVA: 0x00198130 File Offset: 0x00196330
	public PhysicForce(PhysicForce pf)
	{
		this.Force = new Vector3(pf.Force.x, pf.Force.y, pf.Force.z);
		this.AirDrag = pf.AirDrag;
		this.GroundDrag = pf.GroundDrag;
	}

	// Token: 0x04004B03 RID: 19203
	public Vector3 Force;

	// Token: 0x04004B04 RID: 19204
	public float AirDrag;

	// Token: 0x04004B05 RID: 19205
	public float GroundDrag;
}
